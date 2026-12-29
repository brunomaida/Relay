using System;
using System.Threading;
using FluentAssertions;
using Relay;
using Xunit;

namespace Relay.Tests;

/// <summary>A queue sink used after Dispose faults with NullReferenceException instead of touching freed memory.</summary>
public sealed class QueueSinkAfterDisposeTests
{
    [Fact]
    public void Spsc_EnqueueAfterDispose_Throws()
    {
        var sink = new IdleSpscSink();
        sink.Dispose();

        Action act = () => sink.Enqueue(new Entry64 { A = 1 });

        act.Should().Throw<NullReferenceException>();
    }

    [Fact]
    public void Mpsc_EnqueueAfterDispose_Throws()
    {
        var sink = new IdleMpscSink();
        sink.Dispose();

        Action act = () => sink.Enqueue(new Entry64 { A = 1 });

        act.Should().Throw<NullReferenceException>();
    }

    [Fact]
    public void Spsc_ConsumerOutlivesStop_RecordsExceptionAndDeliversNothingToPrev()
    {
        var prev = new CountingSink();
        var sink = new GatedSpscSink { Prev = prev };
        sink.Start();
        sink.Enqueue(new Entry64 { A = 1 });
        sink.Entered.Wait(TimeSpan.FromSeconds(5)).Should().BeTrue();
        sink.Enqueue(new Entry64 { A = 2 });

        sink.Stop(drainTimeoutMs: 50);
        sink.Dispose();
        sink.Gate.Set();

        sink.Closed.Wait(TimeSpan.FromSeconds(5)).Should().BeTrue();
        sink.ConsumerException.Should().BeOfType<NullReferenceException>();
        prev.Accepted.Should().Be(0);
    }

    [Fact]
    public void Mpsc_ConsumerOutlivesStop_RecordsException()
    {
        var sink = new GatedMpscSink();
        sink.Start();
        sink.Enqueue(new Entry64 { A = 1 });
        sink.Entered.Wait(TimeSpan.FromSeconds(5)).Should().BeTrue();

        sink.Stop(drainTimeoutMs: 50);
        sink.Dispose();
        sink.Gate.Set();

        sink.Closed.Wait(TimeSpan.FromSeconds(5)).Should().BeTrue();
        sink.ConsumerException.Should().BeOfType<NullReferenceException>();
    }

    // Pins why fallbacks are disposed before the head: a disposed predecessor still reports healthy.
    [Fact]
    public void Spsc_PrevDisposedFirst_ShutdownDrainRecordsException()
    {
        var head = new IdleSpscSink();
        using var fallback = new GatedSpscSink { Prev = head };
        fallback.Start();
        fallback.Enqueue(new Entry64 { A = 1 });
        fallback.Entered.Wait(TimeSpan.FromSeconds(5)).Should().BeTrue();
        fallback.Enqueue(new Entry64 { A = 2 });

        head.Dispose();
        fallback.Stop(drainTimeoutMs: 50);
        fallback.Gate.Set();

        fallback.Closed.Wait(TimeSpan.FromSeconds(5)).Should().BeTrue();
        fallback.ConsumerException.Should().BeOfType<NullReferenceException>();
    }

    private sealed class IdleSpscSink() : SpscQueueSink<Entry64>(16, 50, "idle")
    {
        protected override void WriteToBackend(in Entry64 item) { }
        protected override void FlushBackend()      { }
        protected override void TryRecoverBackend() { }
        protected override void DisposeBackend()    { }
    }

    private sealed class IdleMpscSink() : MpscQueueSink<Entry64>(16, 50, "idle")
    {
        protected override void WriteToBackend(in Entry64 item) { }
        protected override void FlushBackend()      { }
        protected override void TryRecoverBackend() { }
        protected override void DisposeBackend()    { }
    }

    // Holds the consumer inside the backend so that Stop times out and Dispose frees the ring under it.
    private sealed class GatedSpscSink() : SpscQueueSink<Entry64>(16, flushIntervalMs: 1, "gated")
    {
        public readonly ManualResetEventSlim Entered = new();
        public readonly ManualResetEventSlim Gate    = new();
        public readonly ManualResetEventSlim Closed  = new();

        protected override void WriteToBackend(in Entry64 item) { Entered.Set(); Gate.Wait(); }
        protected override void FlushBackend()      { }
        protected override void TryRecoverBackend() { }
        protected override void DisposeBackend()    => Closed.Set();
    }

    private sealed class GatedMpscSink() : MpscQueueSink<Entry64>(16, flushIntervalMs: 1, "gated")
    {
        public readonly ManualResetEventSlim Entered = new();
        public readonly ManualResetEventSlim Gate    = new();
        public readonly ManualResetEventSlim Closed  = new();

        protected override void WriteToBackend(in Entry64 item) { Entered.Set(); Gate.Wait(); }
        protected override void FlushBackend()      { }
        protected override void TryRecoverBackend() { }
        protected override void DisposeBackend()    => Closed.Set();
    }

    private sealed class CountingSink : DispatchSink<Entry64>
    {
        public int Accepted;
        public override bool IsHealthy => true;
        protected override bool Accept(in Entry64 item) { Accepted++; return true; }
        public override void Flush()   { }
        public override void Dispose() { }
    }
}
