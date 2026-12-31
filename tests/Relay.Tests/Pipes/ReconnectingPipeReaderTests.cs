using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Prim.Time;
using Relay.Pipes;
using Xunit;
using static Relay.Tests.Pipes.PipeTestSupport;

namespace Relay.Tests.Pipes;

/// <summary>Records, handshake and reconnects of <see cref="ReconnectingPipeReader{T}"/> over real pipes.</summary>
[Trait("Category", "Integration")]
public sealed class ReconnectingPipeReaderTests
{
    [Fact]
    public void TryRead_AfterHandshake_ReturnsItemsInOrder()
    {
        string name = NewPipeName();
        using var reader = Started(name);
        using var server = RawPipeServer.Serving(name);

        server.Write(Records(0, 1_000));

        ReadNumbers(reader, 1_000).Should().Equal(Numbers(0, 1_000));
        reader.State.Should().Be(PipeReaderState.Connected);
        reader.ConsecutiveFailures.Should().Be(0);
    }

    [Fact]
    public void TryRead_40BytePayload_RoundTrips()
    {
        string name = NewPipeName();
        using var reader = new ReconnectingPipeReader<Entry40>(name, 16);
        using var server = new RawPipeServer(name);
        reader.Start();
        server.Accept();
        server.Write(Handshake(40));

        server.Write([7, .. new byte[39], 8, .. new byte[39]]);

        Entry40 first = default, second = default;
        WaitUntil(() => reader.TryRead(out first));
        WaitUntil(() => reader.TryRead(out second));
        first.Value.Should().Be(7);
        second.Value.Should().Be(8);
    }

    [Fact]
    public void Start_BeforeServer_ConnectsLater()
    {
        string name = NewPipeName();
        using var reader = Started(name);
        WaitUntil(() => reader.ConsecutiveFailures >= 1);
        reader.LastError.Should().BeOfType<TimeoutException>();

        using var server = RawPipeServer.Serving(name);
        server.Write(Records(5, 1));

        ReadNumbers(reader, 1).Should().Equal(5);
        reader.ConsecutiveFailures.Should().Be(0);
    }

    [Fact]
    public void ServerRestart_ReconnectsAndContinues()
    {
        string name = NewPipeName();
        using var reader = Started(name);
        using (var first = RawPipeServer.Serving(name))
        {
            first.Write(Records(0, 10));
            ReadNumbers(reader, 10).Should().Equal(Numbers(0, 10));
        }
        WaitUntil(() => reader.State == PipeReaderState.Connecting);

        using var second = RawPipeServer.Serving(name);
        second.Write(Records(10, 10));

        ReadNumbers(reader, 10).Should().Equal(Numbers(10, 10));
        reader.State.Should().Be(PipeReaderState.Connected);
    }

    [Fact]
    public void PartialRecord_AtDisconnect_IsDiscarded()
    {
        string name = NewPipeName();
        using var reader = Started(name);
        using (var first = RawPipeServer.Serving(name)) first.Write(Records(1, 2).AsSpan(0, 96));
        WaitUntil(() => reader.State == PipeReaderState.Connecting);

        using var second = RawPipeServer.Serving(name);
        second.Write(Records(3, 1));

        ReadNumbers(reader, 2).Should().Equal(1, 3);
        reader.TryRead(out _).Should().BeFalse();
    }

    [Fact]
    public void RecordSplitAcrossWrites_IsReassembled()
    {
        string name = NewPipeName();
        using var reader = Started(name);
        using var server = RawPipeServer.Serving(name);
        byte[] records = Records(1, 2);

        // The first record can be read only once the first half of the second one is staged.
        server.Write(records.AsSpan(0, 96));
        ReadNumbers(reader, 1).Should().Equal(1);
        reader.TryRead(out _).Should().BeFalse();
        server.Write(records.AsSpan(96));

        ReadNumbers(reader, 1).Should().Equal(2);
        reader.TryRead(out _).Should().BeFalse();
    }

    [Fact]
    public void BadHandshake_IsRejectedCountedAndRetried()
    {
        string name = NewPipeName();
        using var reader = Started(name);
        (int Index, byte Value)[] faults = [(0, 0xFF), (3, 2), (4, 40)];
        for (int i = 0; i < faults.Length; i++)
        {
            byte[] bad = Handshake(64);
            bad[faults[i].Index] = faults[i].Value;
            using var server = new RawPipeServer(name);
            server.Accept();
            server.Write(bad);
            WaitUntil(() => reader.HandshakeRejects == i + 1);
        }
        reader.LastError.Should().BeOfType<InvalidDataException>();

        using var good = RawPipeServer.Serving(name);
        good.Write(Records(1, 1));

        ReadNumbers(reader, 1).Should().Equal(1);
        reader.HandshakeRejects.Should().Be(3);
    }

