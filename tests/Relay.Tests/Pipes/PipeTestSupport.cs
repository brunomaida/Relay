using System;
using System.IO.Pipes;
using System.Runtime.CompilerServices;
using System.Runtime.InteropServices;
using System.Threading;
using Relay.Pipes;

namespace Relay.Tests.Pipes;

/// <summary>A payload that is not a multiple of 64 bytes, the size of Wave's <c>QuoteSnapshot</c>.</summary>
[StructLayout(LayoutKind.Sequential, Size = 40)]
internal struct Entry40 { public long Value; }

/// <summary>Waits and stall helpers shared by the pipe tests. Every wait has a deadline.</summary>
internal static class PipeTestSupport
{
    public const int TimeoutMs = 5_000;

    /// <summary>A short unique name: Unix socket paths are limited to about 100 bytes.</summary>
    public static string NewPipeName() => "rp-" + Guid.NewGuid().ToString("N")[..8];

    /// <summary>Polls <paramref name="condition"/> and fails the test at the deadline.</summary>
    public static void WaitUntil(Func<bool> condition, int timeoutMs = TimeoutMs)
    {
        if (!SpinWait.SpinUntil(condition, timeoutMs))
            throw new TimeoutException($"The condition did not hold within {timeoutMs} ms.");
    }

    /// <summary>
    /// Publishes until the pipe of a client that never reads and the ring of its slot are both full, and stay full.
    /// One burst is not a stall: it only shows that the producer outran the slot thread.
    /// </summary>
    public static void StallClient<T>(PipeBroadcastSink<T> sink) where T : unmanaged
    {
        long deadline = Environment.TickCount64 + TimeoutMs;
        while (Environment.TickCount64 < deadline)
        {
            FillRing(sink, deadline);
            Thread.Sleep(5);
            if (!IsRingFull(sink)) continue;
            Thread.Sleep(100);
            if (IsRingFull(sink)) return;
        }
        throw new TimeoutException($"The client did not stall within {TimeoutMs} ms.");
    }

    /// <summary>True when one more publish adds exactly one drop.</summary>
    public static bool IsRingFull<T>(PipeBroadcastSink<T> sink) where T : unmanaged
    {
        long before = sink.DroppedRingFull;
        sink.Enqueue(default);
        return sink.DroppedRingFull == before + 1;
    }

    /// <summary>Connects a client, takes its handshake off the pipe and waits until its slot accepts items.</summary>
    public static RawPipeClient Connected<T>(string name, PipeBroadcastSink<T> sink, int expectedClients) where T : unmanaged
    {
        var client = new RawPipeClient(name);
        client.Connect();
        client.ReadExactly(PipeHandshake.Size);
        WaitUntil(() => sink.ConnectedClients == expectedClients);
        return client;
    }

    /// <summary>Reads <paramref name="count"/> whole records.</summary>
    public static T[] ReadItems<T>(RawPipeClient client, int count) where T : unmanaged =>
        MemoryMarshal.Cast<byte, T>(client.ReadExactly(count * Unsafe.SizeOf<T>())).ToArray();

    /// <summary>The handshake of a server that sends records of <paramref name="itemSize"/> bytes.</summary>
    public static byte[] Handshake(int itemSize)
    {
        var bytes = new byte[PipeHandshake.Size];
        PipeHandshake.Write(bytes, itemSize);
        return bytes;
    }

    /// <summary>The raw bytes of <paramref name="count"/> records numbered from <paramref name="first"/>.</summary>
    public static byte[] Records(int first, int count)
    {
        var items = new Entry64[count];
        for (int i = 0; i < count; i++) items[i].A = first + i;
        return MemoryMarshal.AsBytes(items.AsSpan()).ToArray();
    }

