using System;
using System.IO.Pipes;
using System.Runtime.CompilerServices;
using System.Threading;
using BenchmarkDotNet.Attributes;
using Relay.Pipes;

namespace Relay.Benchmarks.Sinks;

/// <summary>
/// Measures the producer cost of <see cref="PipeBroadcastSink{T}"/>: one <c>Enqueue</c> with 0, 1 and 4 connected clients.
/// </summary>
/// <remarks>
/// <para>Paced on purpose. One invocation publishes half a ring, and <see cref="WaitForClients"/> lets every client read
/// all of it before the next one. An unpaced loop would measure the full-ring path; <see cref="Cleanup"/> throws if one
/// item took that path.</para>
/// <para>The sink always has 4 slots, so only the number of connected clients changes. With 0 clients the item is
/// counted in <see cref="PipeBroadcastSink{T}.DroppedNoClient"/>.</para>
/// </remarks>
[MemoryDiagnoser]
public class PipeBroadcastSinkBenchmarks
{
    private const int RingCapacity  = 65_536;
    private const int ItemCount     = 32_768;
    private const int MaxClients    = 4;
    private const int HandshakeSize = 8;
    private const int TimeoutMs     = 30_000;

    private PipeBroadcastSink<Entry64> _sink    = null!;
    private Client[]                   _clients = null!;
    private long                       _published;

    [Params(0, 1, 4)]
    public int Clients;

    [GlobalSetup]
    public void Setup()
    {
        string name = "rp-" + Guid.NewGuid().ToString("N")[..8];
        _published = 0;
        _sink      = new PipeBroadcastSink<Entry64>(name, RingCapacity, MaxClients);
        _sink.Start();
        _clients = new Client[Clients];
        for (int i = 0; i < Clients; i++) _clients[i] = new Client(name);
        WaitUntil(() => _sink.ConnectedClients == Clients);
    }

    [IterationSetup]
    public void WaitForClients()
    {
        long expected = HandshakeSize + _published * Unsafe.SizeOf<Entry64>();
        foreach (var client in _clients) WaitUntil(() => client.BytesRead == expected);
    }

    [GlobalCleanup]
    public void Cleanup()
    {
        long dropped = _sink.DroppedRingFull;
        _sink.Dispose();
        foreach (var client in _clients) client.Dispose();
        if (dropped != 0)
            throw new InvalidOperationException($"{dropped} items met a full ring: the numbers do not measure the publish path.");
    }

    [Benchmark(OperationsPerInvoke = ItemCount)]
    public void Enqueue()
    {
        var     sink = _sink;
        Entry64 item = default;
        for (int i = 0; i < ItemCount; i++)
        {
            item.A = i;
            sink.Enqueue(in item);
        }
        _published += ItemCount;
    }

    private static void WaitUntil(Func<bool> condition)
    {
        if (!SpinWait.SpinUntil(condition, TimeoutMs))
            throw new TimeoutException($"The clients were not ready within {TimeoutMs} ms.");
    }

    /// <summary>Reads and counts raw bytes on its own thread until the sink closes the pipe.</summary>
    private sealed class Client : IDisposable
    {
        private readonly NamedPipeClientStream _stream;
        private readonly Thread                _thread;
        private long                           _bytesRead;

        public Client(string pipeName)
        {
            _stream = new NamedPipeClientStream(".", pipeName, PipeDirection.InOut);
            _stream.Connect(TimeoutMs);
            _thread = new Thread(Drain) { IsBackground = true, Name = "bench-pipe-client" };
            _thread.Start();
        }

        public long BytesRead => Volatile.Read(ref _bytesRead);

        /// <summary>Call after the sink closed the pipe, which ends the thread.</summary>
        public void Dispose()
        {
            _thread.Join(TimeoutMs);
            _stream.Dispose();
        }

        private void Drain()
        {
            var buffer = new byte[65_536];
            int read;
            while ((read = _stream.Read(buffer)) > 0) Volatile.Write(ref _bytesRead, _bytesRead + read);
        }
    }
}
