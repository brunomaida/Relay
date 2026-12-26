---
title: "Benchmark History"
type: bench-history
solution: Relay
created: 2026-06-11
---

# Benchmark History

_generated 2026-12-26T03:30:49Z · env `6db0cb7a` · Intel Xeon Processor 2.10GHz · .NET 9.0.14 (9.0.1426.11910) · 4 cores · BDN 0.13.12_

_Methodology: `docs/bench-methodology.md` (v2)_

> Derived file — **do not edit by hand**. Regenerate with `/bench-report ingest`.
> Interactive view: Atlas Bench tab (`http://127.0.0.1:5190/`), reads `bench-history.json`.

## 2026-12-26

### Relay.Benchmarks.Sinks.UnixSocketSinkBenchmarks — 03:29:42Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Sinks.UnixSocketSinkBenchmarks.Push_Single(ItemCount: 100000)` | 2.48 ms | 124.65 µs | 2.66 ms | 135.98 KB | ≈ +0.1% |
| `Relay.Benchmarks.Sinks.UnixSocketSinkBenchmarks.Push_Single(ItemCount: 1000000)` | 32.75 ms | 1.96 ms | 36.23 ms | 136.00 KB | ≈ +3.5% |

### Relay.Benchmarks.Sinks.UdpSinkBenchmarks — 03:27:48Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Sinks.UdpSinkBenchmarks.Push_Single(ItemCount: 100000)` | 3.02 ms | 56.46 µs | 3.11 ms | 65.71 KB | ▼ -15.3% |
| `Relay.Benchmarks.Sinks.UdpSinkBenchmarks.Push_Single(ItemCount: 1000000)` | 14.36 ms | 76.20 µs | 14.50 ms | 65.72 KB | ▼ -8.7% |

### Relay.Benchmarks.Sinks.RotatingFileSinkBenchmarks — 03:26:48Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Sinks.RotatingFileSinkBenchmarks.ShouldRotate_Predicate` | 0.40 ns | 0.04 ns | 0.46 ns | 0 | ≈ -11.7% |
| `Relay.Benchmarks.Sinks.RotatingFileSinkBenchmarks.ShouldRotate_HotPath` | 72.22 ns | 34.12 ns | 142.10 ns | 0 | ≈ -43.7% |

### Relay.Benchmarks.Sinks.RamPacketSinkBenchmarks — 03:23:38Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Sinks.RamPacketSinkBenchmarks.Accept_Single(PayloadSize: 64)` | 6.63 ns | 0.14 ns | 6.92 ns | 0 | ≈ +0.5% |
| `Relay.Benchmarks.Sinks.RamPacketSinkBenchmarks.Accept_Single(PayloadSize: 256)` | 7.61 ns | 0.27 ns | 8.09 ns | 0 | ▲ +16.0% |

### Relay.Benchmarks.Sinks.NamedPipeSinkBenchmarks — 03:22:49Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Sinks.NamedPipeSinkBenchmarks.Push_Single(ItemCount: 10000)` | 1.14 ms | 20.77 µs | 1.17 ms | 135.43 KB | ▼ -9.4% |
| `Relay.Benchmarks.Sinks.NamedPipeSinkBenchmarks.Push_Single(ItemCount: 100000)` | 2.47 ms | 95.95 µs | 2.59 ms | 136.86 KB | ≈ +6.6% |

### Relay.Benchmarks.Sinks.MmfSinkBenchmarks — 03:21:54Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Sinks.MmfSinkBenchmarks.Push_Single(ItemCount: 100000)` | 4.97 ms | 485.06 µs | 6.09 ms | 18.19 KB | ≈ -19.5% |
| `Relay.Benchmarks.Sinks.MmfSinkBenchmarks.Push_Single(ItemCount: 1000000)` | 11.77 ms | 802.44 µs | 13.21 ms | 18.19 KB | ≈ -23.4% |

### Relay.Benchmarks.Sinks.BatchSinkBenchmarks — 03:21:51Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Sinks.BatchSinkBenchmarks.Enqueue_RingPublish` | 93.62 ns | 9.86 ns | 111.16 ns | 0 | ≈ +3.1% |

### Relay.Benchmarks.Receivers.UdpReceiverBenchmark — 03:20:20Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Receivers.UdpReceiverBenchmark.Poll_Empty` | 262.61 ns | 6.32 ns | 268.85 ns | 0 | ▼ -25.5% |
| `Relay.Benchmarks.Receivers.UdpReceiverBenchmark.Roundtrip_PerFrame` | 2.25 µs | 157.28 ns | 2.43 µs | 72 B | ≈ +9.7% |

### Relay.Benchmarks.PacketSinks.TcpSinkBenchmark — 03:20:06Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.PacketSinks.TcpSinkBenchmark.TcpSink_Enqueue_128B` | 17.91 ns | 0.22 ns | 18.18 ns | 0 | ≈ -3.6% |

### Relay.Benchmarks.PacketSinks.QueueSinkPacketThroughputBenchmarks — 03:19:59Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.PacketSinks.QueueSinkPacketThroughputBenchmarks.Push_Single(ItemCount: 100000)` | 4.90 ms | 170.50 µs | 5.08 ms | 65.08 KB | ≈ +5.4% |
| `Relay.Benchmarks.PacketSinks.QueueSinkPacketThroughputBenchmarks.Push_Single_SlowBackend(ItemCount: 100000)` | 3.62 ms | 28.55 µs | 3.66 ms | 65.08 KB | ▲ +13.0% |
| `Relay.Benchmarks.PacketSinks.QueueSinkPacketThroughputBenchmarks.Push_Single(ItemCount: 1000000)` | 47.40 ms | 982.35 µs | 49.16 ms | 65.13 KB | ≈ +6.1% |
| `Relay.Benchmarks.PacketSinks.QueueSinkPacketThroughputBenchmarks.Push_Single_SlowBackend(ItemCount: 1000000)` | 13.14 ms | 356.39 µs | 13.79 ms | 65.08 KB | ≈ -2.7% |

### Relay.Benchmarks.PacketSinks.PropagatePacketBenchmarks — 03:18:15Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.PacketSinks.PropagatePacketBenchmarks.Depth1_Healthy_Default` | 0.35 ns | 0.00 ns | 0.36 ns | 0 | ≈ +9.3% |
| `Relay.Benchmarks.PacketSinks.PropagatePacketBenchmarks.Depth1_Healthy_Propagate_NoNext` | 0.33 ns | 0.01 ns | 0.35 ns | 0 | ≈ -7.6% |
| `Relay.Benchmarks.PacketSinks.PropagatePacketBenchmarks.Depth2_Propagate_Fork` | 6.38 ns | 0.06 ns | 6.47 ns | 0 | ▼ -26.4% |
| `Relay.Benchmarks.PacketSinks.PropagatePacketBenchmarks.Depth2_Fork_Wrapped` | 6.71 ns | 0.02 ns | 6.75 ns | 0 | ≈ -3.3% |

### Relay.Benchmarks.PacketSinks.MultiPacketIsHealthyBenchmarks — 03:16:22Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.PacketSinks.MultiPacketIsHealthyBenchmarks.Multi_Packet_IsHealthy` | 1.05 ns | 0.00 ns | 1.05 ns | 0 | ≈ -7.5% |

### Relay.Benchmarks.PacketSinks.MultiPacketEnqueueBenchmarks — 03:15:40Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.PacketSinks.MultiPacketEnqueueBenchmarks.Multi_Packet_Enqueue` | 5.30 ns | 0.23 ns | 5.77 ns | 0 | ≈ -0.5% |
| `Relay.Benchmarks.PacketSinks.MultiPacketEnqueueBenchmarks.Multi2_Packet_Enqueue` | 6.99 ns | 0.03 ns | 7.03 ns | 0 | ≈ -5.5% |

### Relay.Benchmarks.PacketSinks.MpscPacketQueueSinkThroughputBenchmarks — 03:14:51Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.PacketSinks.MpscPacketQueueSinkThroughputBenchmarks.Push_Single(ItemCount: 100000)` | 5.79 ms | 623.25 µs | 6.80 ms | 64.98 KB | ≈ +21.3% |
| `Relay.Benchmarks.PacketSinks.MpscPacketQueueSinkThroughputBenchmarks.Push_Single_SlowBackend(ItemCount: 100000)` | 3.71 ms | 73.01 µs | 3.82 ms | 64.98 KB | ▲ +8.7% |
| `Relay.Benchmarks.PacketSinks.MpscPacketQueueSinkThroughputBenchmarks.Push_Single(ItemCount: 1000000)` | 58.82 ms | 9.35 ms | 75.09 ms | 65.01 KB | ≈ +13.0% |
| `Relay.Benchmarks.PacketSinks.MpscPacketQueueSinkThroughputBenchmarks.Push_Single_SlowBackend(ItemCount: 1000000)` | 13.02 ms | 350.97 µs | 13.69 ms | 64.98 KB | ≈ -4.9% |

### Relay.Benchmarks.PacketSinks.FilterPacketSinkBenchmarks — 03:10:30Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.PacketSinks.FilterPacketSinkBenchmarks.Filter_Packet_Pass` | 2.51 ns | 0.10 ns | 2.70 ns | 0 | ▼ -35.8% |
| `Relay.Benchmarks.PacketSinks.FilterPacketSinkBenchmarks.Filter_Packet_Reject` | 0.39 ns | 0.03 ns | 0.45 ns | 0 | ≈ -33.0% |

### Relay.Benchmarks.PacketSinks.FileSinkBenchmark — 03:09:20Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.PacketSinks.FileSinkBenchmark.FileSink_Enqueue_128B` | 28.39 ns | 1.69 ns | 30.37 ns | 0 | ≈ +4.5% |

### Relay.Benchmarks.PacketSinks.ChainBenchmark — 03:09:14Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.PacketSinks.ChainBenchmark.TcpSink_NoPropagation` | 48.87 ns | 2.26 ns | 51.15 ns | 0 | ≈ -1.1% |
| `Relay.Benchmarks.PacketSinks.ChainBenchmark.FanOut_2Sinks` | 65.37 ns | 3.20 ns | 68.15 ns | 0 | ≈ +8.6% |
| `Relay.Benchmarks.PacketSinks.ChainBenchmark.SerializeSink_Overhead` | 83.38 ns | 25.62 ns | 103.77 ns | 0 | ≈ +38.6% |

### Relay.Benchmarks.Internal.QueueSinkLatencyBenchmark — 03:08:26Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Internal.QueueSinkLatencyBenchmark.Measure_P999_Latency_Ns(Scenario: Default)` | 203.11 ms | 452.06 µs | 203.54 ms | 17.65 KB | ≈ +0.8% |
| `Relay.Benchmarks.Internal.QueueSinkLatencyBenchmark.Measure_P999_Latency_Ns(Scenario: NormalPriority)` | 201.97 ms | 777.31 µs | 202.53 ms | 17.65 KB | ≈ -0.9% |
| `Relay.Benchmarks.Internal.QueueSinkLatencyBenchmark.Measure_P999_Latency_Ns(Scenario: NormalPinned)` | 204.88 ms | 1.38 ms | 206.45 ms | 29.70 KB | ≈ +0.4% |

### Relay.Benchmarks.Baselines.TypedSinkBaselineBenchmark — 03:08:20Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Baselines.TypedSinkBaselineBenchmark.TcpSinkTyped_Enqueue` | 0.94 ns | 0.09 ns | 1.11 ns | 0 | ≈ +29.2% |

### Relay.Benchmarks.RingBufferBenchmarks — 03:07:47Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.RingBufferBenchmarks.TryConsume_Empty(Capacity: 64)` | 0.30 ns | 0.02 ns | 0.32 ns | 0 | ≈ -15.2% |
| `Relay.Benchmarks.RingBufferBenchmarks.RoundTrip(Capacity: 64)` | 1.30 ns | 0.01 ns | 1.31 ns | 0 | ≈ -3.4% |
| `Relay.Benchmarks.RingBufferBenchmarks.TryPublish_Full(Capacity: 64)` | 0.31 ns | 0.01 ns | 0.33 ns | 0 | ≈ -12.3% |
| `Relay.Benchmarks.RingBufferBenchmarks.RoundTrip_Batch32(Capacity: 64)` | 55.63 ns | 1.43 ns | 57.97 ns | 0 | ≈ -3.3% |
| `Relay.Benchmarks.RingBufferBenchmarks.TryConsume_Empty(Capacity: 1024)` | 0.46 ns | 0.16 ns | 0.79 ns | 0 | ≈ +30.8% |
| `Relay.Benchmarks.RingBufferBenchmarks.RoundTrip(Capacity: 1024)` | 1.79 ns | 0.01 ns | 1.81 ns | 0 | ≈ -23.4% |
| `Relay.Benchmarks.RingBufferBenchmarks.TryPublish_Full(Capacity: 1024)` | 0.37 ns | 0.03 ns | 0.44 ns | 0 | ≈ +5.6% |
| `Relay.Benchmarks.RingBufferBenchmarks.RoundTrip_Batch32(Capacity: 1024)` | 75.89 ns | 0.26 ns | 76.26 ns | 0 | ≈ +1.2% |
| `Relay.Benchmarks.RingBufferBenchmarks.TryConsume_Empty(Capacity: 65536)` | 0.02 ns | 0.01 ns | 0.03 ns | 0 | ≈ +1231.9% |
| `Relay.Benchmarks.RingBufferBenchmarks.RoundTrip(Capacity: 65536)` | 1.50 ns | 0.12 ns | 1.75 ns | 0 | ≈ -19.6% |
| `Relay.Benchmarks.RingBufferBenchmarks.TryPublish_Full(Capacity: 65536)` | 0.36 ns | 0.03 ns | 0.40 ns | 0 | ≈ +5.6% |
| `Relay.Benchmarks.RingBufferBenchmarks.RoundTrip_Batch32(Capacity: 65536)` | 112.99 ns | 1.95 ns | 116.16 ns | 0 | ≈ -0.3% |

