using System;
using System.Buffers.Binary;
using System.Collections.Concurrent;
using System.IO;
using System.Net;
using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;
using FluentAssertions;
using Relay.Sinks;
using Xunit;

namespace Relay.Tests.SwanRoutes;

/// <summary>
/// Gates for the shutdown-drain flow tests: a backend holds its consumer on one write, <c>Stop</c> flips <c>_running</c>,
/// then the gate opens. The next flush-deadline hit (<c>flushIntervalMs: 0</c>) is therefore always in the shutdown phase,
/// with the backlog beyond one batch still in the ring.
/// </summary>
internal static class HeldBacklog
{
    internal const int TimeoutMs    = 30_000; // bounds a broken run; no passing run waits for it
    internal const int NoDeadlineMs = 60_000; // no deadline flush runs within a test
    internal const int Frames       = 1_000;  // 4 B each; more than one 256-record batch, so a remainder drains to Prev
    internal const int FrameBytes   = sizeof(int);

    /// <summary>Frames 0..<see cref="Frames"/>-1, little-endian, back to back.</summary>
    internal static byte[] Backlog()
    {
        var bytes = new byte[Frames * FrameBytes];
        for (int i = 0; i < Frames; i++) BinaryPrimitives.WriteInt32LittleEndian(bytes.AsSpan(i * FrameBytes), i);
        return bytes;
    }

    /// <summary>The wire form of the framed sinks: a 4 B big-endian length before each frame.</summary>
    internal static byte[] Framed(ReadOnlySpan<byte> frames)
    {
        var wire = new byte[frames.Length * 2];
        for (int i = 0; i < frames.Length; i += FrameBytes)
        {
            BinaryPrimitives.WriteUInt32BigEndian(wire.AsSpan(i * 2), FrameBytes);
            frames.Slice(i, FrameBytes).CopyTo(wire.AsSpan(i * 2 + FrameBytes));
        }
        return wire;
    }

    /// <summary>Stops a sink whose consumer is held: opens <paramref name="gate"/> only after <c>Stop</c> flipped <c>_running</c>.</summary>
    internal static void StopHeld(Action<int> stop, Func<bool> isConsuming, BackendGate gate)
    {
        gate.WaitEntered();
        var stopping = Task.Factory.StartNew(() => stop(TimeoutMs), TaskCreationOptions.LongRunning);
        SpinWait.SpinUntil(() => !isConsuming(), TimeoutMs).Should().BeTrue("Stop flips _running while the consumer is held");
        gate.Open();
        stopping.Wait(TimeoutMs).Should().BeTrue("the consumer ends once its backlog is gone");
    }

    // A file sink opens its file with FileShare.Read: read it with FileShare.ReadWrite.
    internal static byte[] ReadShared(string path)
    {
        if (!File.Exists(path)) return [];
        using var stream = new FileStream(path, FileMode.Open, FileAccess.Read, FileShare.ReadWrite);
        var bytes = new byte[stream.Length];
        stream.ReadExactly(bytes);
        return bytes;
    }

    /// <summary>Blocks until <paramref name="count"/> bytes arrive; callers run it on <c>Task.Run</c> under a bounded wait.</summary>
    internal static byte[] ReadExactly(Stream stream, int count)
    {
        var bytes = new byte[count];
        stream.ReadExactly(bytes);
        return bytes;
    }
}

/// <summary>Records what a backend wrote and holds its first write until opened.</summary>
internal sealed class BackendGate
{
    private readonly ManualResetEventSlim  _entered = new();
    private readonly ManualResetEventSlim  _open    = new();
    private readonly ConcurrentQueue<byte> _written = new();

    /// <summary>Bytes the gated backend wrote, in order.</summary>
    public byte[] Written => _written.ToArray();

    public void WaitEntered() => _entered.Wait(HeldBacklog.TimeoutMs).Should().BeTrue("the backend holds its first write");

    public void Open() => _open.Set();

    public void Write(ReadOnlySpan<byte> payload)
    {
        _entered.Set();
        _open.Wait();
        foreach (byte b in payload) _written.Enqueue(b);
    }
}

/// <summary>Chain sink, not a helper: src/ has no concrete packet <see cref="MpscQueueSink"/>.</summary>
internal sealed class GatedMpscSink() : MpscQueueSink(ringCapacity: 65_536, flushIntervalMs: 0, "swan-gated-mpsc")
{
    public BackendGate Gate { get; } = new();
    protected override void WriteToBackend(ReadOnlySpan<byte> payload) => Gate.Write(payload);
    protected override void FlushBackend()      { }
    protected override void TryRecoverBackend() { }
    protected override void DisposeBackend()    { }
}

/// <summary>An <see cref="SpscQueueSink"/> whose backend is the gate.</summary>
internal sealed class GatedSpscSink() : SpscQueueSink(ringCapacity: 65_536, flushIntervalMs: 0, "swan-gated-spsc")
{
    public BackendGate Gate { get; } = new();
    protected override void WriteToBackend(ReadOnlySpan<byte> payload) => Gate.Write(payload);
    protected override void FlushBackend()      { }
    protected override void TryRecoverBackend() { }
    protected override void DisposeBackend()    { }
}

/// <summary>A direct <see cref="BatchSink"/>, for the route whose hops hold no <c>HttpBatchSink</c>; its flush is the gate.</summary>
internal sealed class GatedBatchSink() : BatchSink(ringCapacity: 65_536, batchCapacity: 65_536, flushIntervalMs: 0, "swan-gated-batch")
{
    public BackendGate Gate { get; } = new();
    protected override void OnFlush(ReadOnlySpan<byte> batch) => Gate.Write(batch);
}

/// <summary>HTTP endpoint of a <c>SeqSink</c> whose response is the gate; the request runs on the sink's consumer thread.</summary>
internal sealed class GatedHttpHandler : HttpMessageHandler
{
    public BackendGate Gate { get; } = new();

    protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        using var body = new MemoryStream();
        request.Content!.CopyTo(body, context: null, cancellationToken);
        Gate.Write(body.ToArray());
        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK));
    }
}

/// <summary>A <see cref="FactAttribute"/> skipped off Linux and macOS (<see cref="UnixSocketSink"/>).</summary>
internal sealed class UnixFactAttribute : FactAttribute
{
    public UnixFactAttribute()
    {
        if (!OperatingSystem.IsLinux() && !OperatingSystem.IsMacOS()) Skip = "Linux and macOS only: UnixSocketSink.";
    }
}
