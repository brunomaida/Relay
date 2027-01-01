using System;
using System.Collections.Generic;
using System.IO;
using System.IO.Pipes;
using System.Linq;
using System.Net;
using System.Net.Http;
using System.Net.Sockets;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Relay.Builder;
using Relay.Sinks;
using Relay.Sinks.Observability.Seq;
using Xunit;

namespace Relay.Tests.SwanRoutes;

/// <summary>
/// Flow tests for the SWAN hot routes of Relay that drain twice at shutdown: the last fallback stops first and drains its
/// backlog to the middle sink, whose consumer is held on a first frame; the middle sink then stops and drains that backlog to
/// its own <c>Prev</c>, the exit (SWAN S10.17). <see cref="HeldBacklog"/> gates both stops, so neither drain depends on timing.
/// </summary>
[Trait("Category", "Integration")]
public sealed class ShutdownDrainCascadeRouteTests : IDisposable
{
    private static readonly byte[] Held = [0xFF, 0xFF, 0xFF, 0xFF]; // holds the middle sink's consumer; no backlog frame equals it

    private readonly string _dir = Directory.CreateTempSubdirectory("relay-swan-").FullName;

    public void Dispose()
    {
        if (Directory.Exists(_dir)) Directory.Delete(_dir, recursive: true);
    }

    /// <summary>
    /// Route <c>scan.in.app.out.relay.packetpredicate.invoke.9853a82e</c>: <c>Enqueue &gt; SpscQueueSink.Accept &gt; TryDrainToPrev &gt;
    /// PacketSink.TryDrainIn &gt; MpscQueueSink.Accept &gt; TryDrainToPrev &gt; FilterSink.TryDrainIn</c>. The predicate discards every
    /// frame, so the route ends at its exit: the filter's decision.
    /// </summary>
    [Fact]
    public void Enqueue_SpscBacklogDrainsToMpscThatDrainsToFilterPrev_PredicateSeesDrainedFrames()
    {
        var seen = new List<byte>();
        using var exit     = new GatedSpscSink();
        using var middle   = new GatedMpscSink();
        using var fallback = new GatedSpscSink();
        RelayBuilder.StartPacket(new FilterSink(p => { seen.AddRange(p); return false; }, exit)).To(middle).To(fallback);
        byte[] expected = HeldBacklog.Backlog();
        for (int i = 0; i < expected.Length; i += HeldBacklog.FrameBytes) fallback.Enqueue(expected.AsSpan(i, HeldBacklog.FrameBytes));

        middle.Start();
        middle.Enqueue(Held);
        middle.Gate.WaitEntered();
        fallback.Start();
        HeldBacklog.StopHeld(fallback.Stop, () => fallback.IsConsuming, fallback.Gate);
        seen.Should().BeEmpty("the middle sink is still held");
        HeldBacklog.StopHeld(middle.Stop, () => middle.IsConsuming, middle.Gate);

        byte[] keptByMiddle = middle.Gate.Written;
        keptByMiddle.Should().HaveCountGreaterThan(Held.Length, "the fallback's backlog beyond one batch drains to the middle sink");
        keptByMiddle[..Held.Length].Should().Equal(Held);
        seen.Should().NotBeEmpty("the middle sink's backlog beyond one batch drains to the filter");
        fallback.Gate.Written.Concat(keptByMiddle[Held.Length..]).Concat(seen).Should().Equal(expected);
    }

