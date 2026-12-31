using System;
using FluentAssertions;
using Relay.Pipes;
using Xunit;
using static Relay.Tests.Pipes.PipeTestSupport;

namespace Relay.Tests.Pipes;

/// <summary><see cref="PipeBroadcastSink{T}"/> and <see cref="ReconnectingPipeReader{T}"/> together over real pipes.</summary>
[Trait("Category", "Integration")]
public sealed class PipeEndToEndTests
{
    private const int Items    = 10_000;
    private const int WarmUp   = 1_000;
    private const int Capacity = 16_384; // holds Items + WarmUp: no ring can fill

    [Fact]
    public void TwoReaders_ReceiveSameSequence()
    {
        string name = NewPipeName();
        using var sink   = StartedSink(name);
        using var first  = StartedReader(name);
        using var second = StartedReader(name);
        WaitUntil(() => sink.ConnectedClients == 2);

        Publish(sink, 0, Items);

        ReadNumbers(first, Items).Should().Equal(Numbers(0, Items));
        ReadNumbers(second, Items).Should().Equal(Numbers(0, Items));
        sink.DroppedRingFull.Should().Be(0);
    }

    [Fact]
    public void SinkRestart_ReadersReconnect()
    {
        string name = NewPipeName();
        using var first  = StartedReader(name);
        using var second = StartedReader(name);
        using (var before = StartedSink(name))
        {
            WaitUntil(() => before.ConnectedClients == 2);
            Publish(before, 0, 10);
            ReadNumbers(first, 10).Should().Equal(Numbers(0, 10));
            ReadNumbers(second, 10).Should().Equal(Numbers(0, 10));
        }

        using var after = StartedSink(name);
        WaitUntil(() => after.ConnectedClients == 2);
        Publish(after, 10, 10);

        ReadNumbers(first, 10).Should().Equal(Numbers(10, 10));
        ReadNumbers(second, 10).Should().Equal(Numbers(10, 10));
    }

    [Fact]
    public void Enqueue_WithTwoClients_AllocatesZero()
    {
        string name = NewPipeName();
        using var sink   = StartedSink(name);
        using var first  = StartedReader(name);
        using var second = StartedReader(name);
        WaitUntil(() => sink.ConnectedClients == 2);
        Publish(sink, 0, WarmUp);

        long before    = GC.GetAllocatedBytesForCurrentThread();
        Publish(sink, WarmUp, Items);
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        allocated.Should().Be(0);
        // Both clients took every item, so the measured calls were publishes and not drops.
        ReadNumbers(first, WarmUp + Items).Should().Equal(Numbers(0, WarmUp + Items));
        ReadNumbers(second, WarmUp + Items).Should().Equal(Numbers(0, WarmUp + Items));
    }

    [Fact]
    public void TryRead_AllocatesZero()
    {
        string name = NewPipeName();
        using var sink   = StartedSink(name);
        using var reader = StartedReader(name);
        WaitUntil(() => sink.ConnectedClients == 1);
        Publish(sink, 0, WarmUp + Items);
        ReadInOrder(reader, 0, WarmUp).Should().Be(WarmUp);

        long before    = GC.GetAllocatedBytesForCurrentThread();
        int  read      = ReadInOrder(reader, WarmUp, Items);
        long allocated = GC.GetAllocatedBytesForCurrentThread() - before;

        read.Should().Be(Items);
        allocated.Should().Be(0);
    }

    private static PipeBroadcastSink<Entry64> StartedSink(string name)
    {
        var sink = new PipeBroadcastSink<Entry64>(name, Capacity, maxClients: 2);
        sink.Start();
        return sink;
    }

    private static ReconnectingPipeReader<Entry64> StartedReader(string name)
    {
        var reader = new ReconnectingPipeReader<Entry64>(name, Capacity, initialBackoffMs: 10, maxBackoffMs: 50);
        reader.Start();
        return reader;
    }

    private static void Publish(PipeBroadcastSink<Entry64> sink, int first, int count)
    {
        Entry64 item = default;
        for (int i = 0; i < count; i++)
        {
            item.A = first + i;
            sink.Enqueue(in item);
        }
    }

    /// <summary>
    /// Reads numbered records without an allocation of its own, unlike <see cref="ReadNumbers"/>. Returns how many
    /// arrived in order before the deadline.
    /// </summary>
    private static int ReadInOrder(ReconnectingPipeReader<Entry64> reader, int first, int count)
    {
        long deadline = Environment.TickCount64 + TimeoutMs;
        int  read     = 0;
        while (read < count && Environment.TickCount64 < deadline)
        {
            if (!reader.TryRead(out Entry64 item)) continue;
            if (item.A != first + read) break;
            read++;
        }
        return read;
    }
}
