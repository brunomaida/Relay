using System;
using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.IO;
using System.Linq;
using System.Threading;
using FluentAssertions;
using Relay.Builder;
using Relay.Sinks;
using Relay.Tests.TestSinks;
using Xunit;

namespace Relay.Tests.SwanRoutes;

/// <summary>
/// Drain behaviour of a queue fallback filled through <see cref="PacketSink.TryEnqueue"/>; these tests prove no SWAN route
/// (<see cref="ShutdownDrainToPrevRouteTests"/>, <see cref="ShutdownDrainCascadeRouteTests"/> and <see cref="ShutdownDrainUnixSocketRouteTests"/>
/// hold the route tests). The backlog is in the fallback's ring before its <c>Start</c>; its <c>Stop</c> flips <c>_running</c> while the
/// one-record-per-write backend still holds the backlog, so the next flush-deadline hit (<c>flushIntervalMs: 0</c>) drains the rest to
/// <c>Prev</c>. Each test asserts in its body an effect only <c>Prev.TryDrainIn</c> can produce.
/// </summary>
[Trait("Category", "Integration")]
public sealed class PacketSinkTryEnqueueDrainRouteTests : IDisposable
{
    private const int TimeoutMs     = 30_000;  // bounds each Stop's drain and the wait after it: one write per record, 100 000 records
    private const int RingBytes     = 1 << 20; // fallback and Prev rings: 1 048 576 B
    private const int BacklogFrames = 100_000; // 8 B records (800 000 B) fit RingBytes; Stop must land before the consumer empties it
    private const int NoDeadlineMs  = 60_000;  // no deadline flush runs within a test

    private readonly string _dir = Directory.CreateTempSubdirectory("relay-swan-").FullName;

    public void Dispose()
    {
        if (Directory.Exists(_dir)) Directory.Delete(_dir, recursive: true);
    }

    /// <summary>
    /// Drain behaviour, no SWAN route: an SPSC fallback offers its backlog to a filter <c>Prev</c>
    /// (<c>TryDrainToPrev &gt; FilterSink.TryDrainIn</c>), and the predicate discards every drained frame.
    /// </summary>
    [Fact]
    public void TryEnqueue_SpscFallbackBacklogDrainsToFilterPrev_PredicateDiscardsDrainedFrames()
    {
        var fallbackPath = Path.Combine(_dir, "fallback.bin");
        var seen         = new ConcurrentQueue<byte[]>();
        var downstream   = new CollectingSink();
        var filter       = new FilterSink(p => { seen.Enqueue(p.ToArray()); return false; }, downstream);
        using var fallback = new FileSink(fallbackPath, writeBufferCapacity: 1, ringCapacity: RingBytes, flushIntervalMs: 0);
        RelayBuilder.StartPacket(filter).To(fallback);
        byte[] expected = Frames(BacklogFrames);

        int accepted = 0;
        for (int i = 0; i < BacklogFrames; i++)
            if (fallback.TryEnqueue(expected.AsSpan(i * sizeof(int), sizeof(int)))) accepted++;
        accepted.Should().Be(BacklogFrames, "the fallback's ring holds the whole backlog");
        fallback.Start();
        fallback.Stop(drainTimeoutMs: TimeoutMs);

        SpinWait.SpinUntil(() => Delivered(ReadShared(fallbackPath), seen).AsSpan().SequenceEqual(expected), TimeoutMs).Should().BeTrue("every backlog frame lands once, in order, across the fallback file and the predicate");
        seen.Should().NotBeEmpty("the fallback's backlog beyond one batch must drain to Prev, the filter");
        downstream.Received.Should().BeEmpty("the predicate discards every drained frame");
        Delivered(ReadShared(fallbackPath), seen).Should().Equal(expected);
    }

    /// <summary>
    /// Drain behaviour, no SWAN route: an MPSC fallback offers its backlog to a <c>FileSink</c> <c>Prev</c>
    /// (<c>TryDrainToPrev &gt; SpscQueueSink.TryDrainIn</c>), which writes the drained frames to the primary file.
    /// </summary>
    [Fact]
    public void TryEnqueue_MpscFallbackBacklogDrainsToFileSinkPrev_WritesDrainedFramesToPrimaryFile()
    {
        var primaryPath  = Path.Combine(_dir, "primary.bin");
        var fallbackPath = Path.Combine(_dir, "fallback.bin");
        using var primary  = new FileSink(primaryPath, writeBufferCapacity: 1, ringCapacity: RingBytes, flushIntervalMs: NoDeadlineMs);
        using var fallback = new FileMpscSink(fallbackPath, ringCapacity: RingBytes, flushIntervalMs: 0);
        RelayBuilder.StartPacket(primary).To(fallback);
        byte[] expected = Frames(BacklogFrames);

        int accepted = 0;
        for (int i = 0; i < BacklogFrames; i++)
            if (fallback.TryEnqueue(expected.AsSpan(i * sizeof(int), sizeof(int)))) accepted++;
        accepted.Should().Be(BacklogFrames, "the fallback's ring holds the whole backlog");
        primary.Start();
        fallback.Start();
        fallback.Stop(drainTimeoutMs: TimeoutMs);
        primary.Stop(drainTimeoutMs: TimeoutMs);

        SpinWait.SpinUntil(() => Delivered(ReadShared(fallbackPath), ReadShared(primaryPath)).AsSpan().SequenceEqual(expected), TimeoutMs).Should().BeTrue("every backlog frame lands once, in order, across the fallback and primary files");
        ReadShared(primaryPath).Should().NotBeEmpty("the fallback's backlog beyond one batch must drain to Prev, the primary");
        Delivered(ReadShared(fallbackPath), ReadShared(primaryPath)).Should().Equal(expected);
    }