    /// <summary>
    /// Route <c>scan.in.app.out.system.io.filestream.write.4b709028</c>: <c>Enqueue &gt; MpscQueueSink.Accept &gt; TryDrainToPrev &gt;
    /// HttpBatchSink.TryDrainIn &gt; BatchSink.TryDrainIn &gt; SpscQueueSink.TryDrainIn &gt; PacketSink.TryDrainIn &gt;
    /// SpscQueueSink.Accept &gt; ConsumeLoop &gt; FileSink.WriteToBackend</c>. The file is complete before the file sink stops.
    /// </summary>
    [Fact]
    public void Enqueue_MpscBacklogDrainsToSeqSinkThatDrainsToFileSinkPrev_WriteToBackendWritesDrainedFrames()
    {
        var path = Path.Combine(_dir, "primary.bin");
        using var handler  = new GatedHttpHandler();
        using var http     = new HttpClient(handler);
        using var exit     = new FileSink(path, writeBufferCapacity: 1, flushIntervalMs: HeldBacklog.NoDeadlineMs);
        using var middle   = new SeqSink(http, "http://localhost", flushIntervalMs: 0);
        using var fallback = new GatedMpscSink();
        RelayBuilder.StartPacket(exit).To(middle).To(fallback);
        byte[] expected = HeldBacklog.Backlog();
        for (int i = 0; i < expected.Length; i += HeldBacklog.FrameBytes) fallback.Enqueue(expected.AsSpan(i, HeldBacklog.FrameBytes));

        exit.Start();
        middle.Start();
        middle.Enqueue(Held);
        handler.Gate.WaitEntered();
        fallback.Start();
        HeldBacklog.StopHeld(fallback.Stop, () => fallback.IsConsuming, fallback.Gate);
        byte[] kept    = fallback.Gate.Written;
        byte[] drained = expected[kept.Length..];
        drained.Should().NotBeEmpty("the backlog beyond one batch leaves the fallback");
        HeldBacklog.ReadShared(path).Should().BeEmpty("the middle sink is still held");
        HeldBacklog.StopHeld(middle.Stop, () => middle.IsConsuming, handler.Gate);

        SpinWait.SpinUntil(() => HeldBacklog.ReadShared(path).Length >= drained.Length, HeldBacklog.TimeoutMs).Should().BeTrue("WriteToBackend writes each drained frame, with no flush");
        HeldBacklog.ReadShared(path).Should().Equal(drained);
        kept.Concat(drained).Should().Equal(expected);
        handler.Gate.Written.Should().Equal(Held, "Seq posts no drained frame");
    }

    /// <summary>
    /// Route <c>scan.in.app.out.system.io.pipes.pipestream.write.efcd117b</c>: <c>Enqueue &gt; MpscQueueSink.Accept &gt; TryDrainToPrev &gt;
    /// FilterSink.TryDrainIn &gt; HttpBatchSink.TryDrainIn &gt; BatchSink.TryDrainIn &gt; SpscQueueSink.TryDrainIn &gt;
    /// PacketSink.TryDrainIn &gt; SpscQueueSink.Accept &gt; ConsumeLoop &gt; CloseBackend &gt; NamedPipeSink.FlushBackend</c>.
    /// </summary>
    [Fact]
    public async Task Enqueue_MpscBacklogDrainsThroughFilterToSeqSinkThatDrainsToPipePrev_CloseFlushWritesDrainedFrames()
    {
        var pipeName = "relay-swan-pipe-" + Guid.NewGuid().ToString("N");
        var seen     = new List<byte>();
        using var server  = new NamedPipeServerStream(pipeName, PipeDirection.In, 1, PipeTransmissionMode.Byte, PipeOptions.None);
        var connect       = Task.Run(server.WaitForConnection);
        using var handler = new GatedHttpHandler();
        using var http    = new HttpClient(handler);
        using var exit    = new NamedPipeSink(pipeName, flushIntervalMs: HeldBacklog.NoDeadlineMs);
        await connect.WaitAsync(TimeSpan.FromMilliseconds(HeldBacklog.TimeoutMs));
        using var middle   = new SeqSink(http, "http://localhost", flushIntervalMs: 0);
        using var fallback = new GatedMpscSink();
        RelayBuilder.StartPacket(exit).To(middle);
        RelayBuilder.StartPacket(new FilterSink(p => { seen.AddRange(p); return true; }, middle)).To(fallback);
        byte[] expected = HeldBacklog.Backlog();
        for (int i = 0; i < expected.Length; i += HeldBacklog.FrameBytes) fallback.Enqueue(expected.AsSpan(i, HeldBacklog.FrameBytes));

        exit.Start();
        middle.Start();
        middle.Enqueue(Held);
        handler.Gate.WaitEntered();
        fallback.Start();
        HeldBacklog.StopHeld(fallback.Stop, () => fallback.IsConsuming, fallback.Gate);
        byte[] kept    = fallback.Gate.Written;
        byte[] drained = expected[kept.Length..];
        drained.Should().NotBeEmpty("the backlog beyond one batch leaves the fallback");
        HeldBacklog.StopHeld(middle.Stop, () => middle.IsConsuming, handler.Gate);
        var read = Task.Run(() => HeldBacklog.ReadExactly(server, 2 * drained.Length));
        exit.Stop(HeldBacklog.TimeoutMs);

        SpinWait.SpinUntil(() => read.IsCompleted, HeldBacklog.TimeoutMs).Should().BeTrue("the close flush writes every drained frame");
        (await read).Should().Equal(HeldBacklog.Framed(drained));
        seen.Should().Equal(drained, "the predicate sees each drained frame once, in order");
        kept.Concat(drained).Should().Equal(expected);
        handler.Gate.Written.Should().Equal(Held, "Seq posts no drained frame");
    }

