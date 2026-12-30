using System;
using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.Diagnostics;
using System.Linq;
using System.Reflection;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Relay;
using Relay.Sinks;
using Xunit;

namespace Relay.Tests;

/// <summary>
/// Shutdown contract of the four queue sinks: the drain to <c>Prev</c> ends, each item lands exactly once,
/// a throwing backend close never leaves the consumer thread, and a live consumer keeps its native ring.
/// </summary>
public sealed class QueueSinkShutdownTests
{
    private const int Backlog       = 1_000;  // more than one 256-item batch, so the drain sees a remainder
    private const int StopTimeoutMs = 10_000;

    public enum Kind { Spsc, Mpsc, PacketSpsc, PacketMpsc }

    [Theory]
    [InlineData(Kind.Spsc), InlineData(Kind.Mpsc), InlineData(Kind.PacketSpsc), InlineData(Kind.PacketMpsc)]
    public void Stop_PrevRingFull_EndsAndDeliversEachItemOnce(Kind kind)
    {
        var prev     = Create(kind, slots: 8);
        var fallback = Create(kind);
        Link(prev, fallback);
        prev.Probe.Gate.Reset();
        fallback.Probe.Gate.Reset();
        prev.Start();
        fallback.Start();
        for (int i = 0; i < Backlog; i++) prev.Send(i);

        StopHeldBacklog(fallback).Should().BeLessThan(StopTimeoutMs / 2, "a full Prev must not send items back into the ring being drained");
        prev.Probe.Gate.Set();
        prev.Stop(StopTimeoutMs);

        prev.Probe.Written.Concat(fallback.Probe.Written).Order().Should().Equal(Enumerable.Range(0, Backlog));
        prev.Dispose();
        fallback.Dispose();
    }

    [Theory]
    [InlineData(Kind.Spsc), InlineData(Kind.Mpsc), InlineData(Kind.PacketSpsc), InlineData(Kind.PacketMpsc)]
    public void Stop_PrevRunningWithRoom_DrainsBacklogToPrev(Kind kind)
    {
        var prev     = Create(kind);
        var fallback = Create(kind);
        Link(prev, fallback);
        fallback.Probe.Gate.Reset();
        prev.Start();
        fallback.Start();
        for (int i = 0; i < Backlog; i++) fallback.Send(i);

        StopHeldBacklog(fallback);
        prev.Stop(StopTimeoutMs);

        prev.Probe.Written.Should().NotBeEmpty("the backlog beyond the held batch drains to Prev");
        fallback.Probe.Written.Concat(prev.Probe.Written).Should().Equal(Enumerable.Range(0, Backlog));
        prev.Dispose();
        fallback.Dispose();
    }

    [Theory]
    [InlineData(Kind.Spsc), InlineData(Kind.Mpsc), InlineData(Kind.PacketSpsc), InlineData(Kind.PacketMpsc)]
    public void Stop_PrevIsFork_DeliversEachItemOncePerBranch(Kind kind)
    {
        var primary  = Create(kind);
        var fallback = Create(kind);
        var fork     = Fork(primary, fallback);
        fallback.Probe.Gate.Reset();
        primary.Start();
        fallback.Start();
        for (int i = 0; i < Backlog; i++) fork(i);

        StopHeldBacklog(fallback).Should().BeLessThan(StopTimeoutMs / 2, "a fork must not propagate drained items back into the ring being drained");
        primary.Stop(StopTimeoutMs);

        fallback.Probe.Written.Order().Should().Equal(Enumerable.Range(0, Backlog));
        primary.Probe.Written.Order().Should().Equal(Enumerable.Range(0, Backlog));
        primary.Dispose();
        fallback.Dispose();
    }

    [Theory]
    [InlineData(Kind.Spsc), InlineData(Kind.Mpsc), InlineData(Kind.PacketSpsc), InlineData(Kind.PacketMpsc)]
    public void Stop_PrevAlreadyStopped_KeepsBacklogInOwnBackend(Kind kind)
    {
        var prev     = Create(kind);
        var fallback = Create(kind);
        Link(prev, fallback);
        fallback.Probe.Gate.Reset();
        prev.Start();
        fallback.Start();
        for (int i = 0; i < Backlog; i++) fallback.Send(i);
        prev.Stop(StopTimeoutMs);

        StopHeldBacklog(fallback);

        fallback.Probe.Written.Should().Equal(Enumerable.Range(0, Backlog), "no consumer reads a stopped Prev's ring");
        prev.Dispose();
        fallback.Dispose();
    }

