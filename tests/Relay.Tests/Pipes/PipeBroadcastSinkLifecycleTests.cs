using System;
using System.Diagnostics;
using System.Linq;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Relay.Builder;
using Relay.Pipes;
using Xunit;
using static Relay.Tests.Pipes.PipeTestSupport;

namespace Relay.Tests.Pipes;

/// <summary>Disconnects, failures and stop of <see cref="PipeBroadcastSink{T}"/> over real pipes.</summary>
[Trait("Category", "Integration")]
public sealed class PipeBroadcastSinkLifecycleTests
{
    [Fact]
    public void IdleClient_Closes_SlotIsFreed()
    {
        string name = NewPipeName();
        using var sink = Started(name);
        var client = Connected(name, sink, expectedClients: 1);

        client.Dispose();

        WaitUntil(() => sink.ConnectedClients == 0);
    }

    [Fact]
    public async Task Connect_ClientBeyondMax_ServedAfterSlotFrees()
    {
        string name = NewPipeName();
        using var sink   = Started(name, maxClients: 2);
        using var first  = Connected(name, sink, expectedClients: 1);
        using var second = Connected(name, sink, expectedClients: 2);
        using var third  = new RawPipeClient(name);

        // On Windows the connect itself waits for a free slot, so both steps run on their own thread.
        var handshake = RunBlocking(() => { third.Connect(); return third.ReadExactly(PipeHandshake.Size); });
        (await Task.WhenAny(handshake, Task.Delay(300))).Should().NotBeSameAs(handshake, "both slots are busy");
        first.Dispose();

        PipeHandshake.IsValid(await handshake, 64).Should().BeTrue();
    }

    [LinuxFact]
    public void QueuedClient_SurvivesOnlySlotFreed()
    {
        string name = NewPipeName();
        using var sink  = Started(name, maxClients: 1);
        using var first = Connected(name, sink, expectedClients: 1);
        using var queued = new RawPipeClient(name);
        queued.Connect();

        first.Dispose();

        PipeHandshake.IsValid(queued.ReadExactly(PipeHandshake.Size), 64).Should().BeTrue();
    }

    [LinuxFact]
    public void AbandonedClients_DoNotDelayLiveClient()
    {
        string name = NewPipeName();
        using var sink   = Started(name, maxClients: 2);
        using var first  = Connected(name, sink, expectedClients: 1);
        using var second = Connected(name, sink, expectedClients: 2);
        for (int i = 0; i < 5; i++)
        {
            using var abandoned = new RawPipeClient(name);
            abandoned.Connect();
        }
        using var live = new RawPipeClient(name);
        live.Connect();

        first.Dispose();

        PipeHandshake.IsValid(live.ReadExactly(PipeHandshake.Size, timeoutMs: 2_000), 64).Should().BeTrue();
    }

    [Fact]
    public void Disconnect_LeftoverItems_CountedAndNotSentToNextClient()
    {
        string name = NewPipeName();
        using var sink = Started(name, ringCapacity: 256, maxClients: 1);
        var first = Connected(name, sink, expectedClients: 1);
        StallClient(sink);

        first.Dispose();
        // Linux also counts the interrupted batch. Windows reports that write as done, so only the full ring counts.
        int minDiscarded = OperatingSystem.IsWindows() ? 256 : 257;
        WaitUntil(() => sink.ConnectedClients == 0 && sink.DiscardedOnDisconnect >= minDiscarded);
        using var second = Connected(name, sink, expectedClients: 1);
        for (int i = 1; i <= 10; i++) sink.Enqueue(new Entry64 { A = i });

        ReadItems<Entry64>(second, 10).Select(e => e.A).Should().Equal(Enumerable.Range(1, 10).Select(i => (long)i));
    }

