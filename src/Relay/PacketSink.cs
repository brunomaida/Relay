using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;

namespace Relay;

/// <summary>
/// Abstract base for a composable fallback dispatch pipeline over variable-length byte payloads.
/// Parallel hierarchy to <see cref="DispatchSink{T}"/>; share no types by design.
/// </summary>
/// <remarks>
/// Payload semantics: the <c>ReadOnlySpan&lt;byte&gt;</c> passed to <see cref="Accept"/> is valid
/// for the duration of the call only. Implementations that buffer must copy before returning.
/// <para>Thread safety: defined by the concrete subclass. <see cref="SpscQueueSink"/> is
/// single-producer; <see cref="MpscQueueSink"/> is multi-producer-safe via Interlocked CAS.
/// Do NOT wrap <see cref="Enqueue"/> in an external lock without confirming the subclass
/// topology — adding a monitor to a lock-free path costs ~1000 cycles per call with no benefit.</para>
/// </remarks>
public abstract class PacketSink : IDisposable
{
    /// <summary>Next sink in the fallback chain. Set by builder or test wiring.</summary>
    public PacketSink? Next { get; internal set; }

    /// <summary>
    /// True when this sink can accept payloads. Written exclusively by the consumer thread
    /// (on backend failure or recovery); never written by the producer.
    /// </summary>
    public abstract bool IsHealthy { get; }

    /// <summary>
    /// When true, <see cref="Enqueue"/> continues to <see cref="Next"/> after a successful
    /// local <see cref="Accept"/> — enabling fork/audit patterns. Set via base ctor
    /// (<see cref="ForkSink"/> passes <c>true</c>). Field, not virtual property — eliminates
    /// one vtable slot from the hot Enqueue path and removes a PGO-dependent indirect call.
    /// </summary>
    public readonly bool PropagateAfterAccept;

    /// <param name="propagateAfterAccept">When true, Enqueue propagates to Next after a successful Accept.</param>
    protected PacketSink(bool propagateAfterAccept = false) => PropagateAfterAccept = propagateAfterAccept;

    [StructLayout(LayoutKind.Explicit, Size = 128)]
    private struct PaddedDropCount
    {
        [FieldOffset(64)] public long Value;
    }

    private PaddedDropCount _dropCount;

    /// <summary>
    /// Cumulative count of payloads dropped at this terminal sink — observed when Next is null
    /// and either IsHealthy is false or Accept returned false. Read on cold path only;
    /// Volatile.Read for atomic 8-byte read on x64/arm64.
    /// </summary>
    public long DropCount => Volatile.Read(ref _dropCount.Value);

    /// <summary>
    /// Delivers <paramref name="payload"/> to this sink only — does not fall through to
    /// <see cref="Next"/>. Returns true on success, false when the local buffer is full or
    /// the backend is unhealthy.
    /// Use when the caller must distinguish "accepted" from "overflow" without silent-drop
    /// semantics (e.g. never-drop response queues that throw on overflow instead).
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public bool TryEnqueue(ReadOnlySpan<byte> payload) => IsHealthy && Accept(payload);

    /// <summary>
    /// Routes <paramref name="payload"/>: delivers locally when healthy, then propagates to
    /// <see cref="Next"/> if <see cref="PropagateAfterAccept"/> is true. Falls through to
    /// <see cref="Next"/> on failure, or counts as a drop if <c>Next == null</c>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    public void Enqueue(ReadOnlySpan<byte> payload)
    {
        if (IsHealthy && Accept(payload))
        {
            if (PropagateAfterAccept) Next?.Enqueue(payload);
            return;
        }

        if (Next is { } next)
        {
            next.Enqueue(payload);
            return;
        }

        // Terminal drop — Next is null and either IsHealthy is false or Accept returned false.
        Interlocked.Increment(ref _dropCount.Value);
    }

    /// <summary>
    /// Attempts to deliver <paramref name="payload"/> to this sink's local buffer or backend.
    /// Returns true on success, false to trigger fallback to <see cref="Next"/>.
    /// </summary>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected abstract bool Accept(ReadOnlySpan<byte> payload);

    /// <summary>
    /// Takes one payload from a stopping successor's backlog. True means this sink now owns the payload; false leaves
    /// it with the caller. Never routes to <see cref="Next"/>, which can be the sink being drained.
    /// </summary>
    internal virtual bool TryDrainIn(ReadOnlySpan<byte> payload) => !PropagateAfterAccept && IsHealthy && Accept(payload);

    /// <summary>Flushes any buffered payloads to the backend. Consumer-thread-only semantics
    /// for subclasses with a consumer thread; safe to call from any thread otherwise.</summary>
    public abstract void Flush();

    /// <inheritdoc/>
    public abstract void Dispose();
}
