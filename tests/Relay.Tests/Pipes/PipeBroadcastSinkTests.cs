using System;
using System.Linq;
using FluentAssertions;
using Relay.Builder;
using Relay.Pipes;
using Xunit;
using static Relay.Tests.Pipes.PipeTestSupport;

namespace Relay.Tests.Pipes;

/// <summary>Fan-out, routing to <c>Next</c> and drop counters of <see cref="PipeBroadcastSink{T}"/> over real pipes.</summary>
[Trait("Category", "Integration")]
public sealed class PipeBroadcastSinkTests
{
    [Fact]
    public void Connect_FirstBytes_AreHandshake()
    {
        string name = NewPipeName();
        using var sink   = Started<Entry64>(name, ringCapacity: 16);
        using var client = new RawPipeClient(name);

        client.Connect();

        PipeHandshake.IsValid(client.ReadExactly(PipeHandshake.Size), 64).Should().BeTrue();
    }

    [Fact]
    public void Enqueue_TwoClients_BothReceiveSameSequence()
    {
        string name = NewPipeName();
        using var sink = Started<Entry64>(name, ringCapacity: 1_024);
        using var a    = Connected(name, sink, expectedClients: 1);
        using var b    = Connected(name, sink, expectedClients: 2);

        for (int i = 0; i < 1_000; i++) sink.Enqueue(new Entry64 { A = i });

        long[] expected = Enumerable.Range(0, 1_000).Select(i => (long)i).ToArray();
        ReadItems<Entry64>(a, 1_000).Select(e => e.A).Should().Equal(expected);
        ReadItems<Entry64>(b, 1_000).Select(e => e.A).Should().Equal(expected);
        sink.DroppedRingFull.Should().Be(0);
    }

    [Fact]
    public void Enqueue_40BytePayload_RoundTrips()
    {
        string name = NewPipeName();
        using var sink   = Started<Entry40>(name, ringCapacity: 1_024);
        using var client = new RawPipeClient(name);
        client.Connect();
        PipeHandshake.IsValid(client.ReadExactly(PipeHandshake.Size), 40).Should().BeTrue();
        WaitUntil(() => sink.ConnectedClients == 1);

        for (int i = 0; i < 1_000; i++) sink.Enqueue(new Entry40 { Value = i });

        ReadItems<Entry40>(client, 1_000).Select(e => e.Value).Should().Equal(Enumerable.Range(0, 1_000).Select(i => (long)i));
    }

    [Fact]
    public void Enqueue_NoClientNoNext_CountsDrop()
    {
        using var sink = Started<Entry64>(NewPipeName(), ringCapacity: 16);

        for (int i = 0; i < 3; i++) sink.Enqueue(default);

        sink.DroppedNoClient.Should().Be(3);
        sink.IsHealthy.Should().BeTrue();
    }

    [Fact]
    public void Enqueue_NoClientWithNext_GoesToNext()
    {
        var next = new CountingNext<Entry64>();
        using var sink = Chained(NewPipeName(), next);
        sink.Start();

        for (int i = 0; i < 3; i++) sink.Enqueue(default);

        next.Received.Should().Be(3);
        sink.DroppedNoClient.Should().Be(0);
        sink.IsHealthy.Should().BeFalse();
    }

    [Fact]
    public void Enqueue_OneStalledClient_OtherReceivesAll()
    {
        string name = NewPipeName();
        var next = new CountingNext<Entry64>();
        using var sink = Chained(name, next, maxClients: 2);
        sink.Start();
        using var stalled = Connected(name, sink, expectedClients: 1);
        using var reader  = Connected(name, sink, expectedClients: 2);

        // Paced by the reader, one ring per round: only the ring of the stalled client can stay full.
        const int perRound = 16;
        long deadline   = Environment.TickCount64 + TimeoutMs;
        int  first      = 0;
        int  fullRounds = 0;
        while (fullRounds < 10 && Environment.TickCount64 < deadline)
        {
            long before = sink.DroppedRingFull;
            for (int i = 0; i < perRound; i++) sink.Enqueue(new Entry64 { A = first + i });
            ReadItems<Entry64>(reader, perRound).Select(e => e.A).Should().Equal(Numbers(first, perRound));
            first     += perRound;
            fullRounds = sink.DroppedRingFull == before + perRound ? fullRounds + 1 : 0;
        }

        fullRounds.Should().Be(10, "a late slot thread drops now and then, a stalled client drops every item");
        Enumerable.Range(0, sink.MaxClients).Select(sink.GetDroppedRingFull).Should().ContainSingle(d => d > 0)
            .Which.Should().Be(sink.DroppedRingFull);
        next.Received.Should().Be(0);
    }

    [Fact]
    public void Enqueue_AllClientsFull_GoesToNext()
    {
        string name = NewPipeName();
        var next = new CountingNext<Entry64>();
        using var sink   = Chained(name, next, ringCapacity: 256);
        sink.Start();
        using var client = Connected(name, sink, expectedClients: 1);

        StallClient(sink);

        next.Received.Should().BeGreaterThan(0).And.Be(sink.DroppedRingFull);
    }

    [Fact]
    public void IsHealthy_BeforeStart_IsFalse()
    {
        using var alone   = new PipeBroadcastSink<Entry64>(NewPipeName(), 16);
        using var chained = Chained(NewPipeName(), new CountingNext<Entry64>());

        alone.IsHealthy.Should().BeFalse();
        chained.IsHealthy.Should().BeFalse();
    }

    [Fact]
    public void Start_AfterStop_Throws()
    {
        using var sink = Started<Entry64>(NewPipeName(), ringCapacity: 16);
        sink.Start(); // second call: no-op
        sink.Stop();

        sink.Invoking(s => s.Start()).Should().Throw<InvalidOperationException>();
    }

    [Theory]
    [InlineData("", 16, 4)]
    [InlineData("rp-x", 16, 0)]
    [InlineData("rp-x", 16, 255)]
    [InlineData("rp-x", 3, 4)]
    public void Ctor_InvalidArguments_Throw(string name, int ringCapacity, int maxClients)
    {
        Action create = () => _ = new PipeBroadcastSink<Entry64>(name, ringCapacity, maxClients);

        create.Should().Throw<ArgumentException>();
    }

    private static PipeBroadcastSink<T> Started<T>(string name, int ringCapacity) where T : unmanaged
    {
        var sink = new PipeBroadcastSink<T>(name, ringCapacity);
        sink.Start();
        return sink;
    }

    private static PipeBroadcastSink<Entry64> Chained(string name, DispatchSink<Entry64> next, int maxClients = 4, int ringCapacity = 16)
    {
        var sink = new PipeBroadcastSink<Entry64>(name, ringCapacity, maxClients);
        return RelayBuilder.Start<Entry64, PipeBroadcastSink<Entry64>>(sink).To(next).Build();
    }
}