    /// <summary>
    /// Drain behaviour, no SWAN route: the same MPSC drain, seen from the fallback's consumer
    /// (<c>ConsumeLoop &gt; TryDrainToPrev</c>).
    /// </summary>
    [Fact]
    public void TryEnqueue_MpscFallbackConsumerDrainsBacklogToFileSinkPrev_WritesDrainedFramesToPrimaryFile()
    {
        var primaryPath  = Path.Combine(_dir, "primary.bin");
        var fallbackPath = Path.Combine(_dir, "fallback.bin");
        using var primary  = new FileSink(primaryPath, writeBufferCapacity: 1, ringCapacity: RingBytes, flushIntervalMs: NoDeadlineMs);
        using var fallback = new FileMpscSink(fallbackPath, ringCapacity: RingBytes, flushIntervalMs: 0);
        RelayBuilder.StartPacket(primary).To(fallback);
        byte[] expected = Frames(BacklogFrames);

        int accepted = 0;
        for (int i = 0; i < BacklogFrames; i++)
            if (fallback.TryEnqueue(expected.AsSpan(i * sizeof(int), sizeof(int)))) accepted++;
        accepted.Should().Be(BacklogFrames, "the fallback's ring holds the whole backlog");
        primary.Start();
        fallback.Start();
        fallback.Stop(drainTimeoutMs: TimeoutMs);
        primary.Stop(drainTimeoutMs: TimeoutMs);

        SpinWait.SpinUntil(() => Delivered(ReadShared(fallbackPath), ReadShared(primaryPath)).AsSpan().SequenceEqual(expected), TimeoutMs).Should().BeTrue("every backlog frame lands once, in order, across the fallback and primary files");
        ReadShared(primaryPath).Should().NotBeEmpty("the fallback's consumer must drain its backlog beyond one batch to Prev, the primary");
        Delivered(ReadShared(fallbackPath), ReadShared(primaryPath)).Should().Equal(expected);
    }

    // The sink may still hold the file open for write after Stop (Join result ignored): read with FileShare.ReadWrite.
    private static byte[] ReadShared(string path)
    {
        if (!File.Exists(path)) return [];
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        var bytes = new byte[stream.Length];
        stream.ReadExactly(bytes);
        return bytes;
    }

    // The fallback's kept bytes followed by the frames it drained to Prev.
    private static byte[] Delivered(byte[] kept, byte[] drained) => [.. kept, .. drained];

    private static byte[] Delivered(byte[] kept, ConcurrentQueue<byte[]> drained) => [.. kept, .. drained.SelectMany(static f => f)];

    private static byte[] Frames(int count)
    {
        var bytes = new byte[count * sizeof(int)];
        for (int i = 0; i < count; i++)
            BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(i * sizeof(int)), i);
        return bytes;
    }

    /// <summary>
    /// Chain sink, not a helper: src/ has no concrete packet <see cref="MpscQueueSink"/> (precedent: <c>MpscQueueSinkPacketTests.InMemoryMpscByteSink</c>).
    /// Like a <c>FileSink</c> with a one-byte write buffer, each record is its own write, which widens the window between
    /// <c>Stop</c> and the consumer emptying its ring.
    /// </summary>
    private sealed class FileMpscSink : MpscQueueSink
    {
        private readonly string _path;
        private FileStream?     _stream;

        public FileMpscSink(string path, int ringCapacity, int flushIntervalMs)
            : base(ringCapacity, flushIntervalMs, "swan-file-mpsc") => _path = path;

        protected override void WriteToBackend(ReadOnlySpan<byte> payload)
        {
            _stream ??= new FileStream(_path, FileMode.Append, FileAccess.Write, FileShare.Read, bufferSize: 1, useAsync: false);
            _stream.Write(payload);
            _stream.Flush();
        }

        protected override void FlushBackend()      { }
        protected override void TryRecoverBackend() { }

        protected override void DisposeBackend()
        {
            _stream?.Dispose();
            _stream = null;
        }
    }
}
