using System;
using System.Diagnostics;
using System.IO;
using System.IO.Pipes;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Prim.Buffers;
using Prim.Time;

namespace Relay.Pipes;

/// <summary>
/// Reads the records of a <see cref="PipeBroadcastSink{T}"/> on its own thread and hands them over through a ring.
/// It connects again after every failure or server restart, and never yields a torn record.
/// </summary>
/// <remarks>
/// <para>Thread safety: one consumer thread calls <see cref="TryRead"/>. Call <see cref="Start"/>, <see cref="Stop"/>
/// and <see cref="Dispose"/> from one thread at a time. The state and the counters are readable from any thread.</para>
/// <para>Delivery is live only. Items published while this reader is disconnected are lost, and no counter here shows
/// them. A full ring makes the reader wait for the consumer; the loss then happens, and is counted, on the server.</para>
/// <para>The wait between attempts follows the clock given to the constructor. The connect and handshake limits use
/// real time, because the operating system does.</para>
/// <para>On Linux, a connect to a server whose accept queue is full blocks in the operating system, past
/// <c>connectTimeoutMs</c> and past a stop, until the server accepts or closes. <see cref="Stop"/> still returns within
/// its limit, and <see cref="Dispose"/> then does not free the ring.</para>
/// </remarks>
/// <typeparam name="T">The record read from the pipe as raw bytes. Both ends must agree on its layout.</typeparam>
public sealed class ReconnectingPipeReader<T> : IDisposable where T : unmanaged
{
    private const int BatchSize      = 256;
    private const int PollMs         = 10;
    private const int RingRetryMs    = 1;
    private const int ConnectSliceMs = 50;
    private const int JoinLimitMs    = 2_000;

    private readonly string                  _pipeName;
    private readonly IClock                  _clock;
    private readonly int                     _connectTimeoutMs;
    private readonly byte[]                  _staging;
    private readonly SpscRing<T>             _ring;
    private readonly CancellationTokenSource _cts = new(); // never disposed: a late Cancel must stay harmless
    private readonly WaitHandle              _stopSignal;

    private ReconnectDelay      _delay; // mutable struct, reader-thread-owned
    private Thread?             _thread;
    private int                 _state;
    private int                 _failures; // reader-thread-owned
    private long                _rejects;  // reader-thread-owned
    private volatile Exception? _lastError;

