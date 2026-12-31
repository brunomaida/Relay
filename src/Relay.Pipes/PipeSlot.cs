using System;
using System.IO.Pipes;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Prim.Buffers;
using Prim.Time;

namespace Relay.Pipes;

/// <summary>
/// One client position of a <see cref="PipeBroadcastSink{T}"/>: a ring, a server stream and the thread that joins them.
/// </summary>
/// <remarks>
/// The producer calls <see cref="Accepting"/> and <see cref="TryPublish"/>; the slot thread is the only consumer of the ring.
/// The ring is native memory: it lives until <see cref="FreeRing"/>, never only as long as a connection.
/// </remarks>
internal sealed class PipeSlot<T> where T : unmanaged
{
    private const int SpinIter  = 10;
    private const int YieldIter = 5;
    private const int SleepMs   = 1;
    private const int BatchSize = 256;
    private const int RetryMs   = 1_000;

    private const int StateClosed    = 0;
    private const int StateAccepting = 1;
    private const int StateStopping  = 2;

    private readonly string                  _threadName;
    private readonly byte[]                  _handshake = new byte[PipeHandshake.Size];
    private readonly byte[]                  _staging;
    private readonly SpscRing<T>             _ring;
    private readonly CancellationTokenSource _cts = new(); // never disposed: a late Cancel must stay harmless
    private readonly WaitHandle              _stopSignal;
    private readonly PipeListener            _listener;

    private Thread?             _thread;
    private int                 _state;
    private long                _droppedRingFull; // producer-owned
    private long                _discarded;       // slot-thread-owned
    private volatile PipeError? _error;

    public PipeSlot(string pipeName, int index, int ringCapacity, int maxClients)
    {
        _threadName = $"relay-pipe-{pipeName}-{index}";
        _listener   = new PipeListener(pipeName, maxClients, Record, _cts.Token);
        _stopSignal = _cts.Token.WaitHandle; // created here: a failure on the slot thread would end the process
        PipeHandshake.Write(_handshake, Unsafe.SizeOf<T>());
        _staging = GC.AllocateUninitializedArray<byte>(checked(BatchSize * Unsafe.SizeOf<T>()), pinned: true);
        _ring    = new SpscRing<T>(ringCapacity); // last: native memory without a finalizer
    }

    /// <summary>True while a client is connected and this slot takes items.</summary>
    public bool Accepting
    {
        [MethodImpl(MethodImplOptions.AggressiveInlining)]
        get => Volatile.Read(ref _state) == StateAccepting;
    }

    /// <summary>Items refused because the ring was full.</summary>
    public long DroppedRingFull => Volatile.Read(ref _droppedRingFull);

    /// <summary>Items taken from the producer and then lost with their client.</summary>
    public long Discarded => Volatile.Read(ref _discarded);

    /// <summary>The most recent failure, or null. It carries the time, so that the sink can compare slots.</summary>
    public PipeError? Error => _error;

    private bool Stopping => Volatile.Read(ref _state) == StateStopping;

    /// <summary>Publishes one item, or counts a drop when the ring is full. Producer thread only.</summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryPublish(in T item)
    {
        if (_ring.TryPublish(in item)) return true;
        Volatile.Write(ref _droppedRingFull, _droppedRingFull + 1);
        return false;
    }

    /// <summary>Starts the slot thread. Call once.</summary>
    public void Start()
    {
        var thread = new Thread(Run)
        {
            Name         = _threadName,
            IsBackground = true,
            Priority     = ThreadPriority.BelowNormal
        };
        thread.Start();
        _thread = thread;
    }

    /// <summary>Empties the ring, then opens the gate to the producer. False when <see cref="BeginStop"/> came first.</summary>
    public bool TryOpen()
    {
        DiscardRing();
        return Interlocked.CompareExchange(ref _state, StateAccepting, StateClosed) == StateClosed;
    }

    /// <summary>
    /// Closes the gate for good. A slot with a client goes on until its ring is empty; any other slot is cancelled at once.
    /// </summary>
    public void BeginStop()
    {
        if (Interlocked.Exchange(ref _state, StateStopping) == StateClosed) _cts.Cancel();
    }

    /// <summary>Cancels whatever the slot thread waits for. Items still in the ring are discarded.</summary>
    public void Cancel() => _cts.Cancel();

    /// <summary>Waits for the slot thread to end. True when it ended or never started.</summary>
    public bool Join(TimeSpan limit) => _thread is not { } thread || thread.Join(limit);

    /// <summary>Frees the ring. Only after <see cref="Join"/> returned true and the producer stopped.</summary>
    public void FreeRing() => _ring.Dispose();

    // Every step catches its own exceptions: one that leaves this thread ends the process.
    private void Run()
    {
        while (!Stopping)
        {
            if (!_listener.TryAccept(out var client))
            {
                _stopSignal.WaitOne(RetryMs); // without it, a lasting failure would spin
                continue;
            }

            Serve(client);
            if (Stopping) break; // no Disconnect: the client may still have items to read
            _listener.Disconnect();
            DiscardRing();
        }
        _listener.Dispose();
        DiscardRing();
    }

    private void Serve(NamedPipeServerStream stream)
    {
        try
        {
            using var connection = new PipeConnection(stream, _cts.Token);
            try
            {
                connection.Write(_handshake);
                if (TryOpen()) Drain(connection);
            }
            finally
            {
                Interlocked.CompareExchange(ref _state, StateClosed, StateAccepting); // before the wait for the pending read
            }
        }
        catch (Exception ex)
        {
            Record(ex);
        }
    }

    private void Drain(PipeConnection connection)
    {
        int idle = 0;
        while (!connection.ClientGone)
        {
            bool stopping = Stopping; // read before the ring, or an item published before the stop could be missed
            int  count    = TakeBatch();
            if (count > 0)
            {
                WriteBatch(connection, count);
                idle = 0;
            }
            else if (stopping)
            {
                return;
            }
            else
            {
                Idle(ref idle);
            }
        }
    }

    private void WriteBatch(PipeConnection connection, int count)
    {
        try
        {
            connection.Write(_staging.AsMemory(0, count * Unsafe.SizeOf<T>()));
        }
        catch
        {
            CountDiscarded(count);
            throw;
        }
    }

    // Stops counting at the sleep stage, so an idle pipe never wraps back to spinning.
    private static void Idle(ref int iteration)
    {
        if (iteration >= SpinIter + YieldIter)
        {
            Thread.Sleep(SleepMs);
            return;
        }
        if (iteration < SpinIter) Thread.SpinWait(20);
        else Thread.Yield();
        iteration++;
    }

    private int TakeBatch() => _ring.TryConsumeBatch(MemoryMarshal.Cast<byte, T>(_staging.AsSpan()));

    private void DiscardRing()
    {
        int count;
        while ((count = TakeBatch()) > 0) CountDiscarded(count);
    }

    private void CountDiscarded(int count) => Volatile.Write(ref _discarded, _discarded + count);

    // A cancellation caused by the stop is not an error.
    private void Record(Exception ex)
    {
        if (ex is OperationCanceledException && _cts.IsCancellationRequested) return;
        _error = new PipeError(ex, HfClock.NowTicks);
    }
}