    [Theory]
    [InlineData(Kind.Spsc), InlineData(Kind.Mpsc), InlineData(Kind.PacketSpsc), InlineData(Kind.PacketMpsc)]
    public void Stop_BackendCloseThrows_KeepsFirstExceptionAndClosesBackend(Kind kind)
    {
        var sink = Create(kind, flushIntervalMs: 60_000);
        sink.Probe.FlushError   = new InvalidOperationException("flush");
        sink.Probe.DisposeError = new InvalidOperationException("dispose");
        sink.Start();
        sink.Send(1);

        sink.Stop(StopTimeoutMs);

        sink.ConsumerException.Should().BeSameAs(sink.Probe.FlushError);
        sink.Probe.BackendDisposed.Should().BeTrue();
        sink.Dispose();
    }

    [Theory]
    [InlineData(Kind.Spsc), InlineData(Kind.Mpsc)]
    public void Dispose_ConsumerStillRunning_KeepsRingUntilThreadEnds(Kind kind)
    {
        var sink = Create(kind);
        sink.Probe.Gate.Reset();
        sink.Start();
        sink.Send(1);
        sink.Probe.Entered.Wait(StopTimeoutMs).Should().BeTrue();
        sink.Stop(drainTimeoutMs: 20);

        sink.Dispose();
        RingFreed(sink).Should().BeFalse("the consumer thread still reads the ring");

        sink.Probe.Gate.Set();
        SpinWait.SpinUntil(() => sink.Probe.BackendDisposed, StopTimeoutMs).Should().BeTrue();
        SpinWait.SpinUntil(() => { sink.Dispose(); return RingFreed(sink); }, StopTimeoutMs).Should().BeTrue("a later Dispose frees the ring");
    }

    [Fact]
    public void Stop_PrevSendsItemsBack_EndsAtDrainDeadline()
    {
        var fallback = new SpscSink(slots: 2_048, flushIntervalMs: 0);
        fallback.Prev = new LoopbackSink(fallback);
        fallback.Probe.Gate.Reset();
        fallback.Start();
        for (int i = 0; i < Backlog; i++) fallback.Send(i);

        StopHeldBacklog(fallback, timeoutMs: 200);

        SpinWait.SpinUntil(() => fallback.Probe.BackendDisposed, StopTimeoutMs).Should().BeTrue("the drain loop checks the Stop deadline");
        fallback.Dispose();
    }

    [Theory]
    [InlineData("memory"), InlineData("multi"), InlineData("multi2"), InlineData("filter"), InlineData("serialize")]
    public void Stop_TypedPrevCannotConfirmDelivery_KeepsBacklogInOwnBackend(string prevKind)
    {
        var stopped       = new SpscSink(slots: 2_048, flushIntervalMs: 0);
        var stoppedPacket = new PacketSpscSink(slots: 2_048, flushIntervalMs: 0);
        DispatchSink<Entry64> prev = prevKind switch
        {
            "memory" => new MemorySink<Entry64>(2_048),
            "multi"  => new MultiSink<Entry64>(stopped),
            "multi2" => new Multi2Sink<Entry64, SpscSink, SpscSink>(stopped, stopped),
            "filter" => new FilterSink<Entry64>(static _ => true, stopped),
            _        => new SerializeSink<Entry64>(stoppedPacket),
        };
        var fallback = new SpscSink(slots: 2_048, flushIntervalMs: 0) { Prev = prev };
        AssertKeepsBacklog(fallback);
        prev.Dispose();
    }

    [Theory]
    [InlineData("memory"), InlineData("multi"), InlineData("multi2"), InlineData("filter")]
    public void Stop_PacketPrevCannotConfirmDelivery_KeepsBacklogInOwnBackend(string prevKind)
    {
        var stopped = new PacketSpscSink(slots: 2_048, flushIntervalMs: 0);
        PacketSink prev = prevKind switch
        {
            "memory" => new MemorySink(1 << 16),
            "multi"  => new MultiSink(stopped),
            "multi2" => new Multi2PacketSink<PacketSpscSink, PacketSpscSink>(stopped, stopped),
            _        => new FilterSink(static _ => true, stopped),
        };
        var fallback = new PacketSpscSink(slots: 2_048, flushIntervalMs: 0) { Prev = prev };
        AssertKeepsBacklog(fallback);
        prev.Dispose();
    }

