using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using Prim.Buffers;
using Prim.Threading;
using Prim.Time;
using Relay.Internal;

namespace Relay;

/// <summary>
/// Abstract base for a pipe that buffers items in a lock-free SPSC ring and delivers them
/// via a dedicated consumer thread. Subclasses implement the backend (file, TCP, MMF, RAM).
/// </summary>
/// <remarks>
/// Producer (caller) calls <see cref="DispatchSink{T}.Enqueue"/> — zero allocation, zero lock.
/// Consumer thread runs <see cref="WriteToBackend"/>, <see cref="FlushBackend"/>,
/// <see cref="TryRecoverBackend"/>, and <see cref="TryDrainToPrev"/> on a flush-interval cadence.
/// <para>
/// Shutdown drain: after <see cref="Stop"/>, items left in the ring are offered to <see cref="Prev"/> on the
/// flush deadline; an item it refuses goes to this sink's own backend. It never runs before <see cref="Stop"/>.
/// </para>
/// <para>Thread safety: <c>single-producer</c>. Only one thread may call
/// <see cref="DispatchSink{T}.Enqueue"/> at a time. The consumer thread that drains the ring is
/// owned internally by this base class. Do NOT wrap <c>Enqueue</c> in an external lock —
/// this sink uses volatile/Interlocked primitives; adding a monitor costs ~1000 cycles per call
/// with no benefit.</para>
/// </remarks>
public abstract class SpscQueueSink<T> : DispatchSink<T> where T : unmanaged
{
    private const int SpinIter  = 10;
    private const int YieldIter = 5;
    private const int SleepMs   = 1;
    private const int BatchSize = 256;

    private readonly SpscRing<T>       _ring;
    private readonly long              _flushIntervalTicks;
    private readonly string            _pipeName;
    private readonly T[]               _consumeBuf;

    private Thread?       _thread;
    private volatile bool _running;
    private Exception?    _consumerException;
    private long          _drainDeadlineTicks;
    private int           _flushRequested;

    /// <summary>
    /// Backend health flag. Set to false by the consumer thread on IOException.
    /// Set back to true by <see cref="TryRecoverBackend"/> when recovery succeeds.
    /// Never written by the producer.
    /// </summary>
    protected volatile bool _healthy = true;

    /// <summary>Set by <see cref="Builder.SinkChain{T,THead}.To"/> — predecessor in the chain.</summary>
    internal DispatchSink<T>? Prev { get; set; }

    /// <summary>True from <see cref="Start"/> until <see cref="Stop"/> or a consumer crash.</summary>
    public bool IsConsuming => _running && _consumerException is null;

    /// <summary>Non-null when the consumer thread crashed. Read on cold path only.</summary>
    public Exception? ConsumerException => _consumerException;

    /// <summary>
    /// True when the backend is healthy. Ring capacity is NOT checked here — a full ring causes
    /// <see cref="Accept"/> to return false, which triggers the same fallback path at lower cost
    /// (avoids a redundant <see cref="System.Threading.Volatile.Read"/> of the consumer-owned head).
    /// </summary>
    public override bool IsHealthy => _healthy;

    private readonly ThreadPriority _threadPriority;
    private readonly int            _affinityCpu;

    /// <param name="ringCapacity">SPSC ring capacity in entries. Must be a positive power of two.</param>
    /// <param name="flushIntervalMs">Max time between forced flushes in milliseconds.</param>
    /// <param name="pipeName">Optional name used as thread suffix for debugger/profiler visibility.</param>
    /// <param name="threadPriority">
    /// Priority of the consumer thread. Defaults to <see cref="ThreadPriority.BelowNormal"/>.
    /// Pass <see cref="ThreadPriority.Normal"/> (or higher) on shared machines where the consumer
    /// competes with other workloads and scheduler migration cost matters.
    /// </param>
    /// <param name="affinityCpu">
    /// Logical CPU index to pin the consumer thread to, or <c>-1</c> (default) for no pinning.
    /// When set to ≥ 0, calls <see cref="ThreadAffinity.TryPin"/> inside the consumer thread
    /// before any work begins. Best-effort: if the pin fails the thread runs unpinned.
    /// Pinning is most effective on shared/multi-tenant machines; on dedicated machines
    /// the scheduler typically preserves core affinity without explicit pinning.
    /// </param>
    protected SpscQueueSink(
        int            ringCapacity,
        int            flushIntervalMs,
        string         pipeName       = "",
        ThreadPriority threadPriority = ThreadPriority.BelowNormal,
        int            affinityCpu    = -1)
    {
        SinkConstraints.AssertCacheLineAligned<T>();
        _ring               = new SpscRing<T>(ringCapacity);
        _flushIntervalTicks = (long)flushIntervalMs * (Stopwatch.Frequency / 1_000);
        _pipeName           = pipeName;
        _consumeBuf         = GC.AllocateArray<T>(BatchSize, pinned: true);
        _threadPriority     = threadPriority;
        _affinityCpu        = affinityCpu;
    }

    /// <summary>Pre-faults the ring buffer and starts the consumer thread.</summary>
    public void Start()
    {
        if (_running) return;
        _running = true;
        _ring.PreFaultAndLock();
        _thread = new Thread(ConsumeLoop)
        {
            Name         = string.IsNullOrEmpty(_pipeName) ? "relay" : $"relay-{_pipeName}",
            IsBackground = true,
            Priority     = _threadPriority
        };
        _thread.Start();
    }

