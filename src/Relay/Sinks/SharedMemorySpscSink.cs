using System;
using System.Buffers.Binary;
using System.IO.MemoryMappedFiles;
using System.Runtime.CompilerServices;
using System.Runtime.Versioning;
using System.Threading;

namespace Relay.Sinks;

/// <summary>
/// Synchronous <see cref="PacketSink"/> that writes payloads to a named
/// <see cref="MemoryMappedFile"/> ring buffer using the Log2 SharedMemorySink wire protocol.
/// </summary>
/// <remarks>
/// <para>
/// <b>Producer topology: single-producer, multi-process-reader (SPSC at the producer level).</b><br/>
/// Only one producer thread — and only one producing process — may call <see cref="PacketSink.Enqueue"/>
/// concurrently. Multiple producers, even from different processes, produce undefined behavior
/// (torn writes, invisible frames). <see cref="SharedMemorySpscSink"/> intentionally removes the
/// previous <c>Interlocked.CompareExchange</c> claim-before-write pattern that falsely implied
/// MPSC tolerance.
/// </para>
/// <para>
/// <b>Publish ordering guarantee:</b> the payload is fully copied to shared memory BEFORE
/// <c>WriteIdx</c> is advanced via <see cref="Volatile.Write"/>. An explicit
/// <see cref="Thread.MemoryBarrier"/> between the last store and the index publish ensures
/// readers in other processes never observe a partial frame. Cost: ~10–30 extra cycles per
/// frame vs. the previous CAS-first ordering (Codex estimate; see SharedMemorySinkBenchmarks).
/// </para>
/// <para>
/// <b>MMF layout (128-byte header):</b><br/>
/// CL0 [0..63]:  Magic(4) + DataCapacity(4) + WriteIndex(4) + pad(52)<br/>
/// CL1 [64..127]: ReadIndex(4) + pad(60)<br/>
/// [128..] Data area: [4B BE length][N bytes payload] ... (ring-wrapped)
/// </para>
/// <para>
/// <b>WriteIndex semantics:</b> modular int, wraps on every increment
/// (<c>newIdx = (oldIdx + frameLen) % _dataCapacity</c>). Matches Log2 exactly.
/// </para>
/// <para>
/// <b>Platform:</b> Named MMFs require Windows. Will throw on other platforms.
/// </para>
/// </remarks>
// unsealed to allow [Obsolete] SharedMemorySink compat shim in _Compat/
[SupportedOSPlatform("windows")]
public unsafe class SharedMemorySpscSink : PacketSink
{
    // Must match Log2 SharedMemorySink exactly — "LG2\0" = 0x4C473200
    private const uint SHM_MAGIC     = 0x4C473200u;
    private const int  HEADER_SIZE   = 128;
    private const int  WRITE_IDX_OFF = 8;
    private const int  READ_IDX_OFF  = 64;

    private readonly MemoryMappedFile         _mmf;
    private readonly MemoryMappedViewAccessor _view;
    private readonly byte*                    _ptr;
    private readonly int                      _dataCapacity;
    private          bool                     _disposed;

    /// <summary>
    /// Creates or opens a named MMF ring buffer compatible with Log2's SharedMemorySink.
    /// </summary>
    /// <param name="name">Named MMF identifier (e.g. "Local\\my-shm"). Must match the Log2 producer.</param>
    /// <param name="totalCapacity">Total MMF size in bytes, including the 128-byte header.
    /// Must exceed 128. Ignored when opening an existing mapping.</param>
    public SharedMemorySpscSink(string name, int totalCapacity = 4 * 1024 * 1024)
    {
        if (totalCapacity <= HEADER_SIZE)
            throw new ArgumentException("totalCapacity must exceed 128B header.", nameof(totalCapacity));

        _dataCapacity = totalCapacity - HEADER_SIZE;
        _mmf          = MemoryMappedFile.CreateOrOpen(name, totalCapacity);
        _view         = _mmf.CreateViewAccessor(0, totalCapacity);

        byte* ptr = null;
        _view.SafeMemoryMappedViewHandle.AcquirePointer(ref ptr);
        _ptr = ptr;

        // Initialize header only if we are the first creator (CAS on magic field).
        // Matches Log2 SharedMemorySink conditional-init pattern for CreateOrOpen safety.
        if (Interlocked.CompareExchange(ref *(int*)_ptr, (int)SHM_MAGIC, 0) == 0)
        {
            *(int*)(_ptr + 4) = _dataCapacity;
            Volatile.Write(ref *(int*)(_ptr + WRITE_IDX_OFF), 0);
            Volatile.Write(ref *(int*)(_ptr + READ_IDX_OFF),  0);
        }
    }

