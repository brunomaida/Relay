using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Net.Http;
using FluentAssertions;
using Microsoft.AspNetCore.Builder;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.TestHost;
using Microsoft.Extensions.Hosting;
using Relay.Builder;
using Relay.Sinks;
using Relay.Sinks.Observability.Seq;
using Xunit;

namespace Relay.Tests.SwanRoutes;

/// <summary>
/// Flow tests for the SWAN hot routes of Relay that enter at <see cref="PacketSink.Enqueue"/> on a queue fallback, drain its
/// backlog to <c>Prev</c> at <c>Stop</c> (<c>TryDrainToPrev &gt; TryDrainIn</c>) and exit through <c>Prev</c> (SWAN S10.17).
/// <see cref="HeldBacklog"/> gates each <c>Stop</c>, so the drained remainder never depends on timing. Each test asserts that
/// every frame lands once, in order, across the fallback and the exit.
/// </summary>
[Trait("Category", "Integration")]
public sealed class ShutdownDrainToPrevRouteTests : IDisposable
{
    private static readonly DateTime Day = new(2026, 11, 25, 0, 0, 0, DateTimeKind.Utc);

    private readonly string _dir = Directory.CreateTempSubdirectory("relay-swan-").FullName;

    public void Dispose()
    {
        if (Directory.Exists(_dir)) Directory.Delete(_dir, recursive: true);
    }

    /// <summary>
    /// Route <c>scan.in.app.out.system.io.filestream.write.66972ff1</c>: <c>Enqueue &gt; MpscQueueSink.Accept &gt; TryDrainToPrev &gt;
    /// SpscQueueSink.TryDrainIn &gt; PacketSink.TryDrainIn &gt; SpscQueueSink.Accept &gt; ConsumeLoop &gt; CloseBackend &gt;
    /// RotatingFileSink.FlushBackend &gt; FlushToStream</c>.
    /// </summary>
    [Fact]
    public void Enqueue_MpscBacklogDrainsToRotatingFileSinkPrev_CloseFlushWritesDrainedFrames()
    {
        var path = Path.Combine(_dir, "route-20261125.0000.log");
        using var primary  = new RotatingFileSink(_dir, "route", flushIntervalMs: HeldBacklog.NoDeadlineMs, utcNow: static () => Day);
        using var fallback = new GatedMpscSink();
        RelayBuilder.StartPacket(primary).To(fallback);
        byte[] expected = HeldBacklog.Backlog();
        for (int i = 0; i < expected.Length; i += HeldBacklog.FrameBytes) fallback.Enqueue(expected.AsSpan(i, HeldBacklog.FrameBytes));

        primary.Start();
        fallback.Start();
        HeldBacklog.StopHeld(fallback.Stop, () => fallback.IsConsuming, fallback.Gate);
        byte[] kept = fallback.Gate.Written;
        HeldBacklog.ReadShared(path).Should().BeEmpty("no flush runs before the primary's close");
        primary.Stop(HeldBacklog.TimeoutMs);

        byte[] drained = HeldBacklog.ReadShared(path);
        drained.Should().NotBeEmpty("the backlog beyond one batch drains to Prev, the rotating file");
        kept.Concat(drained).Should().Equal(expected);
    }

    /// <summary>
    /// Route <c>scan.in.app.out.system.io.filestream.write.c1b2b8eb</c>: <c>Enqueue &gt; MpscQueueSink.Accept &gt; TryDrainToPrev &gt;
    /// FilterSink.TryDrainIn &gt; PacketSink.TryDrainIn &gt; SpscQueueSink.Accept &gt; ConsumeLoop &gt; CloseBackend &gt;
    /// FileSink.FlushBackend &gt; FlushToStream</c>.
    /// </summary>
    [Fact]
    public void Enqueue_MpscBacklogDrainsThroughFilterPrevToFileSink_CloseFlushWritesDrainedFrames()
    {
        var path = Path.Combine(_dir, "primary.bin");
        var seen = new List<byte>();
        using var primary  = new FileSink(path, flushIntervalMs: HeldBacklog.NoDeadlineMs);
        using var fallback = new GatedMpscSink();
        RelayBuilder.StartPacket(new FilterSink(p => { seen.AddRange(p); return true; }, primary)).To(fallback);
        byte[] expected = HeldBacklog.Backlog();
        for (int i = 0; i < expected.Length; i += HeldBacklog.FrameBytes) fallback.Enqueue(expected.AsSpan(i, HeldBacklog.FrameBytes));

        primary.Start();
        fallback.Start();
        HeldBacklog.StopHeld(fallback.Stop, () => fallback.IsConsuming, fallback.Gate);
        byte[] kept = fallback.Gate.Written;
        HeldBacklog.ReadShared(path).Should().BeEmpty("no flush runs before the primary's close");
        primary.Stop(HeldBacklog.TimeoutMs);

        byte[] drained = HeldBacklog.ReadShared(path);
        drained.Should().NotBeEmpty("the backlog beyond one batch drains through the filter to the file");
        seen.Should().Equal(drained, "the predicate sees each drained frame once, before the file does");
        kept.Concat(drained).Should().Equal(expected);
    }

    /// <summary>
    /// Route <c>scan.in.app.out.seq.f91df968</c>: <c>Enqueue &gt; MpscQueueSink.Accept &gt; TryDrainToPrev &gt; FilterSink.TryDrainIn &gt;
    /// BatchSink.TryDrainIn &gt; SpscQueueSink.TryDrainIn &gt; PacketSink.TryDrainIn &gt; SpscQueueSink.Accept &gt; ConsumeLoop &gt;
    /// CloseBackend &gt; BatchSink.FlushBackend &gt; FlushScratch &gt; HttpBatchSink.OnFlush</c>, against an in-memory <c>TestServer</c>.
    /// </summary>
    [Fact]
    public void Enqueue_MpscBacklogDrainsThroughFilterPrevToSeqSink_CloseFlushPostsDrainedFrames()
    {
        var posts = new ConcurrentQueue<byte[]>();
        var seen  = new List<byte>();
        using var host     = StartServer(posts);
        using var http     = host.GetTestServer().CreateClient();
        using var primary  = new SeqSink(http, "http://localhost", flushIntervalMs: HeldBacklog.NoDeadlineMs);
        using var fallback = new GatedMpscSink();
        RelayBuilder.StartPacket(new FilterSink(p => { seen.AddRange(p); return true; }, primary)).To(fallback);
        byte[] expected = HeldBacklog.Backlog();
        for (int i = 0; i < expected.Length; i += HeldBacklog.FrameBytes) fallback.Enqueue(expected.AsSpan(i, HeldBacklog.FrameBytes));

        primary.Start();
        fallback.Start();
        HeldBacklog.StopHeld(fallback.Stop, () => fallback.IsConsuming, fallback.Gate);
        byte[] kept = fallback.Gate.Written;
        posts.Should().BeEmpty("no flush runs before the primary's close");
        primary.Stop(HeldBacklog.TimeoutMs);

        posts.Should().ContainSingle("the close flush posts the drained frames as one batch");
        byte[] drained = posts.Single();
        seen.Should().Equal(drained, "the predicate sees each drained frame once, before Seq does");
        kept.Concat(drained).Should().Equal(expected);
    }

    private static IHost StartServer(ConcurrentQueue<byte[]> posts) =>
        new HostBuilder().ConfigureWebHost(web =>
        {
            web.UseTestServer();
            web.Configure(app => app.Run(async ctx =>
            {
                using var body = new MemoryStream();
                await ctx.Request.Body.CopyToAsync(body);
                posts.Enqueue(body.ToArray());
            }));
        }).Start();
}