    [Fact]
    public void Stop_BlockedWrite_ReturnsWithinLimit()
    {
        string name = NewPipeName();
        using var sink   = Started(name, ringCapacity: 256);
        using var client = Connected(name, sink, expectedClients: 1);
        StallClient(sink);

        long elapsedMs = TimeMs(() => sink.Stop(200));

        elapsedMs.Should().BeInRange(150, 2_000);
        sink.DiscardedOnDisconnect.Should().BeGreaterThan(0);
        sink.LastError.Should().BeNull("a cancelled write is part of the stop");
    }

    [Fact]
    public void Stop_WaitingForClient_ReturnsAtOnce()
    {
        using var sink = Started(NewPipeName());

        long elapsedMs = TimeMs(() => sink.Stop());

        elapsedMs.Should().BeLessThan(1_000);
        sink.LastError.Should().BeNull();
    }

    [Fact]
    public void Stop_ReadingClient_ReceivesRemainingItems()
    {
        string name = NewPipeName();
        using var sink   = Started(name);
        using var client = Connected(name, sink, expectedClients: 1);

        for (int i = 0; i < 100; i++) sink.Enqueue(new Entry64 { A = i });
        long elapsedMs = TimeMs(() => sink.Stop());

        elapsedMs.Should().BeLessThan(1_000, "a client that stays connected must not hold the stop");
        ReadItems<Entry64>(client, 100).Select(e => e.A).Should().Equal(Enumerable.Range(0, 100).Select(i => (long)i));
        sink.LastError.Should().BeNull();
        sink.DiscardedOnDisconnect.Should().Be(0);
    }

    [Fact]
    public void Slot_TryOpenAfterBeginStop_ReturnsFalse()
    {
        var open    = new PipeSlot<Entry64>(NewPipeName(), index: 0, ringCapacity: 16, maxClients: 1);
        var stopped = new PipeSlot<Entry64>(NewPipeName(), index: 0, ringCapacity: 16, maxClients: 1);
        stopped.BeginStop();

        open.TryPublish(default).Should().BeTrue("a producer that saw the gate open can publish after it closed");
        open.TryOpen().Should().BeTrue();
        open.Accepting.Should().BeTrue();
        open.Discarded.Should().Be(1, "the next client must not get that item");
        stopped.TryOpen().Should().BeFalse();
        stopped.Accepting.Should().BeFalse();

        open.FreeRing();
        stopped.FreeRing();
    }

    [Fact]
    public void Stop_ThenNextStops_WithStalledClient_Ends()
    {
        string name = NewPipeName();
        using var next   = new GatedNext();
        using var sink   = RelayBuilder.Start<Entry64, PipeBroadcastSink<Entry64>>(new(name, 256)).To(next).Build();
        using var client = StartAndConnect(name, sink);
        next.Start();
        StallClient(sink);
        long target = sink.DroppedRingFull + 20;
        while (sink.DroppedRingFull < target) sink.Enqueue(default);

        sink.Stop(200);
        next.Gate.Set();
        long elapsedMs = TimeMs(() => next.Stop(2_000));

        elapsedMs.Should().BeLessThan(1_000);
        next.Written.Should().Be(sink.DroppedRingFull, "a stopped sink takes nothing back from Next");
    }

    [Fact]
    public void Enqueue_AfterStop_GoesToNext()
    {
        var next = new CountingNext<Entry64>();
        using var sink = RelayBuilder.Start<Entry64, PipeBroadcastSink<Entry64>>(new(NewPipeName(), 16)).To(next).Build();
        sink.Start();
        sink.Stop();

        sink.Enqueue(default);

        next.Received.Should().Be(1);
    }

    [LinuxFact]
    public void UnusablePath_ProcessSurvives()
    {
        using var sink = Started("/nonexistent-relay/p");

        WaitUntil(() => sink.LastError is not null);
        long elapsedMs = TimeMs(() => sink.Stop());

        elapsedMs.Should().BeLessThan(1_000);
    }