    /// <summary>Reads the numbers of <paramref name="count"/> records, or throws at the deadline.</summary>
    public static long[] ReadNumbers(ReconnectingPipeReader<Entry64> reader, int count)
    {
        var numbers = new long[count];
        for (int i = 0; i < count; i++)
        {
            Entry64 item = default;
            WaitUntil(() => reader.TryRead(out item));
            numbers[i] = item.A;
        }
        return numbers;
    }

    /// <summary>Numbers from <paramref name="first"/>, as <see cref="Records"/> writes them.</summary>
    public static long[] Numbers(int first, int count)
    {
        var numbers = new long[count];
        for (int i = 0; i < count; i++) numbers[i] = first + i;
        return numbers;
    }

    private static void FillRing<T>(PipeBroadcastSink<T> sink, long deadline) where T : unmanaged
    {
        long before = sink.DroppedRingFull;
        while (sink.DroppedRingFull == before && Environment.TickCount64 < deadline)
            for (int i = 0; i < 16; i++) sink.Enqueue(default);
    }
}

/// <summary>A pipe client without protocol knowledge: it connects and reads raw bytes.</summary>
internal sealed class RawPipeClient : IDisposable
{
    private readonly NamedPipeClientStream _stream;

    public RawPipeClient(string name) =>
        _stream = new NamedPipeClientStream(".", name, PipeDirection.InOut, PipeOptions.Asynchronous);

    public void Connect(int timeoutMs = PipeTestSupport.TimeoutMs) => _stream.Connect(timeoutMs);

    /// <summary>Reads exactly <paramref name="count"/> bytes, or throws at the deadline or at the end of the stream.</summary>
    public byte[] ReadExactly(int count, int timeoutMs = PipeTestSupport.TimeoutMs)
    {
        var buffer = new byte[count];
        using var limit = new CancellationTokenSource(timeoutMs);
        try
        {
            _stream.ReadExactlyAsync(buffer, limit.Token).AsTask().GetAwaiter().GetResult();
        }
        catch (OperationCanceledException)
        {
            throw new TimeoutException($"Fewer than {count} bytes arrived within {timeoutMs} ms.");
        }
        return buffer;
    }

    public void Dispose() => _stream.Dispose();
}

/// <summary>A pipe server without protocol knowledge.</summary>
internal sealed class RawPipeServer : IDisposable
{
    private readonly NamedPipeServerStream _stream;

    /// <summary>Opens the pipe. No instance limit by default: a client handle can keep the previous server of the name alive.</summary>
    public RawPipeServer(string name, int maxInstances = NamedPipeServerStream.MaxAllowedServerInstances) =>
        _stream = new NamedPipeServerStream(
            name, PipeDirection.InOut, maxInstances, PipeTransmissionMode.Byte, PipeOptions.Asynchronous);

    /// <summary>Opens the pipe, waits for the reader and sends it a valid handshake for <see cref="Entry64"/>.</summary>
    public static RawPipeServer Serving(string name)
    {
        var server = new RawPipeServer(name);
        server.Accept();
        server.Write(PipeTestSupport.Handshake(Unsafe.SizeOf<Entry64>()));
        return server;
    }

    public void Accept()
    {
        using var limit = new CancellationTokenSource(PipeTestSupport.TimeoutMs);
        _stream.WaitForConnectionAsync(limit.Token).GetAwaiter().GetResult();
    }

    public void Write(ReadOnlySpan<byte> bytes)
    {
        using var limit = new CancellationTokenSource(PipeTestSupport.TimeoutMs);
        _stream.WriteAsync(bytes.ToArray(), limit.Token).AsTask().GetAwaiter().GetResult();
    }

    public void Dispose() => _stream.Dispose();
}

/// <summary>A <c>Next</c> that is always healthy and counts what reaches it.</summary>
internal sealed class CountingNext<T> : DispatchSink<T> where T : unmanaged
{
    private long _received;

    public long Received => Volatile.Read(ref _received);

    public override bool IsHealthy => true;

    protected override bool Accept(in T item) { Interlocked.Increment(ref _received); return true; }

    public override void Flush()   { }
    public override void Dispose() { }
}