### Relay.Benchmarks.QueuePipeThroughputBenchmarks — 03:00:13Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.Push_Single(ItemCount: 100000)` | 1.18 ms | 18.51 µs | 1.21 ms | 16.93 KB | ≈ -0.1% |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.Push_Batch32(ItemCount: 100000)` | 1.18 ms | 47.58 µs | 1.28 ms | 16.93 KB | ≈ +1.7% |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.Push_Single_SlowBackend(ItemCount: 100000)` | 139.76 ms | 843.80 µs | 141.15 ms | 17.10 KB | ▲ +48.4% |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.Push_Batch32_SlowBackend(ItemCount: 100000)` | 96.01 ms | 2.75 ms | 100.57 ms | 17.04 KB | ▼ -30.8% |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.MpscPush_Single(ItemCount: 100000)` | 2.89 ms | 182.91 µs | 3.16 ms | 16.83 KB | ▼ -17.4% |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.MpscPush_Single_SlowBackend(ItemCount: 100000)` | 143.81 ms | 2.12 ms | 147.80 ms | 17.00 KB | ≈ +0.7% |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.Push_Single(ItemCount: 1000000)` | 5.92 ms | 54.62 µs | 6.00 ms | 16.93 KB | ▼ -6.6% |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.Push_Batch32(ItemCount: 1000000)` | 3.50 ms | 70.81 µs | 3.62 ms | 16.93 KB | ≈ +0.8% |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.Push_Single_SlowBackend(ItemCount: 1000000)` | 98.52 ms | 1.71 ms | 100.96 ms | 17.04 KB | ▼ -30.8% |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.Push_Batch32_SlowBackend(ItemCount: 1000000)` | 94.87 ms | 397.84 µs | 95.47 ms | 17.04 KB | ▼ -32.0% |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.MpscPush_Single(ItemCount: 1000000)` | 31.24 ms | 2.37 ms | 35.53 ms | 16.84 KB | ▲ +20.3% |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.MpscPush_Single_SlowBackend(ItemCount: 1000000)` | 130.24 ms | 26.73 ms | 175.41 ms | 17.00 KB | ≈ +30.7% |

### Relay.Benchmarks.PropagateBenchmarks — 02:52:53Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.PropagateBenchmarks.Depth1_Healthy_Default` | 0.48 ns | 0.16 ns | 0.98 ns | 0 | ≈ +21.5% |
| `Relay.Benchmarks.PropagateBenchmarks.Depth1_Healthy_Propagate_NoNext` | 0.40 ns | 0.01 ns | 0.42 ns | 0 | ≈ +2.0% |
| `Relay.Benchmarks.PropagateBenchmarks.Depth2_Propagate_Fork` | 3.86 ns | 0.03 ns | 3.91 ns | 0 | ▼ -22.2% |
| `Relay.Benchmarks.PropagateBenchmarks.Depth2_Fork_Wrapped` | 5.25 ns | 0.01 ns | 5.27 ns | 0 | ▼ -23.2% |

### Relay.Benchmarks.MultiIsHealthyBenchmarks — 02:49:34Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.MultiIsHealthyBenchmarks.Multi_IsHealthy` | 1.15 ns | 0.05 ns | 1.21 ns | 0 | ≈ +8.5% |
| `Relay.Benchmarks.MultiIsHealthyBenchmarks.Multi2_IsHealthy` | 0.75 ns | 0.04 ns | 0.83 ns | 0 | ≈ +4.0% |

### Relay.Benchmarks.MultiEnqueueBenchmarks — 02:48:01Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.MultiEnqueueBenchmarks.Multi_Enqueue` | 5.55 ns | 0.17 ns | 5.93 ns | 0 | ≈ +3.0% |
| `Relay.Benchmarks.MultiEnqueueBenchmarks.Multi2_Enqueue` | 6.14 ns | 0.17 ns | 6.46 ns | 0 | ≈ +2.7% |

### Relay.Benchmarks.MpscSlotLayoutBenchmarks — 02:46:45Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.StrideLayout_Throughput(ProducerCount: 1, Capacity: 1024)` | 748.45 ms | 150.42 ms | 967.42 ms | 760 B | ≈ +0.0% |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.LegacySlotLayout_Throughput(ProducerCount: 1, Capacity: 1024)` | 793.87 ms | 153.71 ms | 984.86 ms | 760 B | ≈ +1.8% |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.StrideLayout_Throughput(ProducerCount: 1, Capacity: 65536)` | 67.07 ms | 10.28 ms | 86.38 ms | 760 B | ≈ -9.5% |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.LegacySlotLayout_Throughput(ProducerCount: 1, Capacity: 65536)` | 59.12 ms | 8.48 ms | 74.96 ms | 760 B | ≈ -3.7% |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.StrideLayout_Throughput(ProducerCount: 2, Capacity: 1024)` | 1.081 s | 233.56 ms | 1.467 s | 760 B | ≈ -14.1% |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.LegacySlotLayout_Throughput(ProducerCount: 2, Capacity: 1024)` | 1.195 s | 260.40 ms | 1.593 s | 760 B | ≈ -18.5% |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.StrideLayout_Throughput(ProducerCount: 2, Capacity: 65536)` | 176.65 ms | 13.13 ms | 205.74 ms | 760 B | ≈ -18.3% |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.LegacySlotLayout_Throughput(ProducerCount: 2, Capacity: 65536)` | 220.70 ms | 25.29 ms | 269.22 ms | 760 B | ≈ +6.7% |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.StrideLayout_Throughput(ProducerCount: 4, Capacity: 1024)` | 1.196 s | 248.99 ms | 1.655 s | 760 B | ≈ -28.2% |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.LegacySlotLayout_Throughput(ProducerCount: 4, Capacity: 1024)` | 1.518 s | 237.87 ms | 1.908 s | 760 B | ≈ -10.5% |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.StrideLayout_Throughput(ProducerCount: 4, Capacity: 65536)` | 481.38 ms | 70.05 ms | 611.84 ms | 760 B | ▼ -30.2% |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.LegacySlotLayout_Throughput(ProducerCount: 4, Capacity: 65536)` | 621.84 ms | 57.26 ms | 713.04 ms | 760 B | ≈ +6.9% |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.StrideLayout_Throughput(ProducerCount: 8, Capacity: 1024)` | 1.837 s | 322.91 ms | 2.387 s | 760 B | ≈ -18.2% |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.LegacySlotLayout_Throughput(ProducerCount: 8, Capacity: 1024)` | 2.345 s | 192.95 ms | 2.662 s | 760 B | ≈ +2.4% |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.StrideLayout_Throughput(ProducerCount: 8, Capacity: 65536)` | 1.214 s | 155.46 ms | 1.468 s | 760 B | ▼ -26.2% |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.LegacySlotLayout_Throughput(ProducerCount: 8, Capacity: 65536)` | 1.416 s | 66.69 ms | 1.525 s | 760 B | ≈ -3.3% |

### Relay.Benchmarks.MpscContentionBenchmarks — 02:18:34Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.MpscContentionBenchmarks.Mpsc_Throughput_TotalItems(ProducerCount: 1)` | 73.49 ms | 9.34 ms | 90.08 ms | 760 B | ≈ +10.7% |
| `Relay.Benchmarks.MpscContentionBenchmarks.Mpsc_Throughput_TotalItems(ProducerCount: 2)` | 236.28 ms | 31.52 ms | 295.06 ms | 760 B | ≈ +33.8% |
| `Relay.Benchmarks.MpscContentionBenchmarks.Mpsc_Throughput_TotalItems(ProducerCount: 4)` | 637.98 ms | 77.79 ms | 765.32 ms | 760 B | ≈ +21.4% |
| `Relay.Benchmarks.MpscContentionBenchmarks.Mpsc_Throughput_TotalItems(ProducerCount: 8)` | 1.629 s | 93.28 ms | 1.761 s | 424 B | ≈ +14.5% |

### Relay.Benchmarks.MpscByteRingBufferBenchmarks — 02:13:30Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 64, PayloadSize: 8)` | 5.10 ns | 0.09 ns | 5.30 ns | 0 | ≈ +0.8% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 64, PayloadSize: 8)` | 11.68 ns | 0.07 ns | 11.80 ns | 0 | ≈ +0.2% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 64, PayloadSize: 8)` | 1.19 ns | 0.02 ns | 1.21 ns | 0 | ≈ +2.3% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 64, PayloadSize: 8)` | 0.35 ns | 0.00 ns | 0.35 ns | 0 | ≈ -0.9% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 64, PayloadSize: 64)` | 1.13 ns | 0.01 ns | 1.14 ns | 0 | ≈ +0.2% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 64, PayloadSize: 64)` | 2.41 ns | 0.02 ns | 2.43 ns | 0 | ≈ +1.1% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 64, PayloadSize: 64)` | 1.05 ns | 0.00 ns | 1.05 ns | 0 | ≈ -0.5% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 64, PayloadSize: 64)` | 0.35 ns | 0.00 ns | 0.35 ns | 0 | ≈ +0.7% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 64, PayloadSize: 256)` | 1.12 ns | 0.01 ns | 1.12 ns | 0 | ≈ +30.0% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 64, PayloadSize: 256)` | 2.42 ns | 0.02 ns | 2.44 ns | 0 | ≈ -24.9% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 64, PayloadSize: 256)` | 1.06 ns | 0.01 ns | 1.07 ns | 0 | ≈ +0.2% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 64, PayloadSize: 256)` | 0.32 ns | 0.00 ns | 0.33 ns | 0 | ≈ -12.3% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 64, PayloadSize: 1024)` | 1.13 ns | 0.01 ns | 1.15 ns | 0 | ≈ +0.0% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 64, PayloadSize: 1024)` | 2.39 ns | 0.02 ns | 2.44 ns | 0 | ≈ -1.7% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 64, PayloadSize: 1024)` | 1.06 ns | 0.00 ns | 1.06 ns | 0 | ≈ +0.2% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 64, PayloadSize: 1024)` | 0.36 ns | 0.00 ns | 0.36 ns | 0 | ≈ +6.7% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 1024, PayloadSize: 8)` | 5.09 ns | 0.02 ns | 5.12 ns | 0 | ≈ +2.0% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 1024, PayloadSize: 8)` | 11.57 ns | 0.06 ns | 11.65 ns | 0 | ≈ +2.4% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 1024, PayloadSize: 8)` | 1.19 ns | 0.02 ns | 1.21 ns | 0 | ≈ -7.4% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 1024, PayloadSize: 8)` | 0.35 ns | 0.00 ns | 0.36 ns | 0 | ≈ -4.0% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 1024, PayloadSize: 64)` | 14.10 ns | 0.01 ns | 14.12 ns | 0 | ▲ +149.8% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 1024, PayloadSize: 64)` | 11.60 ns | 0.03 ns | 11.64 ns | 0 | ≈ -0.1% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 1024, PayloadSize: 64)` | 1.22 ns | 0.02 ns | 1.24 ns | 0 | ≈ +8.9% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 1024, PayloadSize: 64)` | 0.36 ns | 0.00 ns | 0.36 ns | 0 | ≈ +9.0% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 1024, PayloadSize: 256)` | 7.38 ns | 0.01 ns | 7.39 ns | 0 | ≈ +0.1% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 1024, PayloadSize: 256)` | 13.72 ns | 0.02 ns | 13.74 ns | 0 | ≈ +4.5% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 1024, PayloadSize: 256)` | 1.17 ns | 0.03 ns | 1.21 ns | 0 | ≈ -3.1% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 1024, PayloadSize: 256)` | 0.35 ns | 0.00 ns | 0.36 ns | 0 | ≈ +6.6% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 1024, PayloadSize: 1024)` | 1.17 ns | 0.01 ns | 1.19 ns | 0 | ≈ +1.7% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 1024, PayloadSize: 1024)` | 2.38 ns | 0.01 ns | 2.39 ns | 0 | ≈ +0.4% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 1024, PayloadSize: 1024)` | 1.06 ns | 0.00 ns | 1.06 ns | 0 | ≈ +1.8% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 1024, PayloadSize: 1024)` | 0.36 ns | 0.01 ns | 0.37 ns | 0 | ≈ +2.3% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 65536, PayloadSize: 8)` | 4.92 ns | 0.15 ns | 5.25 ns | 0 | ≈ +3.5% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 65536, PayloadSize: 8)` | 11.35 ns | 0.02 ns | 11.39 ns | 0 | ≈ +2.4% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 65536, PayloadSize: 8)` | 1.57 ns | 0.07 ns | 1.68 ns | 0 | ≈ +4.6% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 65536, PayloadSize: 8)` | 0.37 ns | 0.02 ns | 0.40 ns | 0 | ≈ -2.0% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 65536, PayloadSize: 64)` | 5.92 ns | 0.02 ns | 5.95 ns | 0 | ≈ +1.8% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 65536, PayloadSize: 64)` | 12.25 ns | 0.02 ns | 12.29 ns | 0 | ≈ +1.3% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 65536, PayloadSize: 64)` | 1.55 ns | 0.04 ns | 1.60 ns | 0 | ≈ -2.4% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 65536, PayloadSize: 64)` | 0.35 ns | 0.01 ns | 0.36 ns | 0 | ≈ -1.3% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 65536, PayloadSize: 256)` | 9.38 ns | 0.02 ns | 9.41 ns | 0 | ≈ -1.1% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 65536, PayloadSize: 256)` | 14.27 ns | 0.03 ns | 14.29 ns | 0 | ≈ +4.4% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 65536, PayloadSize: 256)` | 1.22 ns | 0.02 ns | 1.25 ns | 0 | ≈ +6.0% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 65536, PayloadSize: 256)` | 0.34 ns | 0.01 ns | 0.35 ns | 0 | ≈ -8.5% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 65536, PayloadSize: 1024)` | 25.03 ns | 0.04 ns | 25.09 ns | 0 | ≈ -0.1% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 65536, PayloadSize: 1024)` | 32.98 ns | 0.05 ns | 33.06 ns | 0 | ≈ -2.3% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 65536, PayloadSize: 1024)` | 1.23 ns | 0.02 ns | 1.25 ns | 0 | ≈ -1.4% |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 65536, PayloadSize: 1024)` | 0.35 ns | 0.00 ns | 0.35 ns | 0 | ≈ +3.8% |

