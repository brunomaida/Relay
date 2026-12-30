using System;
using System.IO.Pipes;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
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
    private const int SpinIter        = 10;
    private const int YieldIter       = 5;
    private const int SleepMs         = 1;
    private const int BatchSize       = 256;
    private const int OutputBufferLen = 65_536;

    private const int StateClosed    = 0;
    private const int StateAccepting = 1;
    private const int StateStopping  = 2;

    private readonly string                  _pipeName;
    private readonly int                     _index;
    private readonly int                     _maxClients;
    private readonly byte[]                  _handshake = new byte[PipeHandshake.Size];
    private readonly byte[]                  _staging;
    private readonly SpscRing<T>             _ring;
    private readonly CancellationTokenSource _cts = new();

    private Thread?             _thread;
    private int                 _state;
    private long                _droppedRingFull; // producer-owned
    private long                _discarded;       // slot-thread-owned
    private volatile PipeError? _error;

    public PipeSlot(string pipeName, int index, int ringCapacity, int maxClients)
    {
        _pipeName   = pipeName;
        _index      = index;
        _maxClients = maxClients;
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

    /// <summary>The most recent failure, or null.</summary>
    public Exception? LastError => _error?.Exception;

    /// <summary><see cref="LastError"/> with the time it happened, to compare slots.</summary>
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
            Name         = $"relay-pipe-{_pipeName}-{_index}",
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

    /// <summary>Closes the gate for good.</summary>
    public void BeginStop() => Interlocked.Exchange(ref _state, StateStopping);

    /// <summary>Cancels the pending create, accept or write.</summary>
    public void Cancel() => _cts.Cancel();

    /// <summary>Waits for the slot thread to end. True when it ended or never started.</summary>
    public bool Join(TimeSpan limit) => _thread is not { } thread || thread.Join(limit);

    /// <summary>Frees the ring. Only after <see cref="Join"/> returned true and the producer stopped.</summary>
    public void FreeRing() => _ring.Dispose();

    private void Run()
    {
        NamedPipeServerStream? stream = null;
        while (!Stopping)
        {
            try
            {
                stream ??= CreateStream();
                stream.WaitForConnectionAsync(_cts.Token).GetAwaiter().GetResult();
                Wait(stream.WriteAsync(_handshake, _cts.Token));
                if (TryOpen()) Drain(stream);
            }
            catch (Exception ex)
            {
                Record(ex);
            }

            if (Interlocked.CompareExchange(ref _state, StateClosed, StateAccepting) == StateStopping) break;
            if (!TryDisconnect(stream)) stream = null;
        }
        stream?.Dispose();
    }

    private NamedPipeServerStream CreateStream() => new(
        _pipeName, PipeDirection.InOut, _maxClients, PipeTransmissionMode.Byte, PipeOptions.Asynchronous,
        inBufferSize: 0, outBufferSize: OutputBufferLen);

    private void Drain(NamedPipeServerStream stream)
    {
        int idle = 0;
        while (!Stopping)
        {
            int count = _ring.TryConsumeBatch(MemoryMarshal.Cast<byte, T>(_staging.AsSpan()));
            if (count > 0)
            {
                Wait(stream.WriteAsync(_staging.AsMemory(0, count * Unsafe.SizeOf<T>()), _cts.Token));
                idle = 0;
            }
            else
            {
                Idle(idle++);
            }
        }
    }

    private static void Idle(int iteration)
    {
        if (iteration < SpinIter) Thread.SpinWait(20);
        else if (iteration < SpinIter + YieldIter) Thread.Yield();
        else Thread.Sleep(SleepMs);
    }

    private bool TryDisconnect(NamedPipeServerStream? stream)
    {
        if (stream is null) return false;
        try
        {
            stream.Disconnect();
            return true;
        }
        catch (Exception ex)
        {
            Record(ex);
            stream.Dispose();
            return false;
        }
    }

    private void DiscardRing()
    {
        int count;
        while ((count = _ring.TryConsumeBatch(MemoryMarshal.Cast<byte, T>(_staging.AsSpan()))) > 0)
            Volatile.Write(ref _discarded, _discarded + count);
    }

    // A cancellation caused by the stop is not an error.
    private void Record(Exception ex)
    {
        if (ex is OperationCanceledException && _cts.IsCancellationRequested) return;
        _error = new PipeError(ex, HfClock.NowTicks);
    }

    private static void Wait(ValueTask pending)
    {
        if (pending.IsCompleted) pending.GetAwaiter().GetResult();
        else pending.AsTask().GetAwaiter().GetResult();
    }
}

/// <summary>A failure and the <see cref="HfClock"/> tick at which it was caught.</summary>
internal sealed record PipeError(Exception Exception, long Ticks);
