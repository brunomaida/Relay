using System;
using System.Diagnostics;
using System.Threading;
using FluentAssertions;
using Prim.Time;
using Relay.Pipes;
using Xunit;
using static Relay.Tests.Pipes.PipeTestSupport;

namespace Relay.Tests.Pipes;

/// <summary>Start, stop, dispose and failures of <see cref="ReconnectingPipeReader{T}"/>.</summary>
[Trait("Category", "Integration")]
public sealed class ReconnectingPipeReaderLifecycleTests
{
    [Fact]
    public void State_BeforeStart_IsIdle()
    {
        using var reader = new ReconnectingPipeReader<Entry64>(NewPipeName(), 16);

        reader.State.Should().Be(PipeReaderState.Idle);
        reader.TryRead(out _).Should().BeFalse();
    }

    [Fact]
    public void Start_AfterStop_Throws()
    {
        using var reader = new ReconnectingPipeReader<Entry64>(NewPipeName(), 16);
        reader.Start();
        reader.Start(); // second call: no-op
        reader.State.Should().Be(PipeReaderState.Connecting);
        reader.Stop();

        reader.Invoking(r => r.Start()).Should().Throw<InvalidOperationException>();
        reader.State.Should().Be(PipeReaderState.Stopped);
    }

    [Fact]
    public void Stop_DuringBackoffWithFrozenClock_Returns()
    {
        using var reader = new ReconnectingPipeReader<Entry64>(NewPipeName(), 16, new ManualClock(), connectTimeoutMs: 200);
        reader.Start();
        WaitUntil(() => reader.ConsecutiveFailures == 1);

        TimeMs(reader.Stop).Should().BeLessThan(2_000);

        reader.State.Should().Be(PipeReaderState.Stopped);
    }

    [Fact]
    public void Stop_WhileConnecting_LeavesNoError()
    {
        for (int i = 0; i < 50; i++) // the stop meets the thread at a different point each time
        {
            using var reader = new ReconnectingPipeReader<Entry64>(NewPipeName(), 16);
            reader.Start();

            TimeMs(reader.Stop).Should().BeLessThan(2_000);

            reader.LastError.Should().BeNull();
        }
    }

    [Fact]
    public void Stop_DuringLastConnectSlice_LeavesNoError()
    {
        for (int i = 0; i < 10; i++)
        {
            // 50 ms is a single slice, so every stop meets the last one. The frozen clock allows one attempt only.
            using var reader = new ReconnectingPipeReader<Entry64>(NewPipeName(), 16, new ManualClock(), connectTimeoutMs: 50);
            reader.Start();
            Thread.Sleep(10);

            TimeMs(reader.Stop).Should().BeLessThan(2_000);

            if (reader.ConsecutiveFailures > 0) continue; // the attempt timed out before the stop: a real failure
            reader.LastError.Should().BeNull();
        }
    }

    [Fact]
    public void Stop_DuringHandshake_LeavesNoError()
    {
        string name = NewPipeName();
        using var server = new RawPipeServer(name);
        using var reader = new ReconnectingPipeReader<Entry64>(name, 16, connectTimeoutMs: 5_000);
        reader.Start();
        server.Accept();

        TimeMs(reader.Stop).Should().BeLessThan(2_000);

        reader.LastError.Should().BeNull();
    }

    [Fact]
    public void Stop_WhileConnected_LeavesNoError()
    {
        string name = NewPipeName();
        using var reader = new ReconnectingPipeReader<Entry64>(name, 16);
        reader.Start();
        using var server = RawPipeServer.Serving(name);
        WaitUntil(() => reader.State == PipeReaderState.Connected);

        TimeMs(reader.Stop).Should().BeLessThan(2_000);

        reader.LastError.Should().BeNull();
        reader.State.Should().Be(PipeReaderState.Stopped);
    }

    [Fact]
    public void StopAndDispose_WithFullRing_DoNotThrow()
    {
        string name = NewPipeName();
        var reader = new ReconnectingPipeReader<Entry64>(name, 16);
        reader.Start();
        using var server = RawPipeServer.Serving(name);
        server.Write(Records(0, 64));
        ReadNumbers(reader, 1).Should().Equal(0); // the ring was filled in the same publish

        TimeMs(reader.Stop).Should().BeLessThan(2_000);

        int count = 1;
        while (reader.TryRead(out var item)) item.A.Should().Be(count++);
        count.Should().BeInRange(16, 17, "the thread may refill the slot that was read");
        reader.LastError.Should().BeNull();
        reader.Dispose();
        reader.Dispose();
        reader.Stop();
    }

    [Fact]
    public void Dispose_WithoutStart_DoesNotThrow()
    {
        var reader = new ReconnectingPipeReader<Entry64>(NewPipeName(), 16);

        reader.Dispose();

        reader.State.Should().Be(PipeReaderState.Stopped);
    }

    [LinuxFact]
    public void UnusablePath_ProcessSurvives()
    {
        using var reader = new ReconnectingPipeReader<Entry64>("/nonexistent-relay/p", 16, connectTimeoutMs: 200);
        reader.Start();

        WaitUntil(() => reader.LastError is not null);

        TimeMs(reader.Stop).Should().BeLessThan(2_000);
    }

    [LinuxFact]
    public void UnsupportedName_ProcessSurvives()
    {
        using var reader = new ReconnectingPipeReader<Entry64>("a/b", 16);
        reader.Start();

        WaitUntil(() => reader.LastError is not null);

        reader.LastError.Should().BeOfType<PlatformNotSupportedException>("it is neither an I/O error nor a timeout");
        TimeMs(reader.Stop).Should().BeLessThan(2_000);
    }

    [Fact]
    public void ThrowingClock_ReaderStillReconnects()
    {
        string name = NewPipeName();
        using var reader = new ReconnectingPipeReader<Entry64>(
            name, 16, new ThrowingClock(), initialBackoffMs: 10, maxBackoffMs: 10, connectTimeoutMs: 200);
        reader.Start();
        WaitUntil(() => reader.LastError is NotSupportedException && reader.ConsecutiveFailures >= 1);

        using var server = RawPipeServer.Serving(name);
        server.Write(Records(1, 1));

        ReadNumbers(reader, 1).Should().Equal(1);
    }

    [Theory]
    [InlineData("", 16, 500, 5_000, 2_000)]
    [InlineData("rp-x", 3, 500, 5_000, 2_000)]
    [InlineData("rp-x", 16, 0, 5_000, 2_000)]
    [InlineData("rp-x", 16, 501, 500, 2_000)]
    [InlineData("rp-x", 16, 500, 5_000, 0)]
    public void Ctor_InvalidArguments_Throw(string name, int ringCapacity, int initialBackoffMs, int maxBackoffMs, int connectTimeoutMs)
    {
        Action create = () => _ = new ReconnectingPipeReader<Entry64>(
            name, ringCapacity, null, initialBackoffMs, maxBackoffMs, connectTimeoutMs);

        create.Should().Throw<ArgumentException>();
    }

    private static long TimeMs(Action action)
    {
        var watch = Stopwatch.StartNew();
        action();
        return watch.ElapsedMilliseconds;
    }

    private sealed class ThrowingClock : IClock
    {
        public long NowTicks => throw new NotSupportedException();
        public long UtcNanos => throw new NotSupportedException();
    }
}

/// <summary>A <see cref="FactAttribute"/> skipped off Linux: it relies on the paths of Unix sockets.</summary>
file sealed class LinuxFactAttribute : FactAttribute
{
    public LinuxFactAttribute()
    {
        if (!OperatingSystem.IsLinux()) Skip = "Linux only: named pipes over Unix sockets.";
    }
}