### Relay.Benchmarks.MpscByteContentionBenchmarks — 01:51:17Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.MpscByteContentionBenchmarks.Mpsc_Byte_Throughput_TotalItems(ProducerCount: 1)` | 459.34 ms | 195.15 ms | 753.22 ms | 760 B | ≈ -3.8% |
| `Relay.Benchmarks.MpscByteContentionBenchmarks.Mpsc_Byte_Throughput_TotalItems(ProducerCount: 2)` | 941.15 ms | 253.45 ms | 1.319 s | 760 B | ≈ +1.3% |
| `Relay.Benchmarks.MpscByteContentionBenchmarks.Mpsc_Byte_Throughput_TotalItems(ProducerCount: 4)` | 913.39 ms | 278.95 ms | 1.430 s | 760 B | ≈ +1.6% |
| `Relay.Benchmarks.MpscByteContentionBenchmarks.Mpsc_Byte_Throughput_TotalItems(ProducerCount: 8)` | 1.111 s | 201.53 ms | 1.429 s | 760 B | ≈ +7.1% |

### Relay.Benchmarks.MpscBenchmarks — 01:44:35Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.MpscBenchmarks.Spsc_TryPublish_Baseline(Capacity: 64)` | 1.31 ns | 0.00 ns | 1.31 ns | 0 | ▼ -53.0% |
| `Relay.Benchmarks.MpscBenchmarks.Mpsc_TryPublish_NoContention(Capacity: 64)` | 11.48 ns | 0.02 ns | 11.50 ns | 0 | ▲ +11.8% |
| `Relay.Benchmarks.MpscBenchmarks.Mpsc_TryPublish_Full(Capacity: 64)` | 0.35 ns | 0.00 ns | 0.36 ns | 0 | ≈ -1.0% |
| `Relay.Benchmarks.MpscBenchmarks.Mpsc_TryConsume_Empty(Capacity: 64)` | 0.35 ns | 0.00 ns | 0.35 ns | 0 | ≈ -1.3% |
| `Relay.Benchmarks.MpscBenchmarks.Spsc_TryPublish_Baseline(Capacity: 1024)` | 1.74 ns | 0.00 ns | 1.74 ns | 0 | ≈ +10.9% |
| `Relay.Benchmarks.MpscBenchmarks.Mpsc_TryPublish_NoContention(Capacity: 1024)` | 11.12 ns | 0.05 ns | 11.17 ns | 0 | ≈ +1.0% |
| `Relay.Benchmarks.MpscBenchmarks.Mpsc_TryPublish_Full(Capacity: 1024)` | 0.35 ns | 0.01 ns | 0.37 ns | 0 | ≈ -7.4% |
| `Relay.Benchmarks.MpscBenchmarks.Mpsc_TryConsume_Empty(Capacity: 1024)` | 0.36 ns | 0.00 ns | 0.36 ns | 0 | ≈ +0.3% |
| `Relay.Benchmarks.MpscBenchmarks.Spsc_TryPublish_Baseline(Capacity: 65536)` | 1.86 ns | 0.01 ns | 1.88 ns | 0 | ≈ +0.2% |
| `Relay.Benchmarks.MpscBenchmarks.Mpsc_TryPublish_NoContention(Capacity: 65536)` | 11.69 ns | 0.01 ns | 11.70 ns | 0 | ≈ +1.8% |
| `Relay.Benchmarks.MpscBenchmarks.Mpsc_TryPublish_Full(Capacity: 65536)` | 0.35 ns | 0.00 ns | 0.35 ns | 0 | ≈ +0.6% |
| `Relay.Benchmarks.MpscBenchmarks.Mpsc_TryConsume_Empty(Capacity: 65536)` | 0.00 ns | 0.00 ns | 0.00 ns | 0 | ≈ -76.8% |

### Relay.Benchmarks.FilterSinkBenchmarks — 01:38:13Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.FilterSinkBenchmarks.Filter_Pass` | 3.87 ns | 0.01 ns | 3.87 ns | 0 | ≈ -16.2% |
| `Relay.Benchmarks.FilterSinkBenchmarks.Filter_Reject` | 0.72 ns | 0.00 ns | 0.72 ns | 0 | ≈ -1.6% |

### Relay.Benchmarks.EnqueueBenchmarks — 01:36:57Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.EnqueueBenchmarks.Depth1_Healthy` | 0.02 ns | 0.05 ns | 0.11 ns | 0 | ≈ +0.0% |
| `Relay.Benchmarks.EnqueueBenchmarks.Depth2_AcceptReject` | 2.87 ns | 0.00 ns | 2.87 ns | 0 | ▲ +157.1% |
| `Relay.Benchmarks.EnqueueBenchmarks.Depth2_HeadUnhealthy` | 1.11 ns | 0.01 ns | 1.13 ns | 0 | ≈ -0.0% |
| `Relay.Benchmarks.EnqueueBenchmarks.Depth3_AllUnhealthy` | 3.12 ns | 0.02 ns | 3.14 ns | 0 | ≈ -0.7% |

### Relay.Benchmarks.ByteRingBufferBenchmarks — 01:34:32Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 64, PayloadSize: 8)` | 0.40 ns | 0.04 ns | 0.45 ns | 0 | ≈ +240.1% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 64, PayloadSize: 8)` | 5.29 ns | 0.27 ns | 5.80 ns | 0 | ≈ +4.1% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 64, PayloadSize: 8)` | 1.51 ns | 0.07 ns | 1.62 ns | 0 | ≈ +8.4% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 64, PayloadSize: 64)` | 0.37 ns | 0.07 ns | 0.47 ns | 0 | ≈ +7.2% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 64, PayloadSize: 64)` | 1.09 ns | 0.01 ns | 1.10 ns | 0 | ≈ -2.4% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 64, PayloadSize: 64)` | 1.09 ns | 0.02 ns | 1.11 ns | 0 | ≈ +4.7% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 64, PayloadSize: 256)` | 0.35 ns | 0.01 ns | 0.37 ns | 0 | ≈ -0.4% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 64, PayloadSize: 256)` | 1.09 ns | 0.01 ns | 1.10 ns | 0 | ≈ +0.8% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 64, PayloadSize: 256)` | 1.05 ns | 0.01 ns | 1.06 ns | 0 | ≈ -0.9% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 64, PayloadSize: 1024)` | 0.35 ns | 0.00 ns | 0.35 ns | 0 | ≈ -1.4% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 64, PayloadSize: 1024)` | 1.09 ns | 0.01 ns | 1.11 ns | 0 | ≈ +1.0% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 64, PayloadSize: 1024)` | 1.06 ns | 0.00 ns | 1.06 ns | 0 | ≈ +2.3% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 1024, PayloadSize: 8)` | 0.35 ns | 0.01 ns | 0.36 ns | 0 | ≈ -2.8% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 1024, PayloadSize: 8)` | 5.04 ns | 0.02 ns | 5.06 ns | 0 | ≈ +0.4% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 1024, PayloadSize: 8)` | 1.42 ns | 0.00 ns | 1.42 ns | 0 | ≈ +0.9% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 1024, PayloadSize: 64)` | 0.36 ns | 0.00 ns | 0.36 ns | 0 | ≈ +2.5% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 1024, PayloadSize: 64)` | 5.47 ns | 0.01 ns | 5.48 ns | 0 | ≈ -0.3% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 1024, PayloadSize: 64)` | 1.44 ns | 0.02 ns | 1.47 ns | 0 | ≈ +4.0% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 1024, PayloadSize: 256)` | 0.35 ns | 0.00 ns | 0.36 ns | 0 | ≈ +1.6% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 1024, PayloadSize: 256)` | 8.35 ns | 0.02 ns | 8.37 ns | 0 | ≈ -0.1% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 1024, PayloadSize: 256)` | 1.41 ns | 0.01 ns | 1.43 ns | 0 | ≈ +1.5% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 1024, PayloadSize: 1024)` | 0.35 ns | 0.00 ns | 0.36 ns | 0 | ≈ -0.1% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 1024, PayloadSize: 1024)` | 1.11 ns | 0.03 ns | 1.15 ns | 0 | ≈ -3.2% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 1024, PayloadSize: 1024)` | 1.09 ns | 0.04 ns | 1.17 ns | 0 | ≈ -0.6% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 65536, PayloadSize: 8)` | 0.38 ns | 0.01 ns | 0.40 ns | 0 | ≈ +7.9% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 65536, PayloadSize: 8)` | 4.85 ns | 0.00 ns | 4.86 ns | 0 | ≈ +0.1% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 65536, PayloadSize: 8)` | 1.39 ns | 0.00 ns | 1.40 ns | 0 | ≈ +0.0% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 65536, PayloadSize: 64)` | 0.33 ns | 0.00 ns | 0.33 ns | 0 | ≈ -7.9% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 65536, PayloadSize: 64)` | 5.75 ns | 0.03 ns | 5.80 ns | 0 | ≈ +3.8% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 65536, PayloadSize: 64)` | 1.41 ns | 0.03 ns | 1.46 ns | 0 | ≈ -0.1% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 65536, PayloadSize: 256)` | 0.35 ns | 0.01 ns | 0.37 ns | 0 | ≈ +2.7% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 65536, PayloadSize: 256)` | 9.19 ns | 0.02 ns | 9.22 ns | 0 | ≈ -4.8% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 65536, PayloadSize: 256)` | 1.40 ns | 0.01 ns | 1.41 ns | 0 | ≈ -1.1% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 65536, PayloadSize: 1024)` | 0.35 ns | 0.01 ns | 0.36 ns | 0 | ≈ +4.9% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 65536, PayloadSize: 1024)` | 25.17 ns | 0.12 ns | 25.38 ns | 0 | ≈ +0.3% |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 65536, PayloadSize: 1024)` | 1.40 ns | 0.01 ns | 1.41 ns | 0 | ≈ +0.5% |

### Relay.Benchmarks.ByteEnqueueBenchmarks — 01:15:39Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.ByteEnqueueBenchmarks.Depth1_Byte_Healthy` | 0.34 ns | 0.00 ns | 0.35 ns | 0 | ≈ -9.0% |
| `Relay.Benchmarks.ByteEnqueueBenchmarks.Depth2_Byte_AcceptReject` | 3.20 ns | 0.01 ns | 3.22 ns | 0 | ▼ -49.5% |
| `Relay.Benchmarks.ByteEnqueueBenchmarks.Depth2_Byte_HeadUnhealthy` | 4.36 ns | 0.03 ns | 4.42 ns | 0 | ≈ +3.0% |
| `Relay.Benchmarks.ByteEnqueueBenchmarks.Depth3_Byte_AllUnhealthy` | 4.98 ns | 0.01 ns | 4.99 ns | 0 | ≈ +0.1% |
| `Relay.Benchmarks.ByteEnqueueBenchmarks.Depth1_Byte_TryEnqueue_Healthy` | 0.81 ns | 0.04 ns | 0.87 ns | 0 | ≈ +13.3% |
| `Relay.Benchmarks.ByteEnqueueBenchmarks.Depth1_Byte_TryEnqueue_Reject` | 0.33 ns | 0.04 ns | 0.38 ns | 0 | ≈ -10.6% |
| `Relay.Benchmarks.ByteEnqueueBenchmarks.Depth1_Byte_Drop_NextNull_Unhealthy` | 6.23 ns | 0.01 ns | 6.25 ns | 0 | ≈ -0.1% |
| `Relay.Benchmarks.ByteEnqueueBenchmarks.Depth1_Byte_Drop_NextNull_Reject` | 6.47 ns | 0.18 ns | 6.74 ns | 0 | ≈ +3.5% |

### Relay.Benchmarks.Sinks.UnixSocketSinkBenchmarks — 01:11:20Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Sinks.UnixSocketSinkBenchmarks.Push_Single(ItemCount: 100000)` | 2.48 ms | 109.91 µs | 2.67 ms | 135.98 KB | new |
| `Relay.Benchmarks.Sinks.UnixSocketSinkBenchmarks.Push_Single(ItemCount: 1000000)` | 31.63 ms | 1.44 ms | 33.94 ms | 136.00 KB | new |

### Relay.Benchmarks.Sinks.UdpSinkBenchmarks — 01:09:20Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Sinks.UdpSinkBenchmarks.Push_Single(ItemCount: 100000)` | 3.57 ms | 74.67 µs | 3.67 ms | 65.71 KB | new |
| `Relay.Benchmarks.Sinks.UdpSinkBenchmarks.Push_Single(ItemCount: 1000000)` | 15.73 ms | 272.26 µs | 16.20 ms | 65.72 KB | new |

### Relay.Benchmarks.Sinks.RotatingFileSinkBenchmarks — 01:08:36Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Sinks.RotatingFileSinkBenchmarks.ShouldRotate_Predicate` | 0.45 ns | 0.01 ns | 0.46 ns | 0 | new |
| `Relay.Benchmarks.Sinks.RotatingFileSinkBenchmarks.ShouldRotate_HotPath` | 128.20 ns | 19.34 ns | 160.20 ns | 0 | new |

