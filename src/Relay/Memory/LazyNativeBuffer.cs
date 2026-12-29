using System;
using System.Runtime.InteropServices;

namespace Relay.Memory;

/// <summary>
/// Zeroed native memory that stays non-resident until written: <c>calloc</c> maps zero pages on demand,
/// while <c>Prim.Buffers.NativeBuffer</c> clears, and so commits, every page. For large buffers that most
/// runs never touch. Unaligned: free only via <see cref="Free"/>, never via the Prim aligned free.
/// </summary>
internal static unsafe class LazyNativeBuffer
{
    /// <summary>Bytes currently outstanding via <see cref="AllocZeroed"/> on this thread. Diagnostics only.</summary>
    /// <remarks>
    /// <c>[ThreadStatic]</c>: reconciles only when allocation and free run on the same thread. A free from
    /// the GC finalizer thread decrements that thread's slot instead of the allocating thread's.
    /// </remarks>
    [ThreadStatic] internal static long BytesOutstanding;

    /// <summary>Allocates <paramref name="byteCount"/> zeroed bytes, unaligned. Free only via <see cref="Free"/>.</summary>
    internal static void* AllocZeroed(nuint byteCount)
    {
        if (byteCount == 0)
            throw new ArgumentOutOfRangeException(nameof(byteCount), "Byte count must be positive.");

        void* ptr = NativeMemory.AllocZeroed(byteCount);
        BytesOutstanding += (long)byteCount;
        return ptr;
    }

    /// <summary>Frees memory allocated by <see cref="AllocZeroed"/>. Never call on aligned allocations.</summary>
    internal static void Free(void* ptr, nuint byteCount)
    {
        NativeMemory.Free(ptr);
        BytesOutstanding -= (long)byteCount;
    }
}
