using System;
using System.Diagnostics;
using System.Runtime.CompilerServices;
using System.Threading;
using Prim.Time;

namespace Relay.Pipes;

/// <summary>
/// Broadcasts every item to up to <see cref="MaxClients"/> named-pipe clients. Each client has its own ring and thread,
/// so a slow or dead client costs only its own slot, and the producer never waits for one.
/// </summary>
/// <remarks>
/// <para>Thread safety: <c>single-producer</c>. Call <see cref="Start"/>, <see cref="Stop"/> and <see cref="Dispose"/>
/// from one thread at a time.</para>
/// <para>Delivery is live only. Nothing is kept while no client is connected, and what a client did not read is lost
/// with it. A new client may receive at most one stale item, published while the previous client was leaving.</para>
/// <para><see cref="DispatchSink{T}.Next"/> receives the items that no client took. Stop in this order: the producer,
/// this sink, then <c>Next</c>. A queue sink that stops first offers its backlog back to this sink while this one is
/// healthy: clients then get those items late, and each refused one counts in <see cref="DroppedRingFull"/>.</para>
/// <para>Without a <c>Next</c> this sink reports healthy even with no client, so that the drop is counted. Give it its
/// own <c>Next</c> when it is a branch of a <see cref="MultiSink{T}"/>.</para>
/// <para>Any unmanaged <typeparamref name="T"/> works. Prefer a multiple of 64 bytes at high rates; another size
/// cannot use a typed queue sink as <c>Next</c>, whose constructor rejects it.</para>
/// </remarks>
/// <typeparam name="T">The record written to the pipe as raw bytes. Both ends must agree on its layout.</typeparam>
public sealed class PipeBroadcastSink<T> : DispatchSink<T> where T : unmanaged
{
    private const int MaxClientsLimit = 254; // Windows: 255 means unlimited
    private const int JoinLimitMs     = 1_000;

    private const int PhaseCreated = 0;
    private const int PhaseRunning = 1;
    private const int PhaseStopped = 2;

    private readonly PipeSlot<T>[] _slots;

    private int  _phase;
    private long _droppedNoClient; // producer-owned

    /// <summary>Allocates one ring per client position. No pipe exists before <see cref="Start"/>.</summary>
    /// <param name="pipeName">Name of the pipe, without a prefix.</param>
    /// <param name="ringCapacity">
    /// Items per client ring, a positive power of two. Every ring is committed here: 65,536 items of 64 bytes are 4 MiB per client.
    /// </param>
    /// <param name="maxClients">Clients served at the same time, from 1 to 254. A further client waits for a free slot.</param>
    /// <exception cref="ArgumentException">
    /// <paramref name="pipeName"/> is empty, <paramref name="ringCapacity"/> is not a positive power of two, or
    /// <paramref name="maxClients"/> is out of range.
    /// </exception>
    public PipeBroadcastSink(string pipeName, int ringCapacity, int maxClients = 4)
    {
        ArgumentException.ThrowIfNullOrEmpty(pipeName);
        ArgumentOutOfRangeException.ThrowIfLessThan(maxClients, 1);
        ArgumentOutOfRangeException.ThrowIfGreaterThan(maxClients, MaxClientsLimit);

        _slots = new PipeSlot<T>[maxClients];
        for (int i = 0; i < maxClients; i++)
            _slots[i] = new PipeSlot<T>(pipeName, i, ringCapacity, maxClients);
    }

    /// <summary>Clients served at the same time.</summary>
    public int MaxClients => _slots.Length;

    /// <summary>Clients that receive items now.</summary>
    public int ConnectedClients
    {
        get
        {
            int count = 0;
            foreach (var slot in _slots)
                if (slot.Accepting) count++;
            return count;
        }
    }

    /// <summary>Items refused by a full client ring, summed over all slots. One item counts once per full ring.</summary>
    public long DroppedRingFull
    {
        get
        {
            long sum = 0;
            foreach (var slot in _slots) sum += slot.DroppedRingFull;
            return sum;
        }
    }

    /// <summary>Items dropped because no client was connected and no <see cref="DispatchSink{T}.Next"/> was set.</summary>
    public long DroppedNoClient => Volatile.Read(ref _droppedNoClient);