    [LinuxFact]
    public void UnusablePath_WaitsBeforeRetry()
    {
        using var sink = Started("/nonexistent-relay/p", maxClients: 1);
        WaitUntil(() => sink.LastError is not null);
        var first = sink.LastError;

        Thread.Sleep(300);

        sink.LastError.Should().BeSameAs(first, "every retry records a new exception, and the next one is 1 s away");
    }

    [Fact]
    public void NameHeldByOtherServer_ServesAfterRelease()
    {
        string name = NewPipeName();
        var holder = new RawPipeServer(name, maxInstances: 1);
        using var sink = Started(name);
        WaitUntil(() => sink.LastError is not null);

        holder.Dispose();

        using var client = Connected(name, sink, expectedClients: 1);
    }

    [Fact]
    public void StopAndDispose_Repeated_DoNotThrow()
    {
        var stopped = Started(NewPipeName());
        stopped.Stop();
        stopped.Stop();
        stopped.Dispose();
        stopped.Dispose();
        stopped.Stop();

        new PipeBroadcastSink<Entry64>(NewPipeName(), 16).Dispose();
        Started(NewPipeName()).Dispose();
    }

    [Fact]
    public void ConnectDisconnect_WhilePublishing_Survives()
    {
        string name = NewPipeName();
        using var sink = Started(name, ringCapacity: 1_024, maxClients: 2);
        bool publishing = true;
        var producer = new Thread(() => { while (Volatile.Read(ref publishing)) sink.Enqueue(default); });
        producer.Start();
        try
        {
            for (int i = 0; i < 100; i++)
            {
                using var client = new RawPipeClient(name);
                client.Connect();
                PipeHandshake.IsValid(client.ReadExactly(PipeHandshake.Size), 64).Should().BeTrue();
            }
        }
        finally
        {
            Volatile.Write(ref publishing, false);
            producer.Join();
        }

        WaitUntil(() => sink.ConnectedClients == 0);
        using var last = Connected(name, sink, expectedClients: 1);
        sink.Enqueue(new Entry64 { A = 7 });
        ReadItems<Entry64>(last, 1)[0].A.Should().Be(7);
    }

    private static PipeBroadcastSink<Entry64> Started(string name, int ringCapacity = 1_024, int maxClients = 4)
    {
        var sink = new PipeBroadcastSink<Entry64>(name, ringCapacity, maxClients);
        sink.Start();
        return sink;
    }

    private static RawPipeClient StartAndConnect(string name, PipeBroadcastSink<Entry64> sink)
    {
        sink.Start();
        return Connected(name, sink, expectedClients: 1);
    }

    private static long TimeMs(Action action)
    {
        var watch = Stopwatch.StartNew();
        action();
        return watch.ElapsedMilliseconds;
    }

    // Own thread: pipe completions need the pool that a blocked test task would hold.
    private static Task<TResult> RunBlocking<TResult>(Func<TResult> work) =>
        Task.Factory.StartNew(work, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);

    /// <summary>A queue sink whose backend waits until <see cref="Gate"/> opens.</summary>
    private sealed class GatedNext() : SpscQueueSink<Entry64>(ringCapacity: 4_096, flushIntervalMs: 1, "gated-next")
    {
        private long _written;

        public readonly ManualResetEventSlim Gate = new();

        public long Written => Volatile.Read(ref _written);

        protected override void WriteToBackend(in Entry64 item) { Gate.Wait(); Interlocked.Increment(ref _written); }
        protected override void FlushBackend()      { }
        protected override void TryRecoverBackend() { }
        protected override void DisposeBackend()    { }
    }
}

/// <summary>A <see cref="FactAttribute"/> skipped off Linux: it relies on the accept queue of a Unix socket or on its paths.</summary>
file sealed class LinuxFactAttribute : FactAttribute
{
    public LinuxFactAttribute()
    {
        if (!OperatingSystem.IsLinux()) Skip = "Linux only: named pipes over Unix sockets.";
    }
}
