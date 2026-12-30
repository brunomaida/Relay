using System;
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
}