    /// <summary>
    /// Items accepted for a client and lost when it left or the sink stopped, summed over all slots: what was still in its
    /// ring, plus every item of a write that failed or was cancelled. A write that succeeded is never counted, even if the
    /// client did not read it; on Windows a write that was blocked when the client left can end that way.
    /// </summary>
    public long DiscardedOnDisconnect
    {
        get
        {
            long sum = 0;
            foreach (var slot in _slots) sum += slot.Discarded;
            return sum;
        }
    }

    /// <summary>The most recent failure of any slot, or null. A client that leaves during a write can count as one.</summary>
    public Exception? LastError
    {
        get
        {
            PipeError? latest = null;
            foreach (var slot in _slots)
                if (slot.Error is { } error && (latest is null || error.Ticks > latest.Ticks)) latest = error;
            return latest?.Exception;
        }
    }

    /// <summary>
    /// False before <see cref="Start"/> and once <see cref="Stop"/> begins. Between them, true when a client is connected
    /// or <see cref="DispatchSink{T}.Next"/> is null.
    /// </summary>
    public override bool IsHealthy =>
        Volatile.Read(ref _phase) == PhaseRunning && (Next is null || AnyAccepting());

    /// <summary>Items refused by the full ring of one slot.</summary>
    /// <param name="slot">Slot index, from 0 to <see cref="MaxClients"/> - 1.</param>
    public long GetDroppedRingFull(int slot) => _slots[slot].DroppedRingFull;

    /// <summary>Opens the pipe and starts one thread per client position. A second call does nothing.</summary>
    /// <exception cref="InvalidOperationException">The sink was stopped. Create a new one.</exception>
    public void Start()
    {
        switch (Interlocked.CompareExchange(ref _phase, PhaseRunning, PhaseCreated))
        {
            case PhaseRunning: return;
            case PhaseStopped: throw new InvalidOperationException("A stopped sink cannot start again. Create a new one.");
        }
        foreach (var slot in _slots) slot.Start();
    }

    /// <summary>
    /// Refuses new items, writes what connected clients still have in their rings, and closes every connection.
    /// Returns after <paramref name="drainTimeoutMs"/> plus at most 1 s, even if a thread is stuck. A second call does nothing.
    /// </summary>
    /// <param name="drainTimeoutMs">Time shared by all clients to read their items. What is left then is discarded.</param>
    public void Stop(int drainTimeoutMs = 5_000)
    {
        if (Interlocked.Exchange(ref _phase, PhaseStopped) == PhaseStopped) return;
        foreach (var slot in _slots) slot.BeginStop();
        JoinAll(drainTimeoutMs);
        foreach (var slot in _slots) slot.Cancel();
        JoinAll(JoinLimitMs);
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected override bool Accept(in T item)
    {
        bool connected = false;
        bool taken     = false;
        foreach (var slot in _slots)
        {
            if (!slot.Accepting) continue;
            connected = true;
            taken    |= slot.TryPublish(in item);
        }
        if (!connected && Next is null) Volatile.Write(ref _droppedNoClient, _droppedNoClient + 1);
        return taken;
    }

    /// <summary>Does nothing: each batch is written to the pipe at once.</summary>
    public override void Flush() { }

    /// <summary>
    /// Stops the sink and frees the rings. The producer must have stopped. The ring of a thread that did not end is
    /// leaked instead of freed under it.
    /// </summary>
    public override void Dispose()
    {
        Stop();
        foreach (var slot in _slots)
            if (slot.Join(TimeSpan.Zero)) slot.FreeRing();
    }

    private bool AnyAccepting()
    {
        foreach (var slot in _slots)
            if (slot.Accepting) return true;
        return false;
    }

    // One deadline shared by all slots, not one per slot.
    private void JoinAll(int limitMs)
    {
        long start = HfClock.NowTicks;
        foreach (var slot in _slots)
        {
            var left = TimeSpan.FromMilliseconds(limitMs) - Stopwatch.GetElapsedTime(start);
            slot.Join(left > TimeSpan.Zero ? left : TimeSpan.Zero);
        }
    }
}