### Relay.Benchmarks.Sinks.RamPacketSinkBenchmarks — 00:59:50Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Sinks.RamPacketSinkBenchmarks.Accept_Single(PayloadSize: 64)` | 6.60 ns | 0.03 ns | 6.64 ns | 0 | new |
| `Relay.Benchmarks.Sinks.RamPacketSinkBenchmarks.Accept_Single(PayloadSize: 256)` | 6.56 ns | 0.02 ns | 6.59 ns | 0 | new |

### Relay.Benchmarks.Sinks.NamedPipeSinkBenchmarks — 00:59:10Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Sinks.NamedPipeSinkBenchmarks.Push_Single(ItemCount: 10000)` | 1.26 ms | 21.47 µs | 1.30 ms | 135.70 KB | new |
| `Relay.Benchmarks.Sinks.NamedPipeSinkBenchmarks.Push_Single(ItemCount: 100000)` | 2.32 ms | 79.22 µs | 2.42 ms | 136.40 KB | new |

### Relay.Benchmarks.Sinks.MmfSinkBenchmarks — 00:58:23Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Sinks.MmfSinkBenchmarks.Push_Single(ItemCount: 100000)` | 6.18 ms | 614.73 µs | 7.25 ms | 18.19 KB | new |
| `Relay.Benchmarks.Sinks.MmfSinkBenchmarks.Push_Single(ItemCount: 1000000)` | 15.37 ms | 2.12 ms | 19.35 ms | 18.19 KB | new |

### Relay.Benchmarks.Sinks.BatchSinkBenchmarks — 00:58:19Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Sinks.BatchSinkBenchmarks.Enqueue_RingPublish` | 90.82 ns | 12.43 ns | 109.47 ns | 0 | new |

### Relay.Benchmarks.Receivers.UdpReceiverBenchmark — 00:57:33Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Receivers.UdpReceiverBenchmark.Poll_Empty` | 352.71 ns | 0.65 ns | 353.44 ns | 0 | new |
| `Relay.Benchmarks.Receivers.UdpReceiverBenchmark.Roundtrip_PerFrame` | 2.05 µs | 10.18 ns | 2.07 µs | 72 B | new |

### Relay.Benchmarks.PacketSinks.TcpSinkBenchmark — 00:57:18Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.PacketSinks.TcpSinkBenchmark.TcpSink_Enqueue_128B` | 18.59 ns | 0.43 ns | 18.86 ns | 0 | new |

### Relay.Benchmarks.PacketSinks.QueueSinkPacketThroughputBenchmarks — 00:57:11Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.PacketSinks.QueueSinkPacketThroughputBenchmarks.Push_Single(ItemCount: 100000)` | 4.65 ms | 119.19 µs | 4.80 ms | 65.08 KB | new |
| `Relay.Benchmarks.PacketSinks.QueueSinkPacketThroughputBenchmarks.Push_Single_SlowBackend(ItemCount: 100000)` | 3.20 ms | 83.92 µs | 3.33 ms | 65.08 KB | new |
| `Relay.Benchmarks.PacketSinks.QueueSinkPacketThroughputBenchmarks.Push_Single(ItemCount: 1000000)` | 44.67 ms | 1.74 ms | 47.79 ms | 65.12 KB | new |
| `Relay.Benchmarks.PacketSinks.QueueSinkPacketThroughputBenchmarks.Push_Single_SlowBackend(ItemCount: 1000000)` | 13.51 ms | 490.41 µs | 14.23 ms | 65.08 KB | new |

### Relay.Benchmarks.PacketSinks.PropagatePacketBenchmarks — 00:54:56Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.PacketSinks.PropagatePacketBenchmarks.Depth1_Healthy_Default` | 0.32 ns | 0.01 ns | 0.33 ns | 0 | new |
| `Relay.Benchmarks.PacketSinks.PropagatePacketBenchmarks.Depth1_Healthy_Propagate_NoNext` | 0.36 ns | 0.01 ns | 0.37 ns | 0 | new |
| `Relay.Benchmarks.PacketSinks.PropagatePacketBenchmarks.Depth2_Propagate_Fork` | 8.68 ns | 0.29 ns | 9.24 ns | 0 | new |
| `Relay.Benchmarks.PacketSinks.PropagatePacketBenchmarks.Depth2_Fork_Wrapped` | 6.94 ns | 0.12 ns | 7.18 ns | 0 | new |

### Relay.Benchmarks.PacketSinks.MultiPacketIsHealthyBenchmarks — 00:52:45Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.PacketSinks.MultiPacketIsHealthyBenchmarks.Multi_Packet_IsHealthy` | 1.14 ns | 0.07 ns | 1.25 ns | 0 | new |

### Relay.Benchmarks.PacketSinks.MultiPacketEnqueueBenchmarks — 00:52:00Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.PacketSinks.MultiPacketEnqueueBenchmarks.Multi_Packet_Enqueue` | 5.33 ns | 0.34 ns | 5.93 ns | 0 | new |
| `Relay.Benchmarks.PacketSinks.MultiPacketEnqueueBenchmarks.Multi2_Packet_Enqueue` | 7.39 ns | 0.51 ns | 8.52 ns | 0 | new |

### Relay.Benchmarks.PacketSinks.MpscPacketQueueSinkThroughputBenchmarks — 00:49:35Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.PacketSinks.MpscPacketQueueSinkThroughputBenchmarks.Push_Single(ItemCount: 100000)` | 4.77 ms | 388.19 µs | 5.39 ms | 64.98 KB | new |
| `Relay.Benchmarks.PacketSinks.MpscPacketQueueSinkThroughputBenchmarks.Push_Single_SlowBackend(ItemCount: 100000)` | 3.41 ms | 105.97 µs | 3.61 ms | 64.98 KB | new |
| `Relay.Benchmarks.PacketSinks.MpscPacketQueueSinkThroughputBenchmarks.Push_Single(ItemCount: 1000000)` | 52.04 ms | 8.25 ms | 66.61 ms | 65.04 KB | new |
| `Relay.Benchmarks.PacketSinks.MpscPacketQueueSinkThroughputBenchmarks.Push_Single_SlowBackend(ItemCount: 1000000)` | 13.69 ms | 266.67 µs | 14.17 ms | 64.98 KB | new |

### Relay.Benchmarks.PacketSinks.FilterPacketSinkBenchmarks — 00:44:10Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.PacketSinks.FilterPacketSinkBenchmarks.Filter_Packet_Pass` | 3.91 ns | 0.02 ns | 3.94 ns | 0 | new |
| `Relay.Benchmarks.PacketSinks.FilterPacketSinkBenchmarks.Filter_Packet_Reject` | 0.59 ns | 0.27 ns | 1.12 ns | 0 | new |

### Relay.Benchmarks.PacketSinks.FileSinkBenchmark — 00:41:47Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.PacketSinks.FileSinkBenchmark.FileSink_Enqueue_128B` | 27.18 ns | 0.91 ns | 28.24 ns | 0 | new |

### Relay.Benchmarks.PacketSinks.ChainBenchmark — 00:41:35Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.PacketSinks.ChainBenchmark.TcpSink_NoPropagation` | 49.41 ns | 1.29 ns | 50.57 ns | 0 | new |
| `Relay.Benchmarks.PacketSinks.ChainBenchmark.FanOut_2Sinks` | 60.17 ns | 2.87 ns | 62.68 ns | 0 | new |
| `Relay.Benchmarks.PacketSinks.ChainBenchmark.SerializeSink_Overhead` | 60.15 ns | 7.12 ns | 64.93 ns | 0 | new |

### Relay.Benchmarks.Internal.QueueSinkLatencyBenchmark — 00:41:13Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Internal.QueueSinkLatencyBenchmark.Measure_P999_Latency_Ns(Scenario: Default)` | 201.43 ms | 636.15 µs | 201.94 ms | 17.65 KB | new |
| `Relay.Benchmarks.Internal.QueueSinkLatencyBenchmark.Measure_P999_Latency_Ns(Scenario: NormalPriority)` | 203.89 ms | 394.45 µs | 204.13 ms | 17.65 KB | new |
| `Relay.Benchmarks.Internal.QueueSinkLatencyBenchmark.Measure_P999_Latency_Ns(Scenario: NormalPinned)` | 204.04 ms | 1.46 ms | 205.41 ms | 17.65 KB | new |

### Relay.Benchmarks.Baselines.TypedSinkBaselineBenchmark — 00:41:06Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Baselines.TypedSinkBaselineBenchmark.TcpSinkTyped_Enqueue` | 0.73 ns | 0.00 ns | 0.73 ns | 0 | new |

### Relay.Benchmarks.RingBufferBenchmarks — 00:40:44Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.RingBufferBenchmarks.TryConsume_Empty(Capacity: 64)` | 0.35 ns | 0.00 ns | 0.36 ns | 0 | new |
| `Relay.Benchmarks.RingBufferBenchmarks.RoundTrip(Capacity: 64)` | 1.35 ns | 0.07 ns | 1.47 ns | 0 | new |
| `Relay.Benchmarks.RingBufferBenchmarks.TryPublish_Full(Capacity: 64)` | 0.36 ns | 0.00 ns | 0.36 ns | 0 | new |
| `Relay.Benchmarks.RingBufferBenchmarks.RoundTrip_Batch32(Capacity: 64)` | 57.52 ns | 0.55 ns | 58.59 ns | 0 | new |
| `Relay.Benchmarks.RingBufferBenchmarks.TryConsume_Empty(Capacity: 1024)` | 0.35 ns | 0.00 ns | 0.36 ns | 0 | new |
| `Relay.Benchmarks.RingBufferBenchmarks.RoundTrip(Capacity: 1024)` | 2.34 ns | 0.02 ns | 2.36 ns | 0 | new |
| `Relay.Benchmarks.RingBufferBenchmarks.TryPublish_Full(Capacity: 1024)` | 0.35 ns | 0.00 ns | 0.36 ns | 0 | new |
| `Relay.Benchmarks.RingBufferBenchmarks.RoundTrip_Batch32(Capacity: 1024)` | 74.97 ns | 0.29 ns | 75.42 ns | 0 | new |
| `Relay.Benchmarks.RingBufferBenchmarks.TryConsume_Empty(Capacity: 65536)` | 0.00 ns | 0.00 ns | 0.00 ns | 0 | new |
| `Relay.Benchmarks.RingBufferBenchmarks.RoundTrip(Capacity: 65536)` | 1.87 ns | 0.07 ns | 1.96 ns | 0 | new |
| `Relay.Benchmarks.RingBufferBenchmarks.TryPublish_Full(Capacity: 65536)` | 0.34 ns | 0.00 ns | 0.34 ns | 0 | new |
| `Relay.Benchmarks.RingBufferBenchmarks.RoundTrip_Batch32(Capacity: 65536)` | 113.36 ns | 1.03 ns | 115.07 ns | 0 | new |

### Relay.Benchmarks.QueuePipeThroughputBenchmarks — 00:34:36Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.Push_Single(ItemCount: 100000)` | 1.18 ms | 31.03 µs | 1.24 ms | 16.93 KB | new |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.Push_Batch32(ItemCount: 100000)` | 1.16 ms | 13.08 µs | 1.17 ms | 16.93 KB | new |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.Push_Single_SlowBackend(ItemCount: 100000)` | 94.15 ms | 514.22 µs | 94.74 ms | 17.04 KB | new |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.Push_Batch32_SlowBackend(ItemCount: 100000)` | 138.84 ms | 965.53 µs | 140.37 ms | 17.10 KB | new |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.MpscPush_Single(ItemCount: 100000)` | 3.50 ms | 240.84 µs | 3.92 ms | 16.83 KB | new |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.MpscPush_Single_SlowBackend(ItemCount: 100000)` | 142.77 ms | 482.41 µs | 143.31 ms | 17.00 KB | new |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.Push_Single(ItemCount: 1000000)` | 6.34 ms | 87.96 µs | 6.47 ms | 16.93 KB | new |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.Push_Batch32(ItemCount: 1000000)` | 3.47 ms | 55.35 µs | 3.54 ms | 16.93 KB | new |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.Push_Single_SlowBackend(ItemCount: 1000000)` | 142.40 ms | 442.16 µs | 143.06 ms | 17.10 KB | new |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.Push_Batch32_SlowBackend(ItemCount: 1000000)` | 139.54 ms | 1.08 ms | 140.94 ms | 17.10 KB | new |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.MpscPush_Single(ItemCount: 1000000)` | 25.96 ms | 1.58 ms | 28.44 ms | 16.84 KB | new |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.MpscPush_Single_SlowBackend(ItemCount: 1000000)` | 99.64 ms | 472.59 µs | 100.22 ms | 16.96 KB | new |

### Relay.Benchmarks.PropagateBenchmarks — 00:28:31Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.PropagateBenchmarks.Depth1_Healthy_Default` | 0.40 ns | 0.00 ns | 0.40 ns | 0 | new |
| `Relay.Benchmarks.PropagateBenchmarks.Depth1_Healthy_Propagate_NoNext` | 0.40 ns | 0.01 ns | 0.40 ns | 0 | new |
| `Relay.Benchmarks.PropagateBenchmarks.Depth2_Propagate_Fork` | 4.97 ns | 0.02 ns | 5.00 ns | 0 | new |
| `Relay.Benchmarks.PropagateBenchmarks.Depth2_Fork_Wrapped` | 6.84 ns | 0.06 ns | 6.92 ns | 0 | new |

### Relay.Benchmarks.MultiIsHealthyBenchmarks — 00:26:37Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.MultiIsHealthyBenchmarks.Multi_IsHealthy` | 1.06 ns | 0.00 ns | 1.07 ns | 0 | new |
| `Relay.Benchmarks.MultiIsHealthyBenchmarks.Multi2_IsHealthy` | 0.72 ns | 0.01 ns | 0.74 ns | 0 | new |