    [Fact]
    public void RawStructServer_WithoutHandshake_DeliversNothing()
    {
        string name = NewPipeName();
        using var reader = Started(name);
        using var server = new RawPipeServer(name);
        server.Accept();

        try { server.Write(Records(1, 10)); }
        catch (IOException) { } // on Windows the write ends with an error when the reader leaves after 8 bytes

        WaitUntil(() => reader.HandshakeRejects >= 1);
        reader.TryRead(out _).Should().BeFalse();
    }

    [Fact]
    public void SilentServer_HandshakeTimesOut()
    {
        string name = NewPipeName();
        using var server = new RawPipeServer(name);
        using var reader = StartedWith(SystemClock.Instance, name);
        server.Accept();

        WaitUntil(() => reader.ConsecutiveFailures >= 1);

        reader.LastError.Should().BeOfType<TimeoutException>();
        reader.HandshakeRejects.Should().Be(0);
    }

    [Fact]
    public async Task Backoff_WaitsForClock()
    {
        string name = NewPipeName();
        var clock = new ManualClock();
        using var reader = StartedWith(clock, name);
        WaitUntil(() => reader.ConsecutiveFailures == 1);
        using var server = new RawPipeServer(name);

        var accepted = AcceptAsync(server);
        (await Task.WhenAny(accepted, Task.Delay(300))).Should().NotBeSameAs(accepted, "the clock did not move");
        Advance(clock, ms: 500);

        await accepted;
    }

    [Fact]
    public async Task Backoff_ResetByHandshake()
    {
        string name = NewPipeName();
        var clock = new ManualClock();
        using var reader = StartedWith(clock, name);
        WaitUntil(() => reader.ConsecutiveFailures == 1);
        Advance(clock, ms: 500);
        WaitUntil(() => reader.ConsecutiveFailures == 2);
        using (var first = new RawPipeServer(name)) // before the clock moves: the next attempt lasts only 200 ms
        {
            Advance(clock, ms: 1_000);
            first.Accept();
            first.Write(Handshake(64));
            WaitUntil(() => reader.State == PipeReaderState.Connected);
        }
        reader.ConsecutiveFailures.Should().Be(0);
        WaitUntil(() => reader.State == PipeReaderState.Connecting);

        using var server = new RawPipeServer(name);
        var accepted = AcceptAsync(server);
        (await Task.WhenAny(accepted, Task.Delay(300))).Should().NotBeSameAs(accepted, "a disconnect also backs off");
        Advance(clock, ms: 500);

        await accepted;
    }

    [Fact]
    public async Task RingFull_AppliesBackPressure_NoLoss()
    {
        string name = NewPipeName();
        using var reader = Started(name, ringCapacity: 256);
        using var server = RawPipeServer.Serving(name);

        var writer = Task.Factory.StartNew(
            () => server.Write(Records(0, 10_000)), CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
        (await Task.WhenAny(writer, Task.Delay(200))).Should().NotBeSameAs(writer, "nobody reads the full ring");
        for (int i = 0; i < 10_000; i += 1_000)
        {
            ReadNumbers(reader, 1_000).Should().Equal(Numbers(i, 1_000));
            Thread.Sleep(5);
        }

        await writer;
        reader.TryRead(out _).Should().BeFalse();
    }

    private static ReconnectingPipeReader<Entry64> Started(string name, int ringCapacity = 1_024)
    {
        var reader = new ReconnectingPipeReader<Entry64>(
            name, ringCapacity, initialBackoffMs: 10, maxBackoffMs: 50, connectTimeoutMs: 500);
        reader.Start();
        return reader;
    }

    // Default backoff: 500 ms, doubled up to 5 s.
    private static ReconnectingPipeReader<Entry64> StartedWith(IClock clock, string name)
    {
        var reader = new ReconnectingPipeReader<Entry64>(name, 16, clock, connectTimeoutMs: 200);
        reader.Start();
        return reader;
    }

    private static void Advance(ManualClock clock, long ms) => clock.Advance(ms * HfClock.Frequency / 1_000);

    // Own thread: pipe completions need the pool that a blocked test task would hold.
    private static Task AcceptAsync(RawPipeServer server) =>
        Task.Factory.StartNew(server.Accept, CancellationToken.None, TaskCreationOptions.LongRunning, TaskScheduler.Default);
}