    [Fact]
    public void Stop_FilterPrevWithRunningDownstream_DropsFilteredAndDrainsTheRest()
    {
        var downstream = new SpscSink(slots: 2_048, flushIntervalMs: 0);
        var seen       = new ConcurrentQueue<int>();
        var filter     = new FilterSink<Entry64>(e => { seen.Enqueue((int)e.Value); return e.Value % 2 == 0; }, downstream);
        var fallback   = new SpscSink(slots: 2_048, flushIntervalMs: 0) { Prev = filter };
        fallback.Probe.Gate.Reset();
        downstream.Start();
        fallback.Start();
        for (int i = 0; i < Backlog; i++) fallback.Send(i);

        StopHeldBacklog(fallback);
        downstream.Stop(StopTimeoutMs);

        seen.Should().NotBeEmpty();
        downstream.Probe.Written.Should().Equal(seen.Where(static v => v % 2 == 0));
        fallback.Probe.Written.Concat(seen).Order().Should().Equal(Enumerable.Range(0, Backlog));
        filter.Dispose();
        fallback.Dispose();
    }

    // ── helpers ───────────────────────────────────────────────────────────────

    private static void AssertKeepsBacklog(ITestSink fallback)
    {
        fallback.Probe.Gate.Reset();
        fallback.Start();
        for (int i = 0; i < Backlog; i++) fallback.Send(i);

        StopHeldBacklog(fallback);

        fallback.Probe.Written.Should().Equal(Enumerable.Range(0, Backlog));
        fallback.Dispose();
    }

    // Opens the backend gate only after Stop() flipped _running, so the backlog is always drained in the shutdown phase.
    private static long StopHeldBacklog(ITestSink sink, int timeoutMs = StopTimeoutMs)
    {
        sink.Probe.Entered.Wait(StopTimeoutMs).Should().BeTrue("the consumer holds its first batch");
        var watch = Stopwatch.StartNew();
        var stop  = Task.Factory.StartNew(() => sink.Stop(timeoutMs), TaskCreationOptions.LongRunning);
        SpinWait.SpinUntil(() => !sink.IsConsuming, StopTimeoutMs).Should().BeTrue();
        sink.Probe.Gate.Set();
        stop.Wait();
        return watch.ElapsedMilliseconds;
    }

