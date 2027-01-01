using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Sockets;
using System.Runtime.Versioning;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Relay.Builder;
using Relay.Sinks;
using Xunit;

namespace Relay.Tests.SwanRoutes;

/// <summary>
/// Flow test for the SWAN hot route of Relay that drains a stopping fallback to a <see cref="UnixSocketSink"/> (SWAN S10.17).
/// Split from <see cref="ShutdownDrainToPrevRouteTests"/> because the sink carries <c>[SupportedOSPlatform("linux"/"macos")]</c>
/// (CA1416 at the call site).
/// </summary>
[SupportedOSPlatform("linux")]
[SupportedOSPlatform("macos")]
[Trait("Category", "Integration")]
public sealed class ShutdownDrainUnixSocketRouteTests : IDisposable
{
    private readonly string _dir = Directory.CreateTempSubdirectory("relay-swan-").FullName;

    public void Dispose()
    {
        if (Directory.Exists(_dir)) Directory.Delete(_dir, recursive: true);
    }

    /// <summary>
    /// Route <c>scan.in.app.out.ipc.d72ad005</c>: <c>Enqueue &gt; MpscQueueSink.Accept &gt; TryDrainToPrev &gt; FilterSink.TryDrainIn &gt;
    /// SpscQueueSink.TryDrainIn &gt; PacketSink.TryDrainIn &gt; SpscQueueSink.Accept &gt; ConsumeLoop &gt; CloseBackend &gt;
    /// UnixSocketSink.FlushBackend &gt; SendAll</c>.
    /// </summary>
    [Fact]
    public async Task Enqueue_MpscBacklogDrainsThroughFilterPrevToUnixSocketSink_CloseFlushSendsDrainedFrames()
    {
        var sockPath = Path.Combine(_dir, "d72ad005.sock");
        var seen     = new List<byte>();
        using var listener = new Socket(AddressFamily.Unix, SocketType.Stream, ProtocolType.Unspecified);
        listener.Bind(new UnixDomainSocketEndPoint(sockPath));
        listener.Listen(1);
        using var primary  = new UnixSocketSink(sockPath, flushIntervalMs: HeldBacklog.NoDeadlineMs);
        using var fallback = new GatedMpscSink();
        var accept = Task.Run(listener.Accept);
        SpinWait.SpinUntil(() => accept.IsCompleted, HeldBacklog.TimeoutMs).Should().BeTrue("the sink connects in its constructor");
        using var peer = await accept;
        RelayBuilder.StartPacket(new FilterSink(p => { seen.AddRange(p); return true; }, primary)).To(fallback);
        byte[] expected = HeldBacklog.Backlog();
        for (int i = 0; i < expected.Length; i += HeldBacklog.FrameBytes) fallback.Enqueue(expected.AsSpan(i, HeldBacklog.FrameBytes));

        primary.Start();
        fallback.Start();
        HeldBacklog.StopHeld(fallback.Stop, () => fallback.IsConsuming, fallback.Gate);
        byte[] kept    = fallback.Gate.Written;
        byte[] drained = expected[kept.Length..];
        drained.Should().NotBeEmpty("the backlog beyond one batch leaves the fallback");
        peer.Available.Should().Be(0, "no flush runs before the primary's close");
        primary.Stop(HeldBacklog.TimeoutMs);

        SpinWait.SpinUntil(() => peer.Available >= 2 * drained.Length, HeldBacklog.TimeoutMs).Should().BeTrue("the close flush sends every drained frame");
        Receive(peer, 2 * drained.Length).Should().Equal(HeldBacklog.Framed(drained));
        seen.Should().Equal(drained, "the predicate sees each drained frame once, in order");
        kept.Concat(drained).Should().Equal(expected);
    }

    // Called once Available covers count, so Receive never blocks.
    private static byte[] Receive(Socket peer, int count)
    {
        var bytes = new byte[count];
        int got = 0, read;
        while (got < count && (read = peer.Receive(bytes.AsSpan(got))) > 0) got += read;
        return bytes;
    }
}