    /// <summary>Allocates the ring. Nothing connects before <see cref="Start"/>.</summary>
    /// <param name="pipeName">Name of the pipe, without a prefix.</param>
    /// <param name="ringCapacity">Items the ring holds, a positive power of two. The memory is committed here.</param>
    /// <param name="clock">Times the wait between attempts. Null uses <see cref="SystemClock.Instance"/>.</param>
    /// <param name="initialBackoffMs">First wait after a failure or a disconnect. Each further failure doubles it.</param>
    /// <param name="maxBackoffMs">Longest wait between two attempts.</param>
    /// <param name="connectTimeoutMs">Limit for the connect, and again for the handshake after it.</param>
    /// <exception cref="ArgumentException">
    /// <paramref name="pipeName"/> is empty, <paramref name="ringCapacity"/> is not a positive power of two, a time is
    /// below 1, or <paramref name="initialBackoffMs"/> is above <paramref name="maxBackoffMs"/>.
    /// </exception>
    public ReconnectingPipeReader(
        string  pipeName,
        int     ringCapacity,
        IClock? clock            = null,
        int     initialBackoffMs = 500,
        int     maxBackoffMs     = 5_000,
        int     connectTimeoutMs = 2_000)
    {
        ArgumentException.ThrowIfNullOrEmpty(pipeName);
        ArgumentOutOfRangeException.ThrowIfLessThan(initialBackoffMs, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(initialBackoffMs, maxBackoffMs);
        ArgumentOutOfRangeException.ThrowIfLessThan(connectTimeoutMs, 1);

        _pipeName         = pipeName;
        _clock            = clock ?? SystemClock.Instance;
        _delay            = new ReconnectDelay(initialBackoffMs, maxBackoffMs);
        _connectTimeoutMs = connectTimeoutMs;
        _stopSignal       = _cts.Token.WaitHandle; // created here: a failure on the reader thread would end the process
        _staging          = GC.AllocateUninitializedArray<byte>(checked(BatchSize * Unsafe.SizeOf<T>()), pinned: true);
        _ring             = new SpscRing<T>(ringCapacity); // last: native memory without a finalizer
    }

    /// <summary>Where the reader stands now.</summary>
    public PipeReaderState State => (PipeReaderState)Volatile.Read(ref _state);

    /// <summary>
    /// Failed attempts since the last valid handshake, which sets it to 0. The end of a working connection is not a
    /// failed attempt.
    /// </summary>
    public int ConsecutiveFailures => Volatile.Read(ref _failures);

    /// <summary>
    /// Connections closed because the server sent another protocol, another version or another record size. The reader
    /// tries again, since the server may be upgraded later.
    /// </summary>
    public long HandshakeRejects => Volatile.Read(ref _rejects);

    /// <summary>The most recent failure, or null. It stays set after a reconnect. A stop is not a failure.</summary>
    public Exception? LastError => _lastError;

    /// <summary>Starts the reader thread. The server does not need to exist yet. A second call does nothing.</summary>
    /// <exception cref="InvalidOperationException">The reader was stopped. Create a new one.</exception>
    public void Start()
    {
        switch (ChangeState(PipeReaderState.Idle, PipeReaderState.Connecting))
        {
            case PipeReaderState.Idle:    break;
            case PipeReaderState.Stopped: throw new InvalidOperationException("A stopped reader cannot start again. Create a new one.");
            default:                      return;
        }
        var thread = new Thread(Run) { Name = $"relay-pipe-reader-{_pipeName}", IsBackground = true };
        thread.Start();
        _thread = thread;
    }

    /// <summary>
    /// Takes the next record. False when none is waiting; <paramref name="item"/> then has no meaningful value. Single
    /// consumer thread. It works after a disconnect and after <see cref="Stop"/>, but must have ended before <see cref="Dispose"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryRead(out T item) => _ring.TryConsume(out item);

    /// <summary>
    /// Closes the connection and ends the reader thread. Returns after at most 2 s, even if the thread is stuck.
    /// Records already received stay readable. It may be called again.
    /// </summary>
    public void Stop()
    {
        Interlocked.Exchange(ref _state, (int)PipeReaderState.Stopped); // before the cancel: its effects are no failure
        _cts.Cancel();
        _thread?.Join(JoinLimitMs);
    }

    /// <summary>
    /// Stops the reader and frees the ring. The consumer must have stopped calling <see cref="TryRead"/>. The ring of a
    /// thread that did not end is leaked instead of freed under it.
    /// </summary>
    public void Dispose()
    {
        Stop();
        if (_thread is not { } thread || thread.Join(TimeSpan.Zero)) _ring.Dispose();
    }

    // Every step catches its own exceptions: one that leaves this thread ends the process.
    private void Run()
    {
        while (State != PipeReaderState.Stopped)
        {
            try
            {
                Serve();
            }
            catch (Exception ex)
            {
                Record(ex);
            }
            BackOff();
        }
    }

    // One connection, from the connect to its end.
    private void Serve()
    {
        // InOut: the server detects a dead client through a read of its own.
        using var stream = new NamedPipeClientStream(".", _pipeName, PipeDirection.InOut, PipeOptions.Asynchronous);
        Connect(stream);
        ReadHandshake(stream);
        _delay.Reset();
        Volatile.Write(ref _failures, 0); // before the state: who sees Connected also sees no failure
        ChangeState(PipeReaderState.Connecting, PipeReaderState.Connected);
        ReadRecords(stream);
    }

    // On this thread, in slices that watch the stop: ConnectAsync would hold a pool worker for the whole limit.
    private void Connect(NamedPipeClientStream stream)
    {
        long start = HfClock.NowTicks;
        while (true)
        {
            _cts.Token.ThrowIfCancellationRequested();
            int left = _connectTimeoutMs - (int)Math.Min(Stopwatch.GetElapsedTime(start).TotalMilliseconds, _connectTimeoutMs);
            try
            {
                stream.Connect(Math.Min(left, ConnectSliceMs));
                return;
            }
            catch (TimeoutException) when (left > ConnectSliceMs || _cts.IsCancellationRequested) { } // more time, or the stop ends the next pass
        }
    }

    // The limit is needed: on Linux a client can connect while every slot is busy, and then receives nothing.
    private void ReadHandshake(NamedPipeClientStream stream)
    {
        var bytes = new byte[PipeHandshake.Size];
        using var limit = CancellationTokenSource.CreateLinkedTokenSource(_cts.Token);
        limit.CancelAfter(_connectTimeoutMs);
        try
        {
            stream.ReadExactlyAsync(bytes, limit.Token).AsTask().GetAwaiter().GetResult();
        }
        catch (OperationCanceledException) when (!_cts.IsCancellationRequested)
        {
            throw new TimeoutException($"The server sent no handshake within {_connectTimeoutMs} ms.");
        }
        if (PipeHandshake.IsValid(bytes, Unsafe.SizeOf<T>())) return;
        Volatile.Write(ref _rejects, _rejects + 1);
        throw new InvalidDataException($"The server does not send records of {Unsafe.SizeOf<T>()} bytes in this protocol version.");
    }

    // Returns when the server closed the connection. A partial record at that point is left behind.
    private void ReadRecords(NamedPipeClientStream stream)
    {
        int filled = 0;
        while (true)
        {
            int read = Read(stream, _staging.AsMemory(filled));
            if (read == 0) return;
            filled += read;

            int whole = filled - filled % Unsafe.SizeOf<T>();
            Publish(MemoryMarshal.Cast<byte, T>(_staging.AsSpan(0, whole)));
            _staging.AsSpan(whole, filled - whole).CopyTo(_staging);
            filled -= whole;
        }
    }

    private int Read(NamedPipeClientStream stream, Memory<byte> destination)
    {
        ValueTask<int> read = stream.ReadAsync(destination, _cts.Token);
        return read.IsCompleted ? read.GetAwaiter().GetResult() : read.AsTask().GetAwaiter().GetResult();
    }

    // Waits for the consumer while the ring is full. Only a stop leaves items behind.
    private void Publish(ReadOnlySpan<T> items)
    {
        while (true)
        {
            items = items[_ring.TryPublishBatch(items)..];
            if (items.IsEmpty || _stopSignal.WaitOne(RingRetryMs)) return;
        }
    }

    private void BackOff()
    {
        PipeReaderState state = State; // read once: a stop that comes later must not look like a failed attempt
        if (state == PipeReaderState.Stopped) return;

        int  failures   = state == PipeReaderState.Connected ? 0 : Math.Min(_failures, int.MaxValue - 1) + 1;
        int  delayMs    = _delay.NextMs();
        long delayTicks = delayMs * HfClock.Frequency / 1_000;
        try
        {
            long start = _clock.NowTicks; // before the publish: who sees the failure may advance the clock at once
            PublishFailure(failures);
            while (!_stopSignal.WaitOne(PollMs) && _clock.NowTicks - start < delayTicks) { }
        }
        catch (Exception ex) // the clock is caller code
        {
            Record(ex);
            PublishFailure(failures);
            _stopSignal.WaitOne(delayMs);
        }
    }

    private void PublishFailure(int failures)
    {
        Volatile.Write(ref _failures, failures);
        ChangeState(PipeReaderState.Connected, PipeReaderState.Connecting);
    }

    // Compare-exchange: the reader thread can never overwrite Stopped. Returns the state it found.
    private PipeReaderState ChangeState(PipeReaderState from, PipeReaderState to) =>
        (PipeReaderState)Interlocked.CompareExchange(ref _state, (int)to, (int)from);

    // A cancellation caused by the stop is not an error.
    private void Record(Exception ex)
    {
        if (ex is OperationCanceledException && _cts.IsCancellationRequested) return;
        _lastError = ex;
    }
}