    private static bool RingFreed(ITestSink sink)
    {
        var ring = sink.GetType().BaseType!.GetField("_ring", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(sink)!;
        return (bool)ring.GetType().GetField("_disposed", BindingFlags.NonPublic | BindingFlags.Instance)!.GetValue(ring)!;
    }

    private static ITestSink Create(Kind kind, int slots = 2_048, int flushIntervalMs = 0) => kind switch
    {
        Kind.Spsc       => new SpscSink(slots, flushIntervalMs),
        Kind.Mpsc       => new MpscSink(slots, flushIntervalMs),
        Kind.PacketSpsc => new PacketSpscSink(slots, flushIntervalMs),
        _               => new PacketMpscSink(slots, flushIntervalMs),
    };

    private static void Link(object prev, object fallback)
    {
        if (prev is DispatchSink<Entry64> typed) typed.Next = (DispatchSink<Entry64>)fallback;
        else ((PacketSink)prev).Next = (PacketSink)fallback;
        switch (fallback)
        {
            case SpscSink s:       s.Prev = (DispatchSink<Entry64>)prev; break;
            case MpscSink m:       m.Prev = (DispatchSink<Entry64>)prev; break;
            case PacketSpscSink s: s.Prev = (PacketSink)prev;            break;
            case PacketMpscSink m: m.Prev = (PacketSink)prev;            break;
        }
    }

    private static Action<int> Fork(ITestSink primary, ITestSink fallback)
    {
        if (primary is DispatchSink<Entry64> typed)
        {
            var fork = new ForkSink<Entry64>(typed);
            Link(fork, fallback);
            return v => fork.Enqueue(new Entry64 { Value = v });
        }
        var packetFork = new ForkSink((PacketSink)primary);
        Link(packetFork, fallback);
        return v => SendPacket(packetFork, v);
    }

    private static void SendPacket(PacketSink sink, int value)
    {
        Span<byte> payload = stackalloc byte[sizeof(int)];
        BinaryPrimitives.WriteInt32LittleEndian(payload, value);
        sink.Enqueue(payload);
    }

    [StructLayout(LayoutKind.Sequential, Size = 64)]
    private struct Entry64 { public long Value; }

    /// <summary>Backend double shared by the four sinks: records writes, can block them, can throw on close.</summary>
    private sealed class BackendProbe
    {
        public readonly ManualResetEventSlim Gate    = new(initialState: true);
        public readonly ManualResetEventSlim Entered = new();
        public readonly ConcurrentQueue<int> Written = new();
        public Exception?    FlushError;
        public Exception?    DisposeError;
        public volatile bool BackendDisposed;

        public void Write(int value) { Entered.Set(); Gate.Wait(); Written.Enqueue(value); }
        public void Flush()          { if (FlushError is not null) throw FlushError; }
        public void Close()          { BackendDisposed = true; if (DisposeError is not null) throw DisposeError; }
    }

    private interface ITestSink : IDisposable
    {
        BackendProbe Probe { get; }
        bool         IsConsuming { get; }
        Exception?   ConsumerException { get; }
        void Send(int value);
        void Start();
        void Stop(int drainTimeoutMs);
    }

    private sealed class SpscSink(int slots, int flushIntervalMs) : SpscQueueSink<Entry64>(slots, flushIntervalMs, "shutdown"), ITestSink
    {
        public BackendProbe Probe { get; } = new();
        public void Send(int value) => Enqueue(new Entry64 { Value = value });
        protected override void WriteToBackend(in Entry64 item) => Probe.Write((int)item.Value);
        protected override void FlushBackend()      => Probe.Flush();
        protected override void TryRecoverBackend() { }
        protected override void DisposeBackend()    => Probe.Close();
    }

    private sealed class MpscSink(int slots, int flushIntervalMs) : MpscQueueSink<Entry64>(slots, flushIntervalMs, "shutdown"), ITestSink
    {
        public BackendProbe Probe { get; } = new();
        public void Send(int value) => Enqueue(new Entry64 { Value = value });
        protected override void WriteToBackend(in Entry64 item) => Probe.Write((int)item.Value);
        protected override void FlushBackend()      => Probe.Flush();
        protected override void TryRecoverBackend() { }
        protected override void DisposeBackend()    => Probe.Close();
    }

    // Packet rings are sized in bytes: a 4-byte payload takes an 8-byte record.
    private sealed class PacketSpscSink(int slots, int flushIntervalMs) : SpscQueueSink(slots * 8, flushIntervalMs, "shutdown"), ITestSink
    {
        public BackendProbe Probe { get; } = new();
        public void Send(int value) => SendPacket(this, value);
        protected override void WriteToBackend(ReadOnlySpan<byte> payload) => Probe.Write(BinaryPrimitives.ReadInt32LittleEndian(payload));
        protected override void FlushBackend()      => Probe.Flush();
        protected override void TryRecoverBackend() { }
        protected override void DisposeBackend()    => Probe.Close();
    }

    private sealed class PacketMpscSink(int slots, int flushIntervalMs) : MpscQueueSink(slots * 8, flushIntervalMs, "shutdown"), ITestSink
    {
        public BackendProbe Probe { get; } = new();
        public void Send(int value) => SendPacket(this, value);
        protected override void WriteToBackend(ReadOnlySpan<byte> payload) => Probe.Write(BinaryPrimitives.ReadInt32LittleEndian(payload));
        protected override void FlushBackend()      => Probe.Flush();
        protected override void TryRecoverBackend() { }
        protected override void DisposeBackend()    => Probe.Close();
    }

    /// <summary>User-written composite the library cannot recognise: it routes every item back to the drained sink.</summary>
    private sealed class LoopbackSink(SpscSink target) : DispatchSink<Entry64>
    {
        public override bool IsHealthy => true;
        protected override bool Accept(in Entry64 item) { target.Enqueue(in item); return true; }
        public override void Flush()   { }
        public override void Dispose() { }
    }
}