### Relay.Benchmarks.MultiEnqueueBenchmarks — 00:25:09Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.MultiEnqueueBenchmarks.Multi_Enqueue` | 5.39 ns | 0.02 ns | 5.42 ns | 0 | new |
| `Relay.Benchmarks.MultiEnqueueBenchmarks.Multi2_Enqueue` | 5.98 ns | 0.01 ns | 5.99 ns | 0 | new |

### Relay.Benchmarks.MpscSlotLayoutBenchmarks — 00:24:31Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.StrideLayout_Throughput(ProducerCount: 1, Capacity: 1024)` | 748.15 ms | 144.76 ms | 948.91 ms | 760 B | new |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.LegacySlotLayout_Throughput(ProducerCount: 1, Capacity: 1024)` | 779.83 ms | 137.65 ms | 972.28 ms | 760 B | new |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.StrideLayout_Throughput(ProducerCount: 1, Capacity: 65536)` | 74.07 ms | 8.94 ms | 90.66 ms | 760 B | new |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.LegacySlotLayout_Throughput(ProducerCount: 1, Capacity: 65536)` | 61.39 ms | 10.03 ms | 75.82 ms | 760 B | new |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.StrideLayout_Throughput(ProducerCount: 2, Capacity: 1024)` | 1.259 s | 223.27 ms | 1.602 s | 760 B | new |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.LegacySlotLayout_Throughput(ProducerCount: 2, Capacity: 1024)` | 1.466 s | 218.87 ms | 1.810 s | 760 B | new |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.StrideLayout_Throughput(ProducerCount: 2, Capacity: 65536)` | 216.21 ms | 22.58 ms | 256.89 ms | 760 B | new |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.LegacySlotLayout_Throughput(ProducerCount: 2, Capacity: 65536)` | 206.88 ms | 13.97 ms | 232.72 ms | 760 B | new |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.StrideLayout_Throughput(ProducerCount: 4, Capacity: 1024)` | 1.665 s | 251.88 ms | 2.155 s | 760 B | new |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.LegacySlotLayout_Throughput(ProducerCount: 4, Capacity: 1024)` | 1.696 s | 202.22 ms | 2.033 s | 760 B | new |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.StrideLayout_Throughput(ProducerCount: 4, Capacity: 65536)` | 689.86 ms | 72.71 ms | 804.15 ms | 760 B | new |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.LegacySlotLayout_Throughput(ProducerCount: 4, Capacity: 65536)` | 581.90 ms | 67.82 ms | 713.74 ms | 760 B | new |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.StrideLayout_Throughput(ProducerCount: 8, Capacity: 1024)` | 2.246 s | 165.69 ms | 2.536 s | 760 B | new |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.LegacySlotLayout_Throughput(ProducerCount: 8, Capacity: 1024)` | 2.291 s | 161.68 ms | 2.536 s | 760 B | new |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.StrideLayout_Throughput(ProducerCount: 8, Capacity: 65536)` | 1.645 s | 73.61 ms | 1.738 s | 760 B | new |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.LegacySlotLayout_Throughput(ProducerCount: 8, Capacity: 65536)` | 1.465 s | 80.47 ms | 1.591 s | 760 B | new |

## 2026-12-25

### Relay.Benchmarks.MpscContentionBenchmarks — 23:53:09Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.MpscContentionBenchmarks.Mpsc_Throughput_TotalItems(ProducerCount: 1)` | 66.37 ms | 9.26 ms | 85.64 ms | 760 B | new |
| `Relay.Benchmarks.MpscContentionBenchmarks.Mpsc_Throughput_TotalItems(ProducerCount: 2)` | 176.66 ms | 12.41 ms | 200.78 ms | 760 B | new |
| `Relay.Benchmarks.MpscContentionBenchmarks.Mpsc_Throughput_TotalItems(ProducerCount: 4)` | 525.65 ms | 80.87 ms | 680.31 ms | 760 B | new |
| `Relay.Benchmarks.MpscContentionBenchmarks.Mpsc_Throughput_TotalItems(ProducerCount: 8)` | 1.423 s | 128.66 ms | 1.581 s | 760 B | new |

### Relay.Benchmarks.MpscByteRingBufferBenchmarks — 23:48:48Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 64, PayloadSize: 8)` | 5.06 ns | 0.00 ns | 5.07 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 64, PayloadSize: 8)` | 11.65 ns | 0.01 ns | 11.68 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 64, PayloadSize: 8)` | 1.16 ns | 0.04 ns | 1.23 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 64, PayloadSize: 8)` | 0.35 ns | 0.02 ns | 0.38 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 64, PayloadSize: 64)` | 1.12 ns | 0.01 ns | 1.14 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 64, PayloadSize: 64)` | 2.38 ns | 0.00 ns | 2.39 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 64, PayloadSize: 64)` | 1.05 ns | 0.00 ns | 1.06 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 64, PayloadSize: 64)` | 0.35 ns | 0.00 ns | 0.35 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 64, PayloadSize: 256)` | 0.86 ns | 0.01 ns | 0.87 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 64, PayloadSize: 256)` | 3.22 ns | 1.07 ns | 5.03 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 64, PayloadSize: 256)` | 1.06 ns | 0.03 ns | 1.10 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 64, PayloadSize: 256)` | 0.37 ns | 0.01 ns | 0.38 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 64, PayloadSize: 1024)` | 1.13 ns | 0.01 ns | 1.14 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 64, PayloadSize: 1024)` | 2.44 ns | 0.04 ns | 2.50 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 64, PayloadSize: 1024)` | 1.06 ns | 0.00 ns | 1.06 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 64, PayloadSize: 1024)` | 0.33 ns | 0.01 ns | 0.35 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 1024, PayloadSize: 8)` | 4.99 ns | 0.05 ns | 5.06 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 1024, PayloadSize: 8)` | 11.29 ns | 0.08 ns | 11.38 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 1024, PayloadSize: 8)` | 1.28 ns | 0.05 ns | 1.34 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 1024, PayloadSize: 8)` | 0.37 ns | 0.01 ns | 0.38 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 1024, PayloadSize: 64)` | 5.64 ns | 0.01 ns | 5.66 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 1024, PayloadSize: 64)` | 11.62 ns | 0.02 ns | 11.65 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 1024, PayloadSize: 64)` | 1.12 ns | 0.06 ns | 1.21 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 1024, PayloadSize: 64)` | 0.33 ns | 0.02 ns | 0.36 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 1024, PayloadSize: 256)` | 7.37 ns | 0.11 ns | 7.52 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 1024, PayloadSize: 256)` | 13.12 ns | 0.20 ns | 13.42 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 1024, PayloadSize: 256)` | 1.21 ns | 0.04 ns | 1.28 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 1024, PayloadSize: 256)` | 0.33 ns | 0.01 ns | 0.35 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 1024, PayloadSize: 1024)` | 1.15 ns | 0.02 ns | 1.18 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 1024, PayloadSize: 1024)` | 2.37 ns | 0.01 ns | 2.39 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 1024, PayloadSize: 1024)` | 1.04 ns | 0.02 ns | 1.07 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 1024, PayloadSize: 1024)` | 0.35 ns | 0.02 ns | 0.38 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 65536, PayloadSize: 8)` | 4.75 ns | 0.05 ns | 4.81 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 65536, PayloadSize: 8)` | 11.08 ns | 0.13 ns | 11.23 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 65536, PayloadSize: 8)` | 1.50 ns | 0.04 ns | 1.55 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 65536, PayloadSize: 8)` | 0.38 ns | 0.01 ns | 0.39 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 65536, PayloadSize: 64)` | 5.81 ns | 0.04 ns | 5.86 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 65536, PayloadSize: 64)` | 12.10 ns | 0.10 ns | 12.21 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 65536, PayloadSize: 64)` | 1.59 ns | 0.01 ns | 1.60 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 65536, PayloadSize: 64)` | 0.35 ns | 0.01 ns | 0.36 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 65536, PayloadSize: 256)` | 9.49 ns | 0.02 ns | 9.51 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 65536, PayloadSize: 256)` | 13.67 ns | 0.11 ns | 13.79 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 65536, PayloadSize: 256)` | 1.16 ns | 0.02 ns | 1.19 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 65536, PayloadSize: 256)` | 0.37 ns | 0.01 ns | 0.39 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 65536, PayloadSize: 1024)` | 25.06 ns | 0.07 ns | 25.16 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 65536, PayloadSize: 1024)` | 33.74 ns | 0.15 ns | 33.93 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 65536, PayloadSize: 1024)` | 1.24 ns | 0.04 ns | 1.28 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 65536, PayloadSize: 1024)` | 0.34 ns | 0.01 ns | 0.35 ns | 0 | new |

### Relay.Benchmarks.MpscByteContentionBenchmarks — 23:24:37Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.MpscByteContentionBenchmarks.Mpsc_Byte_Throughput_TotalItems(ProducerCount: 1)` | 477.57 ms | 165.35 ms | 774.47 ms | 760 B | new |
| `Relay.Benchmarks.MpscByteContentionBenchmarks.Mpsc_Byte_Throughput_TotalItems(ProducerCount: 2)` | 929.08 ms | 277.76 ms | 1.483 s | 760 B | new |
| `Relay.Benchmarks.MpscByteContentionBenchmarks.Mpsc_Byte_Throughput_TotalItems(ProducerCount: 4)` | 898.84 ms | 225.81 ms | 1.294 s | 760 B | new |
| `Relay.Benchmarks.MpscByteContentionBenchmarks.Mpsc_Byte_Throughput_TotalItems(ProducerCount: 8)` | 1.037 s | 189.85 ms | 1.386 s | 760 B | new |

### Relay.Benchmarks.MpscBenchmarks — 23:18:03Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.MpscBenchmarks.Spsc_TryPublish_Baseline(Capacity: 64)` | 2.79 ns | 0.10 ns | 2.96 ns | 0 | new |
| `Relay.Benchmarks.MpscBenchmarks.Mpsc_TryPublish_NoContention(Capacity: 64)` | 10.26 ns | 0.05 ns | 10.32 ns | 0 | new |
| `Relay.Benchmarks.MpscBenchmarks.Mpsc_TryPublish_Full(Capacity: 64)` | 0.36 ns | 0.01 ns | 0.37 ns | 0 | new |
| `Relay.Benchmarks.MpscBenchmarks.Mpsc_TryConsume_Empty(Capacity: 64)` | 0.35 ns | 0.01 ns | 0.36 ns | 0 | new |
| `Relay.Benchmarks.MpscBenchmarks.Spsc_TryPublish_Baseline(Capacity: 1024)` | 1.57 ns | 0.01 ns | 1.59 ns | 0 | new |
| `Relay.Benchmarks.MpscBenchmarks.Mpsc_TryPublish_NoContention(Capacity: 1024)` | 11.01 ns | 0.08 ns | 11.14 ns | 0 | new |
| `Relay.Benchmarks.MpscBenchmarks.Mpsc_TryPublish_Full(Capacity: 1024)` | 0.38 ns | 0.02 ns | 0.40 ns | 0 | new |
| `Relay.Benchmarks.MpscBenchmarks.Mpsc_TryConsume_Empty(Capacity: 1024)` | 0.35 ns | 0.01 ns | 0.37 ns | 0 | new |
| `Relay.Benchmarks.MpscBenchmarks.Spsc_TryPublish_Baseline(Capacity: 65536)` | 1.86 ns | 0.03 ns | 1.92 ns | 0 | new |
| `Relay.Benchmarks.MpscBenchmarks.Mpsc_TryPublish_NoContention(Capacity: 65536)` | 11.48 ns | 0.03 ns | 11.54 ns | 0 | new |
| `Relay.Benchmarks.MpscBenchmarks.Mpsc_TryPublish_Full(Capacity: 65536)` | 0.35 ns | 0.00 ns | 0.35 ns | 0 | new |
| `Relay.Benchmarks.MpscBenchmarks.Mpsc_TryConsume_Empty(Capacity: 65536)` | 0.00 ns | 0.00 ns | 0.01 ns | 0 | new |

### Relay.Benchmarks.FilterSinkBenchmarks — 23:11:30Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.FilterSinkBenchmarks.Filter_Pass` | 4.61 ns | 0.02 ns | 4.64 ns | 0 | new |
| `Relay.Benchmarks.FilterSinkBenchmarks.Filter_Reject` | 0.73 ns | 0.01 ns | 0.76 ns | 0 | new |

### Relay.Benchmarks.EnqueueBenchmarks — 23:10:22Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.EnqueueBenchmarks.Depth1_Healthy` | 0.00 ns | 0.00 ns | 0.00 ns | 0 | new |
| `Relay.Benchmarks.EnqueueBenchmarks.Depth2_AcceptReject` | 1.12 ns | 0.01 ns | 1.13 ns | 0 | new |
| `Relay.Benchmarks.EnqueueBenchmarks.Depth2_HeadUnhealthy` | 1.11 ns | 0.01 ns | 1.13 ns | 0 | new |
| `Relay.Benchmarks.EnqueueBenchmarks.Depth3_AllUnhealthy` | 3.14 ns | 0.02 ns | 3.17 ns | 0 | new |