    /// <inheritdoc/>
    public override bool IsHealthy
    {
        get
        {
            int write = Volatile.Read(ref *(int*)(_ptr + WRITE_IDX_OFF));
            int read  = Volatile.Read(ref *(int*)(_ptr + READ_IDX_OFF));
            // Compute unread bytes in the ring (modular distance)
            int unread = (write - read + _dataCapacity) % _dataCapacity;
            return unread < _dataCapacity;
        }
    }

    /// <inheritdoc/>
    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected override bool Accept(ReadOnlySpan<byte> payload)
    {
        int frameLen = 4 + payload.Length;
        if (frameLen > _dataCapacity) return false;

        // SPSC: producer is the sole writer of WriteIdx — plain read, no CAS.
        int oldIdx = Volatile.Read(ref *(int*)(_ptr + WRITE_IDX_OFF));
        int newIdx = (oldIdx + frameLen) % _dataCapacity;

        byte* data = _ptr + HEADER_SIZE;

        // Fast path: frame fits without wrapping — direct write, no stackalloc or loop.
        if (oldIdx + frameLen <= _dataCapacity)
        {
            BinaryPrimitives.WriteInt32BigEndian(new Span<byte>(data + oldIdx, 4), payload.Length);
            payload.CopyTo(new Span<byte>(data + oldIdx + 4, payload.Length));
            // Barrier: all payload stores must be visible before WriteIdx advances.
            // Readers in other processes observe WriteIdx only AFTER full frame is in memory.
            Thread.MemoryBarrier();
            Volatile.Write(ref *(int*)(_ptr + WRITE_IDX_OFF), newIdx);
            return true;
        }

        // Slow path: frame wraps — ring-modular write for length prefix and payload.
        Span<byte> lenBuf = stackalloc byte[4];
        BinaryPrimitives.WriteInt32BigEndian(lenBuf, payload.Length);
        WriteRing(data, _dataCapacity, oldIdx, lenBuf);
        WriteRing(data, _dataCapacity, (oldIdx + 4) % _dataCapacity, payload);
        // Barrier: same ordering guarantee — wrap path too.
        Thread.MemoryBarrier();
        Volatile.Write(ref *(int*)(_ptr + WRITE_IDX_OFF), newIdx);
        return true;
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    private static void WriteRing(byte* data, int capacity, int offset, ReadOnlySpan<byte> src)
    {
        int remaining = src.Length;
        int srcOff    = 0;
        while (remaining > 0)
        {
            int chunk = Math.Min(remaining, capacity - offset);
            src.Slice(srcOff, chunk).CopyTo(new Span<byte>(data + offset, chunk));
            offset    = (offset + chunk) % capacity;
            srcOff   += chunk;
            remaining -= chunk;
        }
    }

    // Accept has no full check, so a drained frame could overwrite one the reader has not read.
    internal override bool TryDrainIn(ReadOnlySpan<byte> payload) => false;

    /// <inheritdoc/>
    public override void Flush() { }

    /// <inheritdoc/>
    public override void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        _view.SafeMemoryMappedViewHandle.ReleasePointer();
        _view.Dispose();
        _mmf.Dispose();
    }
}