    /// <summary>Signals stop and waits up to <paramref name="drainTimeoutMs"/> for the ring to drain.</summary>
    public void Stop(int drainTimeoutMs = 5_000)
    {
        if (!_running) return;
        long tpm = Stopwatch.Frequency / 1_000;
        Volatile.Write(ref _drainDeadlineTicks, HfClock.NowTicks + (long)drainTimeoutMs * tpm);
        _running = false;
        _thread?.Join(TimeSpan.FromMilliseconds(drainTimeoutMs));
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected override bool Accept(in T item) => _ring.TryPublish(in item);

    // Without a live consumer the ring is never read (and a disposed ring is freed memory).
    internal override bool TryDrainIn(in T item) => IsConsuming && base.TryDrainIn(in item);

    /// <summary>
    /// Publishes up to <paramref name="items"/>.Length entries in a single producer fence.
    /// Items that don't fit locally fall through to <see cref="DispatchSink{T}.Next"/> one by one
    /// (or drop if Next is null). Unhealthy backend routes the whole batch to Next.
    /// Single producer thread only.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void EnqueueBatch(ReadOnlySpan<T> items)
    {
        if (items.Length == 0) return;

        if (!IsHealthy)
        {
            for (int i = 0; i < items.Length; i++) Next?.Enqueue(in items[i]);
            return;
        }

        int published = _ring.TryPublishBatch(items);
        for (int i = published; i < items.Length; i++)
            Next?.Enqueue(in items[i]);
    }

    /// <summary>Writes a single item to the backend. Called exclusively on the consumer thread.</summary>
    protected abstract void WriteToBackend(in T item);

    /// <summary>Flushes any pending writes to the backend. Called on the flush interval.</summary>
    protected abstract void FlushBackend();

    /// <summary>
    /// Attempts recovery after a backend failure. Sets <see cref="_healthy"/> to true on success.
    /// Called on the flush interval when <c>!_healthy</c>.
    /// </summary>
    protected abstract void TryRecoverBackend();

    /// <summary>Closes the backend and releases its resources. Called in the consumer finally block.</summary>
    protected abstract void DisposeBackend();

    /// <summary>
    /// Signals the consumer thread to flush the backend on its next loop iteration.
    /// Non-blocking. FlushBackend is never called from the producer thread — eliminates
    /// the race between producer-initiated flush and the consumer's periodic flush.
    /// </summary>
    public override void Flush() => Volatile.Write(ref _flushRequested, 1);

    /// <inheritdoc/>
    public override void Dispose()
    {
        Stop();
        // A consumer that outlived Stop still reads the native ring: leak it instead of freeing it under the thread.
        if (_thread is not { IsAlive: true }) _ring.Dispose();
    }

    private void ConsumeLoop()
    {
        if (_affinityCpu >= 0) ThreadAffinity.TryPin(_affinityCpu);

        try
        {
            long flushDeadline = HfClock.NowTicks + _flushIntervalTicks;
            int  idleSpin      = 0;

            while (ShouldKeepDraining())
            {
                bool checkDeadline;

                int consumed = _ring.TryConsumeBatch(_consumeBuf);
                if (consumed > 0)
                {
                    // Single Volatile.Read(tail) + single Volatile.Write(head) per batch — saves
                    // (N-1) mfences vs per-item TryConsume. WriteToBackend is still per-item.
                    for (int i = 0; i < consumed; i++)
                        WriteToBackend(in _consumeBuf[i]);
                    idleSpin      = 0;
                    checkDeadline = true;
                }
                else if (_running)
                {
                    if (idleSpin < SpinIter)
                    {
                        Thread.SpinWait(20);
                        // QPC (~25c + LFENCE stall) throttled to every 8 spin iterations;
                        // yield/sleep paths are already expensive enough that QPC is noise.
                        checkDeadline = (idleSpin & 0x7) == 0;
                    }
                    else if (idleSpin < SpinIter + YieldIter)
                    {
                        Thread.Yield();
                        checkDeadline = true;
                    }
                    else
                    {
                        Thread.Sleep(SleepMs); // [cold-path]
                        checkDeadline = true;
                    }
                    idleSpin++;
                }
                else
                {
                    checkDeadline = true;
                }

                bool flushNow    = Volatile.Read(ref _flushRequested) == 1;
                bool deadlineHit = checkDeadline && HfClock.NowTicks >= flushDeadline;

                if (flushNow || deadlineHit)
                {
                    // Clear BEFORE FlushBackend so a racing Flush() that flips the flag back
                    // to 1 during backend work is picked up on the next iteration — not
                    // silently overwritten to 0 after the fact.
                    if (flushNow) Volatile.Write(ref _flushRequested, 0);
                    FlushBackend();
                    if (deadlineHit)
                    {
                        TryRecoverBackend();
                        TryDrainToPrev();
                    }
                    flushDeadline = HfClock.NowTicks + _flushIntervalTicks;
                }
            }
        }
        catch (Exception ex)
        {
            _consumerException = ex;
        }
        finally
        {
            CloseBackend();
        }
    }

    // An exception that leaves this thread ends the process, so both steps are guarded and the first error is kept.
    private void CloseBackend()
    {
        try { FlushBackend(); }   catch (Exception ex) { _consumerException ??= ex; }
        try { DisposeBackend(); } catch (Exception ex) { _consumerException ??= ex; }
    }

    // Shutdown only: offers the backlog to Prev, one item at a time, until Prev refuses one or the Stop deadline passes.
    // Producers must be stopped first: on an SPSC Prev this thread becomes the only producer.
    private void TryDrainToPrev()
    {
        if (_running || Prev is not { } prev) return;
        while (ShouldKeepDraining() && _ring.TryConsume(out var item))
        {
            if (prev.TryDrainIn(in item)) continue;
            WriteToBackend(in item);
            return;
        }
    }

    private bool ShouldKeepDraining()
    {
        if (_running) return true;
        if (_ring.IsEmpty) return false;
        long deadline = Volatile.Read(ref _drainDeadlineTicks);
        return deadline == 0 || HfClock.NowTicks < deadline;
    }
}