### Relay.Benchmarks.ByteRingBufferBenchmarks — 23:07:58Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 64, PayloadSize: 8)` | 0.12 ns | 0.00 ns | 0.12 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 64, PayloadSize: 8)` | 5.08 ns | 0.03 ns | 5.12 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 64, PayloadSize: 8)` | 1.40 ns | 0.01 ns | 1.41 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 64, PayloadSize: 64)` | 0.34 ns | 0.01 ns | 0.35 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 64, PayloadSize: 64)` | 1.11 ns | 0.03 ns | 1.18 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 64, PayloadSize: 64)` | 1.04 ns | 0.01 ns | 1.06 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 64, PayloadSize: 256)` | 0.35 ns | 0.00 ns | 0.36 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 64, PayloadSize: 256)` | 1.08 ns | 0.01 ns | 1.09 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 64, PayloadSize: 256)` | 1.06 ns | 0.00 ns | 1.06 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 64, PayloadSize: 1024)` | 0.36 ns | 0.01 ns | 0.36 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 64, PayloadSize: 1024)` | 1.08 ns | 0.01 ns | 1.10 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 64, PayloadSize: 1024)` | 1.03 ns | 0.02 ns | 1.05 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 1024, PayloadSize: 8)` | 0.36 ns | 0.00 ns | 0.36 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 1024, PayloadSize: 8)` | 5.02 ns | 0.03 ns | 5.07 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 1024, PayloadSize: 8)` | 1.40 ns | 0.01 ns | 1.41 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 1024, PayloadSize: 64)` | 0.35 ns | 0.01 ns | 0.36 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 1024, PayloadSize: 64)` | 5.48 ns | 0.03 ns | 5.52 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 1024, PayloadSize: 64)` | 1.39 ns | 0.01 ns | 1.41 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 1024, PayloadSize: 256)` | 0.34 ns | 0.01 ns | 0.35 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 1024, PayloadSize: 256)` | 8.36 ns | 0.02 ns | 8.38 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 1024, PayloadSize: 256)` | 1.39 ns | 0.00 ns | 1.40 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 1024, PayloadSize: 1024)` | 0.35 ns | 0.00 ns | 0.36 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 1024, PayloadSize: 1024)` | 1.15 ns | 0.04 ns | 1.20 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 1024, PayloadSize: 1024)` | 1.10 ns | 0.08 ns | 1.27 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 65536, PayloadSize: 8)` | 0.35 ns | 0.00 ns | 0.35 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 65536, PayloadSize: 8)` | 4.85 ns | 0.01 ns | 4.86 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 65536, PayloadSize: 8)` | 1.39 ns | 0.00 ns | 1.40 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 65536, PayloadSize: 64)` | 0.35 ns | 0.01 ns | 0.36 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 65536, PayloadSize: 64)` | 5.54 ns | 0.01 ns | 5.55 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 65536, PayloadSize: 64)` | 1.41 ns | 0.02 ns | 1.44 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 65536, PayloadSize: 256)` | 0.34 ns | 0.00 ns | 0.35 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 65536, PayloadSize: 256)` | 9.65 ns | 0.04 ns | 9.72 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 65536, PayloadSize: 256)` | 1.41 ns | 0.02 ns | 1.44 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 65536, PayloadSize: 1024)` | 0.34 ns | 0.02 ns | 0.36 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 65536, PayloadSize: 1024)` | 25.10 ns | 0.07 ns | 25.22 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 65536, PayloadSize: 1024)` | 1.39 ns | 0.01 ns | 1.41 ns | 0 | new |

### Relay.Benchmarks.ByteEnqueueBenchmarks — 22:49:39Z  ·  _linux-cloud · env 6db0cb7a · 5a28711_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.ByteEnqueueBenchmarks.Depth1_Byte_Healthy` | 0.38 ns | 0.03 ns | 0.42 ns | 0 | new |
| `Relay.Benchmarks.ByteEnqueueBenchmarks.Depth2_Byte_AcceptReject` | 6.34 ns | 0.05 ns | 6.41 ns | 0 | new |
| `Relay.Benchmarks.ByteEnqueueBenchmarks.Depth2_Byte_HeadUnhealthy` | 4.24 ns | 0.02 ns | 4.27 ns | 0 | new |
| `Relay.Benchmarks.ByteEnqueueBenchmarks.Depth3_Byte_AllUnhealthy` | 4.98 ns | 0.02 ns | 5.01 ns | 0 | new |
| `Relay.Benchmarks.ByteEnqueueBenchmarks.Depth1_Byte_TryEnqueue_Healthy` | 0.72 ns | 0.01 ns | 0.73 ns | 0 | new |
| `Relay.Benchmarks.ByteEnqueueBenchmarks.Depth1_Byte_TryEnqueue_Reject` | 0.36 ns | 0.01 ns | 0.38 ns | 0 | new |
| `Relay.Benchmarks.ByteEnqueueBenchmarks.Depth1_Byte_Drop_NextNull_Unhealthy` | 6.24 ns | 0.01 ns | 6.25 ns | 0 | new |
| `Relay.Benchmarks.ByteEnqueueBenchmarks.Depth1_Byte_Drop_NextNull_Reject` | 6.25 ns | 0.02 ns | 6.28 ns | 0 | new |

## 2026-06-12

### Relay.Benchmarks.Sinks.UnixSocketSinkBenchmarks — 13:06:32Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Sinks.UnixSocketSinkBenchmarks.Push_Single(ItemCount: 100000)` | 3.68 ms | 50.93 µs | 3.73 ms | 136.01 KB | new |
| `Relay.Benchmarks.Sinks.UnixSocketSinkBenchmarks.Push_Single(ItemCount: 1000000)` | 18.88 ms | 2.40 ms | 21.24 ms | 135.98 KB | new |

### Relay.Benchmarks.Sinks.UdpSinkBenchmarks — 13:06:18Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Sinks.UdpSinkBenchmarks.Push_Single(ItemCount: 100000)` | 4.33 ms | 124.10 µs | 4.45 ms | 65.67 KB | new |
| `Relay.Benchmarks.Sinks.UdpSinkBenchmarks.Push_Single(ItemCount: 1000000)` | 10.17 ms | 173.10 µs | 10.29 ms | 65.68 KB | new |

### Relay.Benchmarks.Sinks.SharedMemorySinkBenchmarks — 13:06:06Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Sinks.SharedMemorySinkBenchmarks.Accept_Single(PayloadSize: 64)` | 7.23 ns | 0.06 ns | 7.28 ns | 0 | new |
| `Relay.Benchmarks.Sinks.SharedMemorySinkBenchmarks.Accept_Single(PayloadSize: 256)` | 10.35 ns | 0.20 ns | 10.55 ns | 0 | new |

### Relay.Benchmarks.Sinks.RotatingFileSinkBenchmarks — 13:05:48Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Sinks.RotatingFileSinkBenchmarks.ShouldRotate_Predicate` | 0.25 ns | 0.03 ns | 0.28 ns | 0 | new |
| `Relay.Benchmarks.Sinks.RotatingFileSinkBenchmarks.ShouldRotate_HotPath` | 24.31 ns | 6.08 ns | 30.30 ns | 0 | new |

### Relay.Benchmarks.Sinks.RamPacketSinkBenchmarks — 13:05:29Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Sinks.RamPacketSinkBenchmarks.Accept_Single(PayloadSize: 64)` | 4.51 ns | 0.02 ns | 4.53 ns | 0 | new |
| `Relay.Benchmarks.Sinks.RamPacketSinkBenchmarks.Accept_Single(PayloadSize: 256)` | 5.02 ns | 0.02 ns | 5.03 ns | 0 | new |

### Relay.Benchmarks.Sinks.NamedPipeSinkBenchmarks — 13:05:03Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Sinks.NamedPipeSinkBenchmarks.Push_Single(ItemCount: 10000)` | 548.78 µs | 13.88 µs | 558.06 µs | 134.57 KB | new |
| `Relay.Benchmarks.Sinks.NamedPipeSinkBenchmarks.Push_Single(ItemCount: 100000)` | 1.20 ms | 36.19 µs | 1.23 ms | 134.57 KB | new |

### Relay.Benchmarks.Sinks.MmfSinkBenchmarks — 13:04:51Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Sinks.MmfSinkBenchmarks.Push_Single(ItemCount: 100000)` | 7.28 ms | 70.15 µs | 7.35 ms | 18.38 KB | new |
| `Relay.Benchmarks.Sinks.MmfSinkBenchmarks.Push_Single(ItemCount: 1000000)` | 11.28 ms | 322.32 µs | 11.59 ms | 18.38 KB | new |

### Relay.Benchmarks.Sinks.BatchSinkBenchmarks — 13:04:50Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Sinks.BatchSinkBenchmarks.Enqueue_RingPublish` | 13.64 ns | 1.39 ns | 14.91 ns | 0 | new |

### Relay.Benchmarks.Receivers.UdpReceiverBenchmark — 13:04:37Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Receivers.UdpReceiverBenchmark.Poll_Empty` | 882.95 ns | 4.55 ns | 887.99 ns | 0 | new |
| `Relay.Benchmarks.Receivers.UdpReceiverBenchmark.Roundtrip_PerFrame` | 5.07 µs | 32.93 ns | 5.11 µs | 72 B | new |

### Relay.Benchmarks.Receivers.SharedMemorySpscReceiverBenchmark — 13:04:19Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Receivers.SharedMemorySpscReceiverBenchmark.Poll_Empty(PayloadSize: 64)` | 0.65 ns | 0.03 ns | 0.68 ns | 0 | new |
| `Relay.Benchmarks.Receivers.SharedMemorySpscReceiverBenchmark.Roundtrip_PerFrame(PayloadSize: 64)` | 19.65 ns | 0.27 ns | 19.89 ns | 0 | new |
| `Relay.Benchmarks.Receivers.SharedMemorySpscReceiverBenchmark.Poll_Empty(PayloadSize: 256)` | 1.19 ns | 0.03 ns | 1.21 ns | 0 | new |
| `Relay.Benchmarks.Receivers.SharedMemorySpscReceiverBenchmark.Roundtrip_PerFrame(PayloadSize: 256)` | 23.54 ns | 0.65 ns | 24.37 ns | 0 | new |
| `Relay.Benchmarks.Receivers.SharedMemorySpscReceiverBenchmark.Poll_Empty(PayloadSize: 1024)` | 0.63 ns | 0.02 ns | 0.65 ns | 0 | new |
| `Relay.Benchmarks.Receivers.SharedMemorySpscReceiverBenchmark.Roundtrip_PerFrame(PayloadSize: 1024)` | 41.06 ns | 0.36 ns | 41.29 ns | 0 | new |

### Relay.Benchmarks.PacketSinks.TcpSinkBenchmark — 13:02:55Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.PacketSinks.TcpSinkBenchmark.TcpSink_Enqueue_128B` | 9.83 ns | 1.43 ns | 10.95 ns | 0 | new |

### Relay.Benchmarks.PacketSinks.QueueSinkPacketThroughputBenchmarks — 13:02:47Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.PacketSinks.QueueSinkPacketThroughputBenchmarks.Push_Single(ItemCount: 100000)` | 5.07 ms | 978.19 µs | 6.03 ms | 65.07 KB | new |
| `Relay.Benchmarks.PacketSinks.QueueSinkPacketThroughputBenchmarks.Push_Single_SlowBackend(ItemCount: 100000)` | 2.62 ms | 129.08 µs | 2.74 ms | 65.07 KB | new |
| `Relay.Benchmarks.PacketSinks.QueueSinkPacketThroughputBenchmarks.Push_Single(ItemCount: 1000000)` | 15.10 ms | 911.43 µs | 15.98 ms | 65.07 KB | new |
| `Relay.Benchmarks.PacketSinks.QueueSinkPacketThroughputBenchmarks.Push_Single_SlowBackend(ItemCount: 1000000)` | 8.04 ms | 137.14 µs | 8.12 ms | 65.07 KB | new |

### Relay.Benchmarks.PacketSinks.PropagatePacketBenchmarks — 13:02:22Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.PacketSinks.PropagatePacketBenchmarks.Depth1_Healthy_Default` | 0.22 ns | 0.03 ns | 0.24 ns | 0 | new |
| `Relay.Benchmarks.PacketSinks.PropagatePacketBenchmarks.Depth1_Healthy_Propagate_NoNext` | 0.26 ns | 0.04 ns | 0.30 ns | 0 | new |
| `Relay.Benchmarks.PacketSinks.PropagatePacketBenchmarks.Depth2_Propagate_Fork` | 5.11 ns | 0.12 ns | 5.23 ns | 0 | new |
| `Relay.Benchmarks.PacketSinks.PropagatePacketBenchmarks.Depth2_Fork_Wrapped` | 4.48 ns | 0.07 ns | 4.56 ns | 0 | new |

### Relay.Benchmarks.PacketSinks.MultiPacketIsHealthyBenchmarks — 13:01:03Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.PacketSinks.MultiPacketIsHealthyBenchmarks.Multi_Packet_IsHealthy` | 0.41 ns | 0.02 ns | 0.43 ns | 0 | new |

### Relay.Benchmarks.PacketSinks.MultiPacketEnqueueBenchmarks — 13:00:46Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.PacketSinks.MultiPacketEnqueueBenchmarks.Multi_Packet_Enqueue` | 3.07 ns | 0.05 ns | 3.10 ns | 0 | new |
| `Relay.Benchmarks.PacketSinks.MultiPacketEnqueueBenchmarks.Multi2_Packet_Enqueue` | 4.19 ns | 0.11 ns | 4.29 ns | 0 | new |

### Relay.Benchmarks.PacketSinks.MpscPacketQueueSinkThroughputBenchmarks — 13:00:23Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.PacketSinks.MpscPacketQueueSinkThroughputBenchmarks.Push_Single(ItemCount: 100000)` | 7.65 ms | 1.50 ms | 8.57 ms | 64.97 KB | new |
| `Relay.Benchmarks.PacketSinks.MpscPacketQueueSinkThroughputBenchmarks.Push_Single_SlowBackend(ItemCount: 100000)` | 2.53 ms | 23.18 µs | 2.55 ms | 64.97 KB | new |
| `Relay.Benchmarks.PacketSinks.MpscPacketQueueSinkThroughputBenchmarks.Push_Single(ItemCount: 1000000)` | 16.52 ms | 222.11 µs | 16.66 ms | 64.97 KB | new |
| `Relay.Benchmarks.PacketSinks.MpscPacketQueueSinkThroughputBenchmarks.Push_Single_SlowBackend(ItemCount: 1000000)` | 7.75 ms | 152.09 µs | 7.88 ms | 64.97 KB | new |

