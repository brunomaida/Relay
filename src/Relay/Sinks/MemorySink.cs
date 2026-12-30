using System;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using Relay.Memory;

namespace Relay.Sinks;

/// <summary>
/// Last-resort native-memory circular ring pipe.
/// Writes to an unmanaged circular buffer (<see cref="NativeMemory.AllocZeroed"/>).
/// Never throws IOException; <see cref="IsHealthy"/> is false only when the ring is full.
/// Drain via <see cref="DrainTo"/> when the primary pipe recovers.
/// </summary>
/// <remarks>
/// <para>Thread safety: <c>single-producer per instance</c>. Only one thread may call
/// <see cref="DispatchSink{T}.Enqueue"/> at a time. <see cref="DrainTo"/> must be called from
/// a single recovery thread and never concurrently with <c>Enqueue</c>. No CAS — plain
/// reads/writes on <c>_head</c> and <c>_tail</c> suffice under x86/x64 TSO with a single
/// producer. <see cref="DrainTo"/> callers must establish happens-before externally before
/// the first <see cref="DrainTo"/> call. Do NOT wrap <c>Enqueue</c> in an external lock — adding a
/// monitor costs ~1000 cycles per call with no benefit.</para>
/// </remarks>
// unsealed to allow [Obsolete] RamSink compat shim in _Compat/
public unsafe class MemorySink<T> : DispatchSink<T> where T : unmanaged
{
    private const int DefaultCapacity = 1 << 23; // 8_388_608 entries — ~512 MB for T=64B

    private readonly T*    _buffer;
    private readonly long  _capacity;
    private readonly long  _mask;
    private readonly nuint _bytesAllocated;

    private long _head;
    private long _tail;
    private bool _disposed;

    public MemorySink(long capacity = DefaultCapacity)
    {
        if (capacity <= 0 || (capacity & (capacity - 1)) != 0)
            throw new ArgumentException("Capacity must be a positive power of two.", nameof(capacity));

        _capacity       = capacity;
        _mask           = capacity - 1;
        _bytesAllocated = (nuint)(capacity * sizeof(T));
        _buffer         = (T*)LazyNativeBuffer.AllocZeroed(_bytesAllocated);
    }

    /// <summary>True when the ring has at least one free slot.</summary>
    public override bool IsHealthy => _tail - _head < _capacity;

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    protected override bool Accept(in T item)
    {
        if (_tail - _head >= _capacity) return false;
        _buffer[_tail & _mask] = item;
        _tail++;
        return true;
    }

    /// <summary>
    /// Drains all buffered items to <paramref name="target"/> in FIFO order.
    /// Stops early if <paramref name="target"/> becomes unhealthy.
    /// Call from a single thread (typically <paramref name="target"/>'s consumer recovery path).
    /// </summary>
    public void DrainTo(DispatchSink<T> target)
    {
        while (_head < _tail)
        {
            if (!target.IsHealthy) break;
            target.Enqueue(in _buffer[_head & _mask]);
            _head++;
        }
    }

    // No consumer thread empties this ring at shutdown, so a drained item would be lost on Dispose.
    internal override bool TryDrainIn(in T item) => false;

    public override void Flush() { }

    ~MemorySink()
    {
        if (!_disposed)
            LazyNativeBuffer.Free(_buffer, _bytesAllocated);
    }

    public override void Dispose()
    {
        if (_disposed) return;
        _disposed = true;
        LazyNativeBuffer.Free(_buffer, _bytesAllocated);
        GC.SuppressFinalize(this);
    }
}