    /// <summary>
    /// Route <c>scan.in.app.out.tcp.5c8643c0</c>: <c>Enqueue &gt; MpscQueueSink.Accept &gt; TryDrainToPrev &gt; BatchSink.TryDrainIn &gt;
    /// SpscQueueSink.TryDrainIn &gt; PacketSink.TryDrainIn &gt; SpscQueueSink.Accept &gt; ConsumeLoop &gt; CloseBackend &gt;
    /// TcpSink.FlushBackend &gt; SendAll</c>.
    /// </summary>
    [Fact]
    public async Task Enqueue_MpscBacklogDrainsToBatchSinkThatDrainsToTcpSinkPrev_CloseFlushSendsDrainedFrames()
    {
        using var listener = new Socket(AddressFamily.InterNetwork, SocketType.Stream, ProtocolType.Tcp);
        listener.Bind(new IPEndPoint(IPAddress.Loopback, 0));
        listener.Listen(1);
        using var exit     = new TcpSink("127.0.0.1", ((IPEndPoint)listener.LocalEndPoint!).Port, flushIntervalMs: HeldBacklog.NoDeadlineMs);
        using var middle   = new GatedBatchSink();
        using var fallback = new GatedMpscSink();
        using var peer     = await listener.AcceptAsync().WaitAsync(TimeSpan.FromMilliseconds(HeldBacklog.TimeoutMs));
        RelayBuilder.StartPacket(exit).To(middle).To(fallback);
        byte[] expected = HeldBacklog.Backlog();
        for (int i = 0; i < expected.Length; i += HeldBacklog.FrameBytes) fallback.Enqueue(expected.AsSpan(i, HeldBacklog.FrameBytes));

        exit.Start();
        middle.Start();
        middle.Enqueue(Held);
        middle.Gate.WaitEntered();
        fallback.Start();
        HeldBacklog.StopHeld(fallback.Stop, () => fallback.IsConsuming, fallback.Gate);
        byte[] kept    = fallback.Gate.Written;
        byte[] drained = expected[kept.Length..];
        drained.Should().NotBeEmpty("the backlog beyond one batch leaves the fallback");
        HeldBacklog.StopHeld(middle.Stop, () => middle.IsConsuming, middle.Gate);
        peer.Available.Should().Be(0, "no flush runs before the exit sink's close");
        using var stream = new NetworkStream(peer);
        var read = Task.Run(() => HeldBacklog.ReadExactly(stream, 2 * drained.Length));
        exit.Stop(HeldBacklog.TimeoutMs);

        SpinWait.SpinUntil(() => read.IsCompleted, HeldBacklog.TimeoutMs).Should().BeTrue("the close flush sends every drained frame");
        (await read).Should().Equal(HeldBacklog.Framed(drained));
        kept.Concat(drained).Should().Equal(expected);
        middle.Gate.Written.Should().Equal(Held, "the batch sink flushes no drained frame");
    }
}