### Relay.Benchmarks.PacketSinks.FilterPacketSinkBenchmarks — 12:59:57Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.PacketSinks.FilterPacketSinkBenchmarks.Filter_Packet_Pass` | 6.34 ns | 0.05 ns | 6.36 ns | 0 | new |
| `Relay.Benchmarks.PacketSinks.FilterPacketSinkBenchmarks.Filter_Packet_Reject` | 0.25 ns | 0.01 ns | 0.25 ns | 0 | new |

### Relay.Benchmarks.PacketSinks.FileSinkBenchmark — 12:59:19Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.PacketSinks.FileSinkBenchmark.FileSink_Enqueue_128B` | 7.02 ns | 0.04 ns | 7.05 ns | 0 | new |

### Relay.Benchmarks.PacketSinks.ChainBenchmark — 12:59:13Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.PacketSinks.ChainBenchmark.TcpSink_NoPropagation` | 13.29 ns | 0.16 ns | 13.47 ns | 0 | new |
| `Relay.Benchmarks.PacketSinks.ChainBenchmark.FanOut_2Sinks` | 13.97 ns | 0.32 ns | 14.33 ns | 0 | new |
| `Relay.Benchmarks.PacketSinks.ChainBenchmark.SerializeSink_Overhead` | 5.90 ns | 0.12 ns | 6.03 ns | 0 | new |

### Relay.Benchmarks.Internal.QueueSinkLatencyBenchmark — 12:58:42Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Internal.QueueSinkLatencyBenchmark.Measure_P999_Latency_Ns(Scenario: Default)` | 93.76 ms | 625.58 µs | 94.52 ms | 17.32 KB | new |
| `Relay.Benchmarks.Internal.QueueSinkLatencyBenchmark.Measure_P999_Latency_Ns(Scenario: Default)` | 94.98 ms | 1.79 ms | 96.72 ms | 17.32 KB | ≈ +1.3% |
| `Relay.Benchmarks.Internal.QueueSinkLatencyBenchmark.Measure_P999_Latency_Ns(Scenario: NormalPriority)` | 93.94 ms | 914.23 µs | 94.77 ms | 17.32 KB | new |
| `Relay.Benchmarks.Internal.QueueSinkLatencyBenchmark.Measure_P999_Latency_Ns(Scenario: NormalPriority)` | 96.26 ms | 1.13 ms | 97.08 ms | 17.32 KB | ≈ +2.5% |
| `Relay.Benchmarks.Internal.QueueSinkLatencyBenchmark.Measure_P999_Latency_Ns(Scenario: NormalPinned)` | 97.10 ms | 788.60 µs | 97.81 ms | 17.32 KB | new |
| `Relay.Benchmarks.Internal.QueueSinkLatencyBenchmark.Measure_P999_Latency_Ns(Scenario: NormalPinned)` | 95.15 ms | 567.65 µs | 95.50 ms | 17.32 KB | ≈ -2.0% |

### Relay.Benchmarks.Baselines.TypedSinkBaselineBenchmark — 12:58:35Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.Baselines.TypedSinkBaselineBenchmark.TcpSinkTyped_Enqueue` | 0.33 ns | 0.00 ns | 0.33 ns | 0 | new |

### Relay.Benchmarks.RingBufferBenchmarks — 12:58:28Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.RingBufferBenchmarks.TryConsume_Empty(Capacity: 64)` | 0.21 ns | 0.02 ns | 0.22 ns | 0 | new |
| `Relay.Benchmarks.RingBufferBenchmarks.RoundTrip(Capacity: 64)` | 0.64 ns | 0.02 ns | 0.66 ns | 0 | new |
| `Relay.Benchmarks.RingBufferBenchmarks.TryPublish_Full(Capacity: 64)` | 0.17 ns | 0.01 ns | 0.18 ns | 0 | new |
| `Relay.Benchmarks.RingBufferBenchmarks.RoundTrip_Batch32(Capacity: 64)` | 49.74 ns | 0.32 ns | 50.02 ns | 0 | new |
| `Relay.Benchmarks.RingBufferBenchmarks.TryConsume_Empty(Capacity: 1024)` | 0.21 ns | 0.04 ns | 0.25 ns | 0 | new |
| `Relay.Benchmarks.RingBufferBenchmarks.RoundTrip(Capacity: 1024)` | 0.96 ns | 0.01 ns | 0.97 ns | 0 | new |
| `Relay.Benchmarks.RingBufferBenchmarks.TryPublish_Full(Capacity: 1024)` | 0.18 ns | 0.01 ns | 0.19 ns | 0 | new |
| `Relay.Benchmarks.RingBufferBenchmarks.RoundTrip_Batch32(Capacity: 1024)` | 52.82 ns | 0.41 ns | 53.19 ns | 0 | new |
| `Relay.Benchmarks.RingBufferBenchmarks.TryConsume_Empty(Capacity: 65536)` | 0.05 ns | 0.01 ns | 0.06 ns | 0 | new |
| `Relay.Benchmarks.RingBufferBenchmarks.RoundTrip(Capacity: 65536)` | 2.25 ns | 0.24 ns | 2.47 ns | 0 | new |
| `Relay.Benchmarks.RingBufferBenchmarks.TryPublish_Full(Capacity: 65536)` | 0.24 ns | 0.01 ns | 0.24 ns | 0 | new |
| `Relay.Benchmarks.RingBufferBenchmarks.RoundTrip_Batch32(Capacity: 65536)` | 65.20 ns | 0.34 ns | 65.51 ns | 0 | new |

### Relay.Benchmarks.QueuePipeThroughputBenchmarks — 12:54:17Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.Push_Single(ItemCount: 100000)` | 1.97 ms | 76.36 µs | 2.02 ms | 16.92 KB | new |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.Push_Batch32(ItemCount: 100000)` | 1.81 ms | 29.61 µs | 1.84 ms | 16.92 KB | new |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.Push_Single_SlowBackend(ItemCount: 100000)` | 121.80 ms | 1.35 ms | 122.80 ms | 17.00 KB | new |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.Push_Batch32_SlowBackend(ItemCount: 100000)` | 121.73 ms | 1.91 ms | 123.55 ms | 17.00 KB | new |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.MpscPush_Single(ItemCount: 100000)` | 4.29 ms | 200.51 µs | 4.44 ms | 16.82 KB | new |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.MpscPush_Single_SlowBackend(ItemCount: 100000)` | 122.51 ms | 586.09 µs | 122.95 ms | 16.90 KB | new |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.Push_Single(ItemCount: 1000000)` | 4.33 ms | 213.52 µs | 4.53 ms | 16.92 KB | new |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.Push_Batch32(ItemCount: 1000000)` | 3.89 ms | 417.24 µs | 4.30 ms | 16.92 KB | new |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.Push_Single_SlowBackend(ItemCount: 1000000)` | 124.59 ms | 886.45 µs | 125.46 ms | 17.00 KB | new |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.Push_Batch32_SlowBackend(ItemCount: 1000000)` | 125.80 ms | 2.54 ms | 128.30 ms | 17.00 KB | new |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.MpscPush_Single(ItemCount: 1000000)` | 14.39 ms | 428.13 µs | 14.68 ms | 16.83 KB | new |
| `Relay.Benchmarks.QueuePipeThroughputBenchmarks.MpscPush_Single_SlowBackend(ItemCount: 1000000)` | 124.43 ms | 2.53 ms | 126.22 ms | 16.92 KB | new |

### Relay.Benchmarks.PropagateBenchmarks — 12:52:53Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.PropagateBenchmarks.Depth1_Healthy_Default` | 0.25 ns | 0.02 ns | 0.26 ns | 0 | new |
| `Relay.Benchmarks.PropagateBenchmarks.Depth1_Healthy_Propagate_NoNext` | 0.28 ns | 0.04 ns | 0.30 ns | 0 | new |
| `Relay.Benchmarks.PropagateBenchmarks.Depth2_Propagate_Fork` | 0.85 ns | 0.01 ns | 0.86 ns | 0 | new |
| `Relay.Benchmarks.PropagateBenchmarks.Depth2_Fork_Wrapped` | 3.44 ns | 0.01 ns | 3.45 ns | 0 | new |

### Relay.Benchmarks.MultiIsHealthyBenchmarks — 12:51:28Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.MultiIsHealthyBenchmarks.Multi_IsHealthy` | 0.43 ns | 0.03 ns | 0.46 ns | 0 | new |
| `Relay.Benchmarks.MultiIsHealthyBenchmarks.Multi2_IsHealthy` | 0.45 ns | 0.03 ns | 0.47 ns | 0 | new |

### Relay.Benchmarks.MultiEnqueueBenchmarks — 12:50:57Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.MultiEnqueueBenchmarks.Multi_Enqueue` | 3.25 ns | 0.06 ns | 3.31 ns | 0 | new |
| `Relay.Benchmarks.MultiEnqueueBenchmarks.Multi2_Enqueue` | 3.38 ns | 0.06 ns | 3.43 ns | 0 | new |

### Relay.Benchmarks.MpscSlotLayoutBenchmarks — 12:50:35Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.StrideLayout_Throughput(ProducerCount: 1, Capacity: 1024)` | 667.50 ms | 29.50 ms | 685.41 ms | 424 B | new |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.LegacySlotLayout_Throughput(ProducerCount: 1, Capacity: 1024)` | 970.12 ms | 577.30 ms | 1.540 s | 424 B | new |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.StrideLayout_Throughput(ProducerCount: 1, Capacity: 65536)` | 135.40 ms | 46.13 ms | 176.14 ms | 424 B | new |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.LegacySlotLayout_Throughput(ProducerCount: 1, Capacity: 65536)` | 175.28 ms | 14.43 ms | 185.19 ms | 424 B | new |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.StrideLayout_Throughput(ProducerCount: 2, Capacity: 1024)` | 1.556 s | 740.45 ms | 2.286 s | 424 B | new |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.LegacySlotLayout_Throughput(ProducerCount: 2, Capacity: 1024)` | 1.244 s | 351.87 ms | 1.584 s | 424 B | new |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.StrideLayout_Throughput(ProducerCount: 2, Capacity: 65536)` | 287.90 ms | 59.87 ms | 346.93 ms | 424 B | new |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.LegacySlotLayout_Throughput(ProducerCount: 2, Capacity: 65536)` | 219.51 ms | 103.52 ms | 321.00 ms | 424 B | new |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.StrideLayout_Throughput(ProducerCount: 4, Capacity: 1024)` | 1.072 s | 452.65 ms | 1.513 s | 88 B | new |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.LegacySlotLayout_Throughput(ProducerCount: 4, Capacity: 1024)` | 1.223 s | 257.42 ms | 1.460 s | 424 B | new |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.StrideLayout_Throughput(ProducerCount: 4, Capacity: 65536)` | 513.75 ms | 24.26 ms | 534.55 ms | 424 B | new |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.LegacySlotLayout_Throughput(ProducerCount: 4, Capacity: 65536)` | 339.96 ms | 42.80 ms | 379.44 ms | 424 B | new |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.StrideLayout_Throughput(ProducerCount: 8, Capacity: 1024)` | 2.045 s | 135.03 ms | 2.162 s | 424 B | new |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.LegacySlotLayout_Throughput(ProducerCount: 8, Capacity: 1024)` | 2.441 s | 487.41 ms | 2.922 s | 424 B | new |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.StrideLayout_Throughput(ProducerCount: 8, Capacity: 65536)` | 967.22 ms | 59.39 ms | 1.022 s | 424 B | new |
| `Relay.Benchmarks.MpscSlotLayoutBenchmarks.LegacySlotLayout_Throughput(ProducerCount: 8, Capacity: 65536)` | 626.65 ms | 65.47 ms | 691.25 ms | 424 B | new |

### Relay.Benchmarks.MpscContentionBenchmarks — 12:48:29Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.MpscContentionBenchmarks.Mpsc_Throughput_TotalItems(ProducerCount: 1)` | 201.42 ms | 28.64 ms | 221.91 ms | 464 B | new |
| `Relay.Benchmarks.MpscContentionBenchmarks.Mpsc_Throughput_TotalItems(ProducerCount: 2)` | 318.32 ms | 58.74 ms | 359.93 ms | 464 B | new |
| `Relay.Benchmarks.MpscContentionBenchmarks.Mpsc_Throughput_TotalItems(ProducerCount: 4)` | 302.39 ms | 89.73 ms | 385.42 ms | 464 B | new |
| `Relay.Benchmarks.MpscContentionBenchmarks.Mpsc_Throughput_TotalItems(ProducerCount: 8)` | 646.53 ms | 109.51 ms | 716.50 ms | 464 B | new |

