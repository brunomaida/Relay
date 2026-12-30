using System;
using System.Runtime.CompilerServices;

namespace Relay;

/// <summary>
/// Abstract base for a composable fallback dispatch pipeline.
/// T must be an unmanaged struct whose size is a positive multiple of 64 bytes (64, 128, 192, ...).
/// Zero counters in base — subclasses opt in via override.
/// </summary>
/// <remarks>
/// Hot path: <see cref="Enqueue"/> checks <see cref="IsHealthy"/> (short-circuit) then
/// <see cref="Accept"/>. On any failure, delegates to <see cref="Next"/> (if set) or drops silently.
/// The chain is decentralized — no orchestrator; each pipe manages its own health and routing.
/// <para>Thread safety: defined by the concrete subclass. <see cref="SpscQueueSink{T}"/> is
/// single-producer; <see cref="MpscQueueSink{T}"/> is multi-producer-safe via Interlocked CAS.
/// Do NOT wrap <see cref="Enqueue"/> in an external lock without confirming the subclass
/// topology — adding a monitor to a lock-free path costs ~1000 cycles per call with no benefit.</para>
/// </remarks>
public abstract class DispatchSink<T> : IDisposable where T : unmanaged
{
    /// <summary>Next pipe in the fallback chain. Set by <see cref="Builder.SinkChain{T,THead}"/>.</summary>
    public DispatchSink<T>? Next { get; internal set; }

    /// <summary>
    /// True when this pipe can accept items. Set and cleared exclusively by the consumer thread
    /// (or by internal capacity checks). Never written by the producer.
    /// </summary>
    public abstract bool IsHealthy { get; }

    /// <summary>
    /// When true, <see cref="Enqueue"/> continues to <see cref="Next"/> even after a successful
    /// local <see cref="Accept"/>. Default <c>false</c> = write-and-stop. Set via base ctor
    /// (<see cref="ForkSink{T}"/> passes <c>true</c>). Field, not virtual property — eliminates
    /// one vtable slot from the hot Enqueue path and removes a PGO-dependent indirect call.
    /// </summary>
    protected readonly bool PropagateAfterAccept;

    /// <param name="propagateAfterAccept">When true, Enqueue propagates to Next after a successful Accept.</param>
    protected DispatchSink(bool propagateAfterAccept = false) => PropagateAfterAccept = propagateAfterAccept;

    /// <summary>
    /// Routes <paramref name="item"/>: delivers locally when healthy, then either stops or
    /// propagates to <see cref="Next"/> based on <see cref="PropagateAfterAccept"/>. On any
    /// local failure (unhealthy or Accept=false), delegates to <see cref="Next"/> (or drops
    /// if <c>Next == null</c>).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Enqueue(in T item)
    {
        bool accepted = IsHealthy && Accept(in item);
        if (accepted && !PropagateAfterAccept) return;
        Next?.Enqueue(in item);
    }

    /// <summary>
    /// Attempts to deliver <paramref name="item"/> to this pipe's local backend or ring.
    /// Returns true on success, false to trigger fallback.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected abstract bool Accept(in T item);

    /// <summary>
    /// Takes one item from a stopping successor's backlog. True means this sink now owns the item; false leaves
    /// it with the caller. Never routes to <see cref="Next"/>, which can be the sink being drained.
    /// </summary>
    internal virtual bool TryDrainIn(in T item) => !PropagateAfterAccept && IsHealthy && Accept(in item);

    /// <summary>Forces any buffered items toward the backend.</summary>
    public abstract void Flush();

    /// <inheritdoc/>
    public abstract void Dispose();
}
