using BenchmarkDotNet.Attributes;
using Prim.Buffers;

namespace Relay.Benchmarks;

/// <summary>
/// Measures publish plus drain of small batches the way a queue sink drains: one TryConsumeBatch into a
/// 256-item buffer. A trickle workload yields batches of 1 to 4, which the 32-item benchmarks do not show.
/// </summary>
[MemoryDiagnoser]
public class BatchConsumeBenchmarks
{
    private const int Capacity      = 1024;
    private const int SinkBatchSize = 256;

    private SpscRing<Entry64> _ring = null!;
    private Entry64[] _batch   = null!;
    private Entry64[] _scratch = null!;

    [Params(1, 4, 32)]
    public int BatchSize;

    [GlobalSetup]
    public void GlobalSetup()
    {
        _ring    = new SpscRing<Entry64>(Capacity);
        _batch   = new Entry64[BatchSize];
        _scratch = new Entry64[SinkBatchSize];
        for (int i = 0; i < BatchSize; i++) _batch[i] = new Entry64 { A = i, B = 99 };
    }

    [GlobalCleanup]
    public void GlobalCleanup() => _ring.Dispose();

    /// <summary>Publish <see cref="BatchSize"/> items, then drain them in one call.</summary>
    [Benchmark]
    public int RoundTrip()
    {
        _ring.TryPublishBatch(_batch);
        return _ring.TryConsumeBatch(_scratch);
    }
}