### Relay.Benchmarks.MpscByteRingBufferBenchmarks — 12:48:15Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 64, PayloadSize: 8)` | 3.32 ns | 0.03 ns | 3.35 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 64, PayloadSize: 8)` | 7.09 ns | 0.03 ns | 7.12 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 64, PayloadSize: 8)` | 0.82 ns | 0.03 ns | 0.84 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 64, PayloadSize: 8)` | 0.25 ns | 0.01 ns | 0.26 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 64, PayloadSize: 64)` | 0.84 ns | 0.03 ns | 0.85 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 64, PayloadSize: 64)` | 1.44 ns | 0.03 ns | 1.47 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 64, PayloadSize: 64)` | 0.63 ns | 0.01 ns | 0.64 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 64, PayloadSize: 64)` | 0.21 ns | 0.01 ns | 0.21 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 64, PayloadSize: 256)` | 0.82 ns | 0.02 ns | 0.85 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 64, PayloadSize: 256)` | 1.39 ns | 0.02 ns | 1.41 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 64, PayloadSize: 256)` | 0.59 ns | 0.01 ns | 0.60 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 64, PayloadSize: 256)` | 0.23 ns | 0.02 ns | 0.24 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 64, PayloadSize: 1024)` | 0.88 ns | 0.05 ns | 0.91 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 64, PayloadSize: 1024)` | 1.38 ns | 0.06 ns | 1.44 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 64, PayloadSize: 1024)` | 0.62 ns | 0.01 ns | 0.63 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 64, PayloadSize: 1024)` | 0.23 ns | 0.04 ns | 0.27 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 1024, PayloadSize: 8)` | 3.83 ns | 0.04 ns | 3.87 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 1024, PayloadSize: 8)` | 6.83 ns | 0.02 ns | 6.84 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 1024, PayloadSize: 8)` | 0.81 ns | 0.03 ns | 0.83 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 1024, PayloadSize: 8)` | 0.22 ns | 0.03 ns | 0.24 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 1024, PayloadSize: 64)` | 3.52 ns | 0.03 ns | 3.55 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 1024, PayloadSize: 64)` | 7.28 ns | 0.07 ns | 7.35 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 1024, PayloadSize: 64)` | 0.87 ns | 0.02 ns | 0.88 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 1024, PayloadSize: 64)` | 0.20 ns | 0.01 ns | 0.22 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 1024, PayloadSize: 256)` | 5.19 ns | 0.03 ns | 5.22 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 1024, PayloadSize: 256)` | 8.43 ns | 0.15 ns | 8.53 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 1024, PayloadSize: 256)` | 0.85 ns | 0.02 ns | 0.86 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 1024, PayloadSize: 256)` | 0.23 ns | 0.03 ns | 0.26 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 1024, PayloadSize: 1024)` | 0.94 ns | 0.05 ns | 0.98 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 1024, PayloadSize: 1024)` | 1.50 ns | 0.11 ns | 1.60 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 1024, PayloadSize: 1024)` | 0.64 ns | 0.04 ns | 0.67 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 1024, PayloadSize: 1024)` | 0.23 ns | 0.02 ns | 0.25 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 65536, PayloadSize: 8)` | 3.37 ns | 0.05 ns | 3.42 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 65536, PayloadSize: 8)` | 7.15 ns | 0.03 ns | 7.18 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 65536, PayloadSize: 8)` | 0.77 ns | 0.01 ns | 0.78 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 65536, PayloadSize: 8)` | 0.20 ns | 0.01 ns | 0.21 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 65536, PayloadSize: 64)` | 3.51 ns | 0.00 ns | 3.51 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 65536, PayloadSize: 64)` | 7.31 ns | 0.20 ns | 7.51 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 65536, PayloadSize: 64)` | 0.84 ns | 0.01 ns | 0.85 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 65536, PayloadSize: 64)` | 0.18 ns | 0.02 ns | 0.19 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 65536, PayloadSize: 256)` | 6.10 ns | 0.02 ns | 6.12 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 65536, PayloadSize: 256)` | 8.93 ns | 0.17 ns | 9.09 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 65536, PayloadSize: 256)` | 0.87 ns | 0.02 ns | 0.88 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 65536, PayloadSize: 256)` | 0.24 ns | 0.01 ns | 0.25 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 65536, PayloadSize: 1024)` | 14.79 ns | 0.07 ns | 14.86 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_RoundTrip_NoContention(Capacity: 65536, PayloadSize: 1024)` | 17.80 ns | 0.08 ns | 17.86 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPublish_Full(Capacity: 65536, PayloadSize: 1024)` | 0.82 ns | 0.02 ns | 0.84 ns | 0 | new |
| `Relay.Benchmarks.MpscByteRingBufferBenchmarks.Mpsc_TryPeek_Empty(Capacity: 65536, PayloadSize: 1024)` | 0.25 ns | 0.01 ns | 0.26 ns | 0 | new |

### Relay.Benchmarks.MpscByteContentionBenchmarks — 12:35:04Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.MpscByteContentionBenchmarks.Mpsc_Byte_Throughput_TotalItems(ProducerCount: 1)` | 522.63 ms | 173.00 ms | 664.86 ms | 464 B | new |
| `Relay.Benchmarks.MpscByteContentionBenchmarks.Mpsc_Byte_Throughput_TotalItems(ProducerCount: 2)` | 796.04 ms | 239.83 ms | 969.92 ms | 464 B | new |
| `Relay.Benchmarks.MpscByteContentionBenchmarks.Mpsc_Byte_Throughput_TotalItems(ProducerCount: 4)` | 998.90 ms | 271.01 ms | 1.189 s | 464 B | new |
| `Relay.Benchmarks.MpscByteContentionBenchmarks.Mpsc_Byte_Throughput_TotalItems(ProducerCount: 8)` | 1.574 s | 426.39 ms | 1.960 s | 128 B | new |

### Relay.Benchmarks.MpscBenchmarks — 12:34:31Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.MpscBenchmarks.Spsc_TryPublish_Baseline(Capacity: 64)` | 0.96 ns | 0.01 ns | 0.97 ns | 0 | new |
| `Relay.Benchmarks.MpscBenchmarks.Mpsc_TryPublish_NoContention(Capacity: 64)` | 6.65 ns | 0.05 ns | 6.68 ns | 0 | new |
| `Relay.Benchmarks.MpscBenchmarks.Mpsc_TryPublish_Full(Capacity: 64)` | 0.21 ns | 0.03 ns | 0.23 ns | 0 | new |
| `Relay.Benchmarks.MpscBenchmarks.Mpsc_TryConsume_Empty(Capacity: 64)` | 0.24 ns | 0.04 ns | 0.27 ns | 0 | new |
| `Relay.Benchmarks.MpscBenchmarks.Spsc_TryPublish_Baseline(Capacity: 1024)` | 1.24 ns | 0.04 ns | 1.28 ns | 0 | new |
| `Relay.Benchmarks.MpscBenchmarks.Mpsc_TryPublish_NoContention(Capacity: 1024)` | 6.89 ns | 0.03 ns | 6.91 ns | 0 | new |
| `Relay.Benchmarks.MpscBenchmarks.Mpsc_TryPublish_Full(Capacity: 1024)` | 0.25 ns | 0.02 ns | 0.26 ns | 0 | new |
| `Relay.Benchmarks.MpscBenchmarks.Mpsc_TryConsume_Empty(Capacity: 1024)` | 0.25 ns | 0.02 ns | 0.27 ns | 0 | new |
| `Relay.Benchmarks.MpscBenchmarks.Spsc_TryPublish_Baseline(Capacity: 65536)` | 1.69 ns | 0.09 ns | 1.78 ns | 0 | new |
| `Relay.Benchmarks.MpscBenchmarks.Mpsc_TryPublish_NoContention(Capacity: 65536)` | 7.57 ns | 0.03 ns | 7.60 ns | 0 | new |
| `Relay.Benchmarks.MpscBenchmarks.Mpsc_TryPublish_Full(Capacity: 65536)` | 0.21 ns | 0.00 ns | 0.21 ns | 0 | new |
| `Relay.Benchmarks.MpscBenchmarks.Mpsc_TryConsume_Empty(Capacity: 65536)` | 0.25 ns | 0.02 ns | 0.27 ns | 0 | new |

### Relay.Benchmarks.FilterSinkBenchmarks — 12:30:28Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.FilterSinkBenchmarks.Filter_Pass` | 2.41 ns | 0.02 ns | 2.42 ns | 0 | new |
| `Relay.Benchmarks.FilterSinkBenchmarks.Filter_Reject` | 0.23 ns | 0.03 ns | 0.26 ns | 0 | new |

### Relay.Benchmarks.EnqueueBenchmarks — 12:29:50Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.EnqueueBenchmarks.Depth1_Healthy` | 0.22 ns | 0.04 ns | 0.25 ns | 0 | new |
| `Relay.Benchmarks.EnqueueBenchmarks.Depth2_AcceptReject` | 0.65 ns | 0.02 ns | 0.67 ns | 0 | new |
| `Relay.Benchmarks.EnqueueBenchmarks.Depth2_HeadUnhealthy` | 1.45 ns | 0.03 ns | 1.47 ns | 0 | new |
| `Relay.Benchmarks.EnqueueBenchmarks.Depth3_AllUnhealthy` | 1.74 ns | 0.03 ns | 1.76 ns | 0 | new |

### Relay.Benchmarks.ByteRingBufferBenchmarks — 12:28:29Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 64, PayloadSize: 8)` | 0.01 ns | 0.01 ns | 0.01 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 64, PayloadSize: 8)` | 3.26 ns | 0.04 ns | 3.29 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 64, PayloadSize: 8)` | 0.66 ns | 0.05 ns | 0.70 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 64, PayloadSize: 64)` | 0.03 ns | 0.01 ns | 0.04 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 64, PayloadSize: 64)` | 0.94 ns | 0.01 ns | 0.95 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 64, PayloadSize: 64)` | 0.43 ns | 0.02 ns | 0.45 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 64, PayloadSize: 256)` | 0.00 ns | 0.00 ns | 0.00 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 64, PayloadSize: 256)` | 1.00 ns | 0.04 ns | 1.03 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 64, PayloadSize: 256)` | 0.45 ns | 0.03 ns | 0.48 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 64, PayloadSize: 1024)` | 0.02 ns | 0.02 ns | 0.04 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 64, PayloadSize: 1024)` | 0.90 ns | 0.05 ns | 0.94 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 64, PayloadSize: 1024)` | 0.63 ns | 0.04 ns | 0.65 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 1024, PayloadSize: 8)` | 0.01 ns | 0.00 ns | 0.01 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 1024, PayloadSize: 8)` | 3.42 ns | 0.10 ns | 3.51 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 1024, PayloadSize: 8)` | 0.71 ns | 0.02 ns | 0.73 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 1024, PayloadSize: 64)` | 0.01 ns | 0.01 ns | 0.01 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 1024, PayloadSize: 64)` | 3.33 ns | 0.06 ns | 3.39 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 1024, PayloadSize: 64)` | 0.66 ns | 0.01 ns | 0.66 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 1024, PayloadSize: 256)` | 0.01 ns | 0.01 ns | 0.02 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 1024, PayloadSize: 256)` | 5.45 ns | 0.03 ns | 5.48 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 1024, PayloadSize: 256)` | 0.64 ns | 0.01 ns | 0.64 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 1024, PayloadSize: 1024)` | 0.02 ns | 0.02 ns | 0.04 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 1024, PayloadSize: 1024)` | 0.88 ns | 0.02 ns | 0.90 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 1024, PayloadSize: 1024)` | 0.42 ns | 0.01 ns | 0.43 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 65536, PayloadSize: 8)` | 0.02 ns | 0.00 ns | 0.02 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 65536, PayloadSize: 8)` | 3.36 ns | 0.02 ns | 3.38 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 65536, PayloadSize: 8)` | 0.66 ns | 0.02 ns | 0.68 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 65536, PayloadSize: 64)` | 0.04 ns | 0.01 ns | 0.05 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 65536, PayloadSize: 64)` | 3.70 ns | 0.02 ns | 3.72 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 65536, PayloadSize: 64)` | 0.65 ns | 0.01 ns | 0.66 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 65536, PayloadSize: 256)` | 0.00 ns | 0.01 ns | 0.01 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 65536, PayloadSize: 256)` | 5.94 ns | 0.05 ns | 5.99 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 65536, PayloadSize: 256)` | 0.64 ns | 0.00 ns | 0.64 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPeek_Empty(Capacity: 65536, PayloadSize: 1024)` | 0.04 ns | 0.03 ns | 0.07 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.RoundTrip(Capacity: 65536, PayloadSize: 1024)` | 14.60 ns | 0.25 ns | 14.76 ns | 0 | new |
| `Relay.Benchmarks.ByteRingBufferBenchmarks.TryPublish_Full(Capacity: 65536, PayloadSize: 1024)` | 0.62 ns | 0.05 ns | 0.67 ns | 0 | new |

### Relay.Benchmarks.ByteEnqueueBenchmarks — 12:16:56Z  ·  _micro · env c15f4501 · eb15567 · baseline_

| benchId | Mean | StdDev | P99 | Alloc B/op | Δ vs prior |
|---|---|---|---|---|---|
| `Relay.Benchmarks.ByteEnqueueBenchmarks.Depth1_Byte_Healthy` | 0.25 ns | 0.05 ns | 0.30 ns | 0 | new |
| `Relay.Benchmarks.ByteEnqueueBenchmarks.Depth2_Byte_AcceptReject` | 3.53 ns | 0.19 ns | 3.71 ns | 0 | new |
| `Relay.Benchmarks.ByteEnqueueBenchmarks.Depth2_Byte_HeadUnhealthy` | 1.48 ns | 0.01 ns | 1.48 ns | 0 | new |
| `Relay.Benchmarks.ByteEnqueueBenchmarks.Depth3_Byte_AllUnhealthy` | 3.10 ns | 0.04 ns | 3.14 ns | 0 | new |
| `Relay.Benchmarks.ByteEnqueueBenchmarks.Depth1_Byte_TryEnqueue_Healthy` | 0.46 ns | 0.02 ns | 0.47 ns | 0 | new |
| `Relay.Benchmarks.ByteEnqueueBenchmarks.Depth1_Byte_TryEnqueue_Reject` | 0.25 ns | 0.01 ns | 0.26 ns | 0 | new |
| `Relay.Benchmarks.ByteEnqueueBenchmarks.Depth1_Byte_Drop_NextNull_Unhealthy` | 3.85 ns | 0.02 ns | 3.87 ns | 0 | new |
| `Relay.Benchmarks.ByteEnqueueBenchmarks.Depth1_Byte_Drop_NextNull_Reject` | 3.93 ns | 0.10 ns | 4.02 ns | 0 | new |

<!-- doc-links:auto -->
## Related

- [Bench methodology](../../bench-methodology.md)
