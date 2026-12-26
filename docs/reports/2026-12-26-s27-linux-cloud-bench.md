---
title: Linux cloud benchmark reference (S27)
type: report
solution: Relay
status: implemented
created: 2026-12-26
---

# Linux cloud benchmark reference (S27)

Second reference beside the Windows history, tag `linux-cloud`, not gated.
Rules: [methodology](../bench-methodology.md). Numbers: [bench history](bench-history/bench-history.md). Plan: [S27](../superpowers/plans/2026-12-25-s27-linux-cloud-bench.md).

## Setup

| Item | Value |
|---|---|
| Measured source | `develop` 5a2871143049b9eb741fea6ac5dff1d022c4a8cc, clean clone |
| Host | KVM guest, 4 vCPU (1 thread per core), `Intel Xeon Processor @ 2.10GHz`, family 6 model 207 stepping 2, AVX-512, microcode 0x1 |
| OS | Ubuntu 24.04.5 LTS, kernel 6.18.44-fc-v5705 |
| SDK and runtime | BDN header prints `.NET SDK 10.0.116`; runtime `.NET 9.0.14 (9.0.1426.11910)`, X64 RyuJIT. Private .NET root with SDK 9.0.312 and 10.0.116; the newest one built |
| BenchmarkDotNet | 0.13.12, args `--filter "*" --exporters json` |
| Linux job | DefaultJob; `QueueSinkLatencyBenchmark` keeps its own `SimpleJob(1, 3, 5)` |
| Windows side | 35 runs of 2026-06-12, i7-12700, Windows 11 10.0.26200.8655, runtime 9.0.14, `git_sha` eb15567, `git_dirty` true |
| Windows job | ShortRun, per the message of re-seed commit 37311f3 (run files do not record the job) |

Windows source cannot be rebuilt exactly: eb15567 is not an object in this clone and the tree was dirty.
Between 37311f3 and the measured SHA, 10 files under `src/` and `Directory.Build.props` changed; `benchmarks/` did not. The Linux/Windows ratio therefore mixes CPU, OS, job and code changes.

## Rounds

Each round exceeds the 2 h background-command limit on this host, so neither is a single process.
A1: one process was killed at the limit after 19 of 35 suites; the other 16 ran in a second process into the same artifacts directory.
The killed process had completed and written every suite it contributed. The suite it was running ran again in the second process;
`ps` showed no surviving benchmark process before that start. A2: three processes (7, 12 and 16 suites), same suite split.

| Part | UTC start | UTC end | CPU steal |
|---|---|---|---|
| A1, first process | 2026-12-25T22:45:46Z | about 2026-12-26T00:45:46Z (killed) | 0.040% |
| A1 P3 | 2026-12-26T00:46:18Z | 2026-12-26T01:11:20Z | 0.087% |
| A2 P1 | 2026-12-26T01:11:26Z | 2026-12-26T02:13:30Z | 0.009% |
| A2 P2 | 2026-12-26T02:13:32Z | 2026-12-26T03:10:30Z | 0.082% |
| A2 P3 | 2026-12-26T03:10:32Z | 2026-12-26T03:29:42Z | 0.033% |

Each round: 35 suites, 215 cases, 207 measured, 8 failed (see [Not available on Linux](#not-available-on-linux)). 207 cases archived per round in 33 runs.
The Windows history holds 218 records for 215 unique names: the `QueueSinkLatencyBenchmark` run lists each of its three scenarios twice
(probably its own `SimpleJob` plus the command-line ShortRun; not verified). The tables compare the first record listed:

| Scenario | Windows compared | Windows other | B/op (both) |
|---|---|---|---|
| Default | 93.76 ms | 94.98 ms | 17736 / 17736 |
| NormalPinned | 97.10 ms | 95.15 ms | 17736 / 17736 |
| NormalPriority | 93.94 ms | 96.26 ms | 17736 / 17736 |

## Allocation (key finding)

- 151 of 207 cases allocate nothing on all three sides.
- 1 case allocates the same non-zero amount on all three sides.
- 55 cases differ. All are throughput, contention, latency or sink `Push_*` cases; no single-operation case differs.
- 13 cases differ between A1 and A2 themselves.

| Suite | Cases differing | Linux minus Windows, B/op (min to max over A1, A2) |
|---|---|---|
| QueueSinkLatencyBenchmark | 3 | +336 to +12672 |
| MpscByteContentionBenchmarks | 4 | +296 to +632 |
| MpscContentionBenchmarks | 4 | -40 to +296 |
| MpscSlotLayoutBenchmarks | 16 | +336 to +672 |
| MpscPacketQueueSinkThroughputBenchmarks | 4 | +8 to +70 |
| QueueSinkPacketThroughputBenchmarks | 4 | +8 to +55 |
| QueuePipeThroughputBenchmarks | 12 | +1 to +104 |
| MmfSinkBenchmarks | 2 | -200 to -200 |
| NamedPipeSinkBenchmarks | 2 | +874 to +2345 |
| UdpSinkBenchmarks | 2 | +40 to +43 |
| UnixSocketSinkBenchmarks | 2 | -33 to +23 |

### A 336 B step

The contention, slot-layout and latency suites run 1 operation per iteration (`TotalOperations` = 1), so nothing is amortised.
Their distinct B/op values:

| Suite | Windows | Linux A1 and A2 |
|---|---|---|
| MpscContentionBenchmarks | 464 | 424, 760 |
| MpscByteContentionBenchmarks | 128, 464 | 760 |
| MpscSlotLayoutBenchmarks | 88, 424 | 760 |
| QueueSinkLatencyBenchmark | 17736 | 18072, 30408 |

Linux minus Windows over these 27 cases and both rounds: -40 B x1, +296 B x13, +336 B x35, +632 B x2, +672 B x2, +12672 B x1.
Values 88, 424 and 760 are 336 B apart, as are 128 and 464, and 17736 and 18072; the step also appears within one platform.

### What the data proves

- **No managed allocation per item** in the ring or in sink dispatch. The contention suites drive the ring directly and move at least 1,000,000 items per op with at most 760 B;
  `QueueSinkLatencyBenchmark` enqueues 5,000,000 items per op through a sink with at most 30408 B.
- **The 336 B step is not Relay code.**
  - It exists inside the Windows history at one commit: 88 and 424, 128 and 464.
  - It moves between A1 and A2 of the same binary: `Mpsc_Throughput_TotalItems(ProducerCount: 8)` reads 760 and 424.
  - `LegacySlotLayout_Throughput` runs a ring that lives in the benchmark project and shows the same 424 to 760 as `StrideLayout_Throughput`, which runs the Relay ring.
- **Between Linux rounds, the `*_SlowBackend` cases of `QueuePipeThroughputBenchmarks` follow the duration of the op, not the item count.** `Push_Single_SlowBackend(ItemCount: 100000)`
  reads 17451 B at 94 ms and 17512 B at 140 ms; the 1,000,000-item case reads the same two values at 99 ms and 142 ms.
- **The source changes since the Windows runs do not add managed allocation**, as far as the diff from 37311f3 shows: native buffers, their counters and comments.

The base of about 17 KB in `QueuePipeThroughputBenchmarks` and `QueueSinkLatencyBenchmark` is construction inside the op by design: a pinned consume buffer
(`GC.AllocateArray`, 256 items of 64 B) and the consumer thread.
The two packet queue suites have their own base of about 66.5 KB, not broken down here.

### What it does not prove

- Which object takes 336 B. A fixed cost per iteration of the harness or runtime fits the pattern; it was not traced.
- Why 16 of the 54 differences are 40 B short of a multiple of 336 B: the Linux base of the two contention suites is 40 B lower, not traced.
- Why the queue sinks read higher on Linux than on Windows. Duration does not explain it: `Push_Single_SlowBackend(ItemCount: 100000)` reads 17408 B at 122 ms on Windows and 17451 B at 94 ms on Linux.
- The extra 12,336 B of `QueueSinkLatencyBenchmark` `NormalPinned` in A2 (30408 against 18072 in A1).
- The growth in `NamedPipeSinkBenchmarks`. Its server loop is asynchronous and runs in the measured process, a likely source, not traced.
- Anything about native allocation, which `MemoryDiagnoser` does not see.
- Exact source equality with the Windows runs: eb15567 is not available and its tree was dirty.

## Reading

- Median A/A spread: 3.89% over 207 cases; 2.92% single-operation (145), 8.31% threaded (62).
- 58 cases exceed 10% between A1 and A2. Single cases move far too: `EnqueueBenchmarks.Depth2_AcceptReject` 1.115 and 2.868 ns, `MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 1024, PayloadSize: 64)` 5.644 and 14.101 ns. A delta on this host needs both rounds.
- Linux/Windows ratio, 120 cases with both means at least 1 ns: median 1.52x (min 0.34x, max 12.16x). Single-operation only (59): median 1.59x.
- Highest single-operation ratios: `Sinks.RotatingFileSinkBenchmarks.ShouldRotate_HotPath` 4.12x, `ByteEnqueueBenchmarks.Depth2_Byte_HeadUnhealthy` 2.92x, `MpscByteRingBufferBenchmarks.Spsc_RoundTrip(Capacity: 1024, PayloadSize: 64)` 2.80x.
- Lowest: `Receivers.UdpReceiverBenchmark.Poll_Empty` 0.35x, `Receivers.UdpReceiverBenchmark.Roundtrip_PerFrame` 0.42x, `PacketSinks.FilterPacketSinkBenchmarks.Filter_Packet_Pass` 0.51x.
- 87 cases have a mean under 1 ns on at least one side: no ratio; they are at the resolution of the measurement.
- Threaded cases are **indicative only** on 4 vCPU. They are marked `(i)` below: the method drives threads or enqueues into a sink with a started consumer thread.

## Results

A/A spread is the absolute difference of A1 and A2, with its share of their mean. Ratio is the Linux mean over the Windows mean.
Alloc is B/op, Windows / Linux A1 / Linux A2. `(i)` marks indicative cases.

### Baselines.TypedSinkBaselineBenchmark

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| TcpSinkTyped_Enqueue (i) | 0.330 ns (2026-06-12, eb15567) | 0.729 ns | 0.942 ns | 0.213 ns (25%) | n/a | 0 / 0 / 0 |

### ByteEnqueueBenchmarks

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| Depth1_Byte_Drop_NextNull_Reject | 3.926 ns (2026-06-12, eb15567) | 6.250 ns | 6.466 ns | 0.216 ns (3%) | 1.62x | 0 / 0 / 0 |
| Depth1_Byte_Drop_NextNull_Unhealthy | 3.848 ns (2026-06-12, eb15567) | 6.239 ns | 6.232 ns | 0.008 ns (0%) | 1.62x | 0 / 0 / 0 |
| Depth1_Byte_Healthy | 0.247 ns (2026-06-12, eb15567) | 0.377 ns | 0.343 ns | 0.034 ns (9%) | n/a | 0 / 0 / 0 |
| Depth1_Byte_TryEnqueue_Healthy | 0.457 ns (2026-06-12, eb15567) | 0.715 ns | 0.810 ns | 0.095 ns (12%) | n/a | 0 / 0 / 0 |
| Depth1_Byte_TryEnqueue_Reject | 0.250 ns (2026-06-12, eb15567) | 0.365 ns | 0.326 ns | 0.039 ns (11%) | n/a | 0 / 0 / 0 |
| Depth2_Byte_AcceptReject | 3.535 ns (2026-06-12, eb15567) | 6.340 ns | 3.199 ns | 3.141 ns (66%) | 1.35x | 0 / 0 / 0 |
| Depth2_Byte_HeadUnhealthy | 1.475 ns (2026-06-12, eb15567) | 4.240 ns | 4.365 ns | 0.125 ns (3%) | 2.92x | 0 / 0 / 0 |
| Depth3_Byte_AllUnhealthy | 3.100 ns (2026-06-12, eb15567) | 4.977 ns | 4.980 ns | 0.003 ns (0%) | 1.61x | 0 / 0 / 0 |

### ByteRingBufferBenchmarks

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| RoundTrip(Capacity: 64, PayloadSize: 8) | 3.255 ns (2026-06-12, eb15567) | 5.082 ns | 5.290 ns | 0.208 ns (4%) | 1.59x | 0 / 0 / 0 |
| RoundTrip(Capacity: 64, PayloadSize: 64) | 0.942 ns (2026-06-12, eb15567) | 1.115 ns | 1.088 ns | 0.027 ns (2%) | n/a | 0 / 0 / 0 |
| RoundTrip(Capacity: 64, PayloadSize: 256) | 1.004 ns (2026-06-12, eb15567) | 1.079 ns | 1.088 ns | 0.009 ns (1%) | 1.08x | 0 / 0 / 0 |
| RoundTrip(Capacity: 64, PayloadSize: 1024) | 0.897 ns (2026-06-12, eb15567) | 1.080 ns | 1.091 ns | 0.011 ns (1%) | n/a | 0 / 0 / 0 |
| RoundTrip(Capacity: 1024, PayloadSize: 8) | 3.415 ns (2026-06-12, eb15567) | 5.021 ns | 5.041 ns | 0.020 ns (0%) | 1.47x | 0 / 0 / 0 |
| RoundTrip(Capacity: 1024, PayloadSize: 64) | 3.332 ns (2026-06-12, eb15567) | 5.484 ns | 5.468 ns | 0.016 ns (0%) | 1.64x | 0 / 0 / 0 |
| RoundTrip(Capacity: 1024, PayloadSize: 256) | 5.449 ns (2026-06-12, eb15567) | 8.360 ns | 8.349 ns | 0.010 ns (0%) | 1.53x | 0 / 0 / 0 |
| RoundTrip(Capacity: 1024, PayloadSize: 1024) | 0.878 ns (2026-06-12, eb15567) | 1.147 ns | 1.110 ns | 0.037 ns (3%) | n/a | 0 / 0 / 0 |
| RoundTrip(Capacity: 65536, PayloadSize: 8) | 3.356 ns (2026-06-12, eb15567) | 4.847 ns | 4.853 ns | 0.007 ns (0%) | 1.45x | 0 / 0 / 0 |
| RoundTrip(Capacity: 65536, PayloadSize: 64) | 3.698 ns (2026-06-12, eb15567) | 5.538 ns | 5.747 ns | 0.209 ns (4%) | 1.53x | 0 / 0 / 0 |
| RoundTrip(Capacity: 65536, PayloadSize: 256) | 5.944 ns (2026-06-12, eb15567) | 9.653 ns | 9.192 ns | 0.461 ns (5%) | 1.59x | 0 / 0 / 0 |
| RoundTrip(Capacity: 65536, PayloadSize: 1024) | 14.60 ns (2026-06-12, eb15567) | 25.10 ns | 25.17 ns | 0.071 ns (0%) | 1.72x | 0 / 0 / 0 |
| TryPeek_Empty(Capacity: 64, PayloadSize: 8) | 0.011 ns (2026-06-12, eb15567) | 0.116 ns | 0.396 ns | 0.279 ns (109%) | n/a | 0 / 0 / 0 |
| TryPeek_Empty(Capacity: 64, PayloadSize: 64) | 0.030 ns (2026-06-12, eb15567) | 0.343 ns | 0.368 ns | 0.025 ns (7%) | n/a | 0 / 0 / 0 |
| TryPeek_Empty(Capacity: 64, PayloadSize: 256) | 0.000 ns (2026-06-12, eb15567) | 0.354 ns | 0.353 ns | 0.001 ns (0%) | n/a | 0 / 0 / 0 |
| TryPeek_Empty(Capacity: 64, PayloadSize: 1024) | 0.018 ns (2026-06-12, eb15567) | 0.355 ns | 0.351 ns | 0.005 ns (1%) | n/a | 0 / 0 / 0 |
| TryPeek_Empty(Capacity: 1024, PayloadSize: 8) | 0.009 ns (2026-06-12, eb15567) | 0.359 ns | 0.349 ns | 0.010 ns (3%) | n/a | 0 / 0 / 0 |
| TryPeek_Empty(Capacity: 1024, PayloadSize: 64) | 0.006 ns (2026-06-12, eb15567) | 0.348 ns | 0.357 ns | 0.009 ns (2%) | n/a | 0 / 0 / 0 |
| TryPeek_Empty(Capacity: 1024, PayloadSize: 256) | 0.008 ns (2026-06-12, eb15567) | 0.342 ns | 0.348 ns | 0.005 ns (2%) | n/a | 0 / 0 / 0 |
| TryPeek_Empty(Capacity: 1024, PayloadSize: 1024) | 0.019 ns (2026-06-12, eb15567) | 0.350 ns | 0.350 ns | 0.000 ns (0%) | n/a | 0 / 0 / 0 |
| TryPeek_Empty(Capacity: 65536, PayloadSize: 8) | 0.019 ns (2026-06-12, eb15567) | 0.350 ns | 0.377 ns | 0.028 ns (8%) | n/a | 0 / 0 / 0 |
| TryPeek_Empty(Capacity: 65536, PayloadSize: 64) | 0.037 ns (2026-06-12, eb15567) | 0.354 ns | 0.326 ns | 0.028 ns (8%) | n/a | 0 / 0 / 0 |
| TryPeek_Empty(Capacity: 65536, PayloadSize: 256) | 0.004 ns (2026-06-12, eb15567) | 0.340 ns | 0.349 ns | 0.009 ns (3%) | n/a | 0 / 0 / 0 |
| TryPeek_Empty(Capacity: 65536, PayloadSize: 1024) | 0.040 ns (2026-06-12, eb15567) | 0.335 ns | 0.351 ns | 0.016 ns (5%) | n/a | 0 / 0 / 0 |
| TryPublish_Full(Capacity: 64, PayloadSize: 8) | 0.655 ns (2026-06-12, eb15567) | 1.396 ns | 1.513 ns | 0.118 ns (8%) | n/a | 0 / 0 / 0 |
| TryPublish_Full(Capacity: 64, PayloadSize: 64) | 0.428 ns (2026-06-12, eb15567) | 1.037 ns | 1.087 ns | 0.049 ns (5%) | n/a | 0 / 0 / 0 |
| TryPublish_Full(Capacity: 64, PayloadSize: 256) | 0.450 ns (2026-06-12, eb15567) | 1.057 ns | 1.047 ns | 0.010 ns (1%) | n/a | 0 / 0 / 0 |
| TryPublish_Full(Capacity: 64, PayloadSize: 1024) | 0.632 ns (2026-06-12, eb15567) | 1.034 ns | 1.058 ns | 0.024 ns (2%) | n/a | 0 / 0 / 0 |
| TryPublish_Full(Capacity: 1024, PayloadSize: 8) | 0.712 ns (2026-06-12, eb15567) | 1.403 ns | 1.415 ns | 0.013 ns (1%) | n/a | 0 / 0 / 0 |
| TryPublish_Full(Capacity: 1024, PayloadSize: 64) | 0.655 ns (2026-06-12, eb15567) | 1.389 ns | 1.444 ns | 0.055 ns (4%) | n/a | 0 / 0 / 0 |
| TryPublish_Full(Capacity: 1024, PayloadSize: 256) | 0.639 ns (2026-06-12, eb15567) | 1.394 ns | 1.415 ns | 0.021 ns (1%) | n/a | 0 / 0 / 0 |
| TryPublish_Full(Capacity: 1024, PayloadSize: 1024) | 0.423 ns (2026-06-12, eb15567) | 1.100 ns | 1.094 ns | 0.006 ns (1%) | n/a | 0 / 0 / 0 |
| TryPublish_Full(Capacity: 65536, PayloadSize: 8) | 0.663 ns (2026-06-12, eb15567) | 1.393 ns | 1.393 ns | 0.000 ns (0%) | n/a | 0 / 0 / 0 |
| TryPublish_Full(Capacity: 65536, PayloadSize: 64) | 0.653 ns (2026-06-12, eb15567) | 1.410 ns | 1.409 ns | 0.001 ns (0%) | n/a | 0 / 0 / 0 |
| TryPublish_Full(Capacity: 65536, PayloadSize: 256) | 0.637 ns (2026-06-12, eb15567) | 1.415 ns | 1.399 ns | 0.015 ns (1%) | n/a | 0 / 0 / 0 |
| TryPublish_Full(Capacity: 65536, PayloadSize: 1024) | 0.622 ns (2026-06-12, eb15567) | 1.392 ns | 1.399 ns | 0.007 ns (1%) | n/a | 0 / 0 / 0 |

### EnqueueBenchmarks

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| Depth1_Healthy | 0.223 ns (2026-06-12, eb15567) | 0.000 ns | 0.017 ns | 0.017 ns (200%) | n/a | 0 / 0 / 0 |
| Depth2_AcceptReject | 0.654 ns (2026-06-12, eb15567) | 1.115 ns | 2.868 ns | 1.752 ns (88%) | n/a | 0 / 0 / 0 |
| Depth2_HeadUnhealthy | 1.447 ns (2026-06-12, eb15567) | 1.114 ns | 1.114 ns | 0.000 ns (0%) | 0.77x | 0 / 0 / 0 |
| Depth3_AllUnhealthy | 1.740 ns (2026-06-12, eb15567) | 3.141 ns | 3.118 ns | 0.022 ns (1%) | 1.80x | 0 / 0 / 0 |

### FilterSinkBenchmarks

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| Filter_Pass | 2.410 ns (2026-06-12, eb15567) | 4.610 ns | 3.865 ns | 0.745 ns (18%) | 1.76x | 0 / 0 / 0 |
| Filter_Reject | 0.232 ns (2026-06-12, eb15567) | 0.734 ns | 0.722 ns | 0.011 ns (2%) | n/a | 0 / 0 / 0 |

### Internal.QueueSinkLatencyBenchmark

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| Measure_P999_Latency_Ns(Scenario: Default) (i) | 93.76 ms (2026-06-12, eb15567) | 201.4 ms | 203.1 ms | 1.680 ms (1%) | 2.16x | 17736 / 18072 / 18072 |
| Measure_P999_Latency_Ns(Scenario: NormalPinned) (i) | 97.10 ms (2026-06-12, eb15567) | 204.0 ms | 204.9 ms | 843.9 us (0%) | 2.11x | 17736 / 18072 / 30408 |
| Measure_P999_Latency_Ns(Scenario: NormalPriority) (i) | 93.94 ms (2026-06-12, eb15567) | 203.9 ms | 202.0 ms | 1.918 ms (1%) | 2.16x | 17736 / 18072 / 18072 |

### MpscBenchmarks

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| Mpsc_TryConsume_Empty(Capacity: 64) | 0.236 ns (2026-06-12, eb15567) | 0.354 ns | 0.349 ns | 0.005 ns (1%) | n/a | 0 / 0 / 0 |
| Mpsc_TryConsume_Empty(Capacity: 1024) | 0.253 ns (2026-06-12, eb15567) | 0.355 ns | 0.356 ns | 0.001 ns (0%) | n/a | 0 / 0 / 0 |
| Mpsc_TryConsume_Empty(Capacity: 65536) | 0.252 ns (2026-06-12, eb15567) | 0.005 ns | 0.001 ns | 0.004 ns (125%) | n/a | 0 / 0 / 0 |
| Mpsc_TryPublish_Full(Capacity: 64) | 0.209 ns (2026-06-12, eb15567) | 0.357 ns | 0.353 ns | 0.004 ns (1%) | n/a | 0 / 0 / 0 |
| Mpsc_TryPublish_Full(Capacity: 1024) | 0.250 ns (2026-06-12, eb15567) | 0.380 ns | 0.352 ns | 0.028 ns (8%) | n/a | 0 / 0 / 0 |
| Mpsc_TryPublish_Full(Capacity: 65536) | 0.205 ns (2026-06-12, eb15567) | 0.349 ns | 0.351 ns | 0.002 ns (1%) | n/a | 0 / 0 / 0 |
| Mpsc_TryPublish_NoContention(Capacity: 64) | 6.650 ns (2026-06-12, eb15567) | 10.26 ns | 11.48 ns | 1.214 ns (11%) | 1.63x | 0 / 0 / 0 |
| Mpsc_TryPublish_NoContention(Capacity: 1024) | 6.890 ns (2026-06-12, eb15567) | 11.01 ns | 11.12 ns | 0.107 ns (1%) | 1.61x | 0 / 0 / 0 |
| Mpsc_TryPublish_NoContention(Capacity: 65536) | 7.567 ns (2026-06-12, eb15567) | 11.48 ns | 11.69 ns | 0.211 ns (2%) | 1.53x | 0 / 0 / 0 |
| Spsc_TryPublish_Baseline(Capacity: 64) | 0.964 ns (2026-06-12, eb15567) | 2.786 ns | 1.309 ns | 1.477 ns (72%) | n/a | 0 / 0 / 0 |
| Spsc_TryPublish_Baseline(Capacity: 1024) | 1.242 ns (2026-06-12, eb15567) | 1.569 ns | 1.740 ns | 0.170 ns (10%) | 1.33x | 0 / 0 / 0 |
| Spsc_TryPublish_Baseline(Capacity: 65536) | 1.687 ns (2026-06-12, eb15567) | 1.856 ns | 1.859 ns | 0.003 ns (0%) | 1.10x | 0 / 0 / 0 |

### MpscByteContentionBenchmarks

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| Mpsc_Byte_Throughput_TotalItems(ProducerCount: 1) (i) | 522.6 ms (2026-06-12, eb15567) | 477.6 ms | 459.3 ms | 18.23 ms (4%) | 0.90x | 464 / 760 / 760 |
| Mpsc_Byte_Throughput_TotalItems(ProducerCount: 2) (i) | 796.0 ms (2026-06-12, eb15567) | 929.1 ms | 941.1 ms | 12.07 ms (1%) | 1.17x | 464 / 760 / 760 |
| Mpsc_Byte_Throughput_TotalItems(ProducerCount: 4) (i) | 998.9 ms (2026-06-12, eb15567) | 898.8 ms | 913.4 ms | 14.55 ms (2%) | 0.91x | 464 / 760 / 760 |
| Mpsc_Byte_Throughput_TotalItems(ProducerCount: 8) (i) | 1.574 s (2026-06-12, eb15567) | 1.037 s | 1.111 s | 73.22 ms (7%) | 0.68x | 128 / 760 / 760 |

### MpscByteRingBufferBenchmarks

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| Mpsc_RoundTrip_NoContention(Capacity: 64, PayloadSize: 8) | 7.091 ns (2026-06-12, eb15567) | 11.65 ns | 11.68 ns | 0.026 ns (0%) | 1.65x | 0 / 0 / 0 |
| Mpsc_RoundTrip_NoContention(Capacity: 64, PayloadSize: 64) | 1.443 ns (2026-06-12, eb15567) | 2.380 ns | 2.406 ns | 0.026 ns (1%) | 1.66x | 0 / 0 / 0 |
| Mpsc_RoundTrip_NoContention(Capacity: 64, PayloadSize: 256) | 1.390 ns (2026-06-12, eb15567) | 3.215 ns | 2.416 ns | 0.799 ns (28%) | 2.03x | 0 / 0 / 0 |
| Mpsc_RoundTrip_NoContention(Capacity: 64, PayloadSize: 1024) | 1.385 ns (2026-06-12, eb15567) | 2.435 ns | 2.394 ns | 0.042 ns (2%) | 1.74x | 0 / 0 / 0 |
| Mpsc_RoundTrip_NoContention(Capacity: 1024, PayloadSize: 8) | 6.827 ns (2026-06-12, eb15567) | 11.29 ns | 11.57 ns | 0.274 ns (2%) | 1.67x | 0 / 0 / 0 |
| Mpsc_RoundTrip_NoContention(Capacity: 1024, PayloadSize: 64) | 7.283 ns (2026-06-12, eb15567) | 11.62 ns | 11.60 ns | 0.017 ns (0%) | 1.59x | 0 / 0 / 0 |
| Mpsc_RoundTrip_NoContention(Capacity: 1024, PayloadSize: 256) | 8.426 ns (2026-06-12, eb15567) | 13.12 ns | 13.72 ns | 0.597 ns (4%) | 1.59x | 0 / 0 / 0 |
| Mpsc_RoundTrip_NoContention(Capacity: 1024, PayloadSize: 1024) | 1.497 ns (2026-06-12, eb15567) | 2.375 ns | 2.383 ns | 0.009 ns (0%) | 1.59x | 0 / 0 / 0 |
| Mpsc_RoundTrip_NoContention(Capacity: 65536, PayloadSize: 8) | 7.150 ns (2026-06-12, eb15567) | 11.08 ns | 11.35 ns | 0.265 ns (2%) | 1.57x | 0 / 0 / 0 |
| Mpsc_RoundTrip_NoContention(Capacity: 65536, PayloadSize: 64) | 7.313 ns (2026-06-12, eb15567) | 12.10 ns | 12.25 ns | 0.152 ns (1%) | 1.67x | 0 / 0 / 0 |
| Mpsc_RoundTrip_NoContention(Capacity: 65536, PayloadSize: 256) | 8.926 ns (2026-06-12, eb15567) | 13.67 ns | 14.27 ns | 0.597 ns (4%) | 1.56x | 0 / 0 / 0 |
| Mpsc_RoundTrip_NoContention(Capacity: 65536, PayloadSize: 1024) | 17.80 ns (2026-06-12, eb15567) | 33.74 ns | 32.98 ns | 0.762 ns (2%) | 1.87x | 0 / 0 / 0 |
| Mpsc_TryPeek_Empty(Capacity: 64, PayloadSize: 8) | 0.247 ns (2026-06-12, eb15567) | 0.354 ns | 0.351 ns | 0.003 ns (1%) | n/a | 0 / 0 / 0 |
| Mpsc_TryPeek_Empty(Capacity: 64, PayloadSize: 64) | 0.207 ns (2026-06-12, eb15567) | 0.350 ns | 0.353 ns | 0.003 ns (1%) | n/a | 0 / 0 / 0 |
| Mpsc_TryPeek_Empty(Capacity: 64, PayloadSize: 256) | 0.234 ns (2026-06-12, eb15567) | 0.365 ns | 0.320 ns | 0.045 ns (13%) | n/a | 0 / 0 / 0 |
| Mpsc_TryPeek_Empty(Capacity: 64, PayloadSize: 1024) | 0.233 ns (2026-06-12, eb15567) | 0.334 ns | 0.357 ns | 0.022 ns (7%) | n/a | 0 / 0 / 0 |
| Mpsc_TryPeek_Empty(Capacity: 1024, PayloadSize: 8) | 0.217 ns (2026-06-12, eb15567) | 0.369 ns | 0.354 ns | 0.015 ns (4%) | n/a | 0 / 0 / 0 |
| Mpsc_TryPeek_Empty(Capacity: 1024, PayloadSize: 64) | 0.203 ns (2026-06-12, eb15567) | 0.328 ns | 0.358 ns | 0.030 ns (9%) | n/a | 0 / 0 / 0 |
| Mpsc_TryPeek_Empty(Capacity: 1024, PayloadSize: 256) | 0.233 ns (2026-06-12, eb15567) | 0.331 ns | 0.352 ns | 0.022 ns (6%) | n/a | 0 / 0 / 0 |
| Mpsc_TryPeek_Empty(Capacity: 1024, PayloadSize: 1024) | 0.232 ns (2026-06-12, eb15567) | 0.352 ns | 0.360 ns | 0.008 ns (2%) | n/a | 0 / 0 / 0 |
| Mpsc_TryPeek_Empty(Capacity: 65536, PayloadSize: 8) | 0.203 ns (2026-06-12, eb15567) | 0.380 ns | 0.373 ns | 0.008 ns (2%) | n/a | 0 / 0 / 0 |
| Mpsc_TryPeek_Empty(Capacity: 65536, PayloadSize: 64) | 0.178 ns (2026-06-12, eb15567) | 0.355 ns | 0.350 ns | 0.005 ns (1%) | n/a | 0 / 0 / 0 |
| Mpsc_TryPeek_Empty(Capacity: 65536, PayloadSize: 256) | 0.241 ns (2026-06-12, eb15567) | 0.374 ns | 0.342 ns | 0.032 ns (9%) | n/a | 0 / 0 / 0 |
| Mpsc_TryPeek_Empty(Capacity: 65536, PayloadSize: 1024) | 0.252 ns (2026-06-12, eb15567) | 0.339 ns | 0.352 ns | 0.013 ns (4%) | n/a | 0 / 0 / 0 |
| Mpsc_TryPublish_Full(Capacity: 64, PayloadSize: 8) | 0.818 ns (2026-06-12, eb15567) | 1.163 ns | 1.190 ns | 0.027 ns (2%) | n/a | 0 / 0 / 0 |
| Mpsc_TryPublish_Full(Capacity: 64, PayloadSize: 64) | 0.628 ns (2026-06-12, eb15567) | 1.055 ns | 1.049 ns | 0.006 ns (1%) | n/a | 0 / 0 / 0 |
| Mpsc_TryPublish_Full(Capacity: 64, PayloadSize: 256) | 0.588 ns (2026-06-12, eb15567) | 1.055 ns | 1.057 ns | 0.002 ns (0%) | n/a | 0 / 0 / 0 |
| Mpsc_TryPublish_Full(Capacity: 64, PayloadSize: 1024) | 0.618 ns (2026-06-12, eb15567) | 1.058 ns | 1.060 ns | 0.002 ns (0%) | n/a | 0 / 0 / 0 |
| Mpsc_TryPublish_Full(Capacity: 1024, PayloadSize: 8) | 0.806 ns (2026-06-12, eb15567) | 1.283 ns | 1.188 ns | 0.094 ns (8%) | n/a | 0 / 0 / 0 |
| Mpsc_TryPublish_Full(Capacity: 1024, PayloadSize: 64) | 0.870 ns (2026-06-12, eb15567) | 1.123 ns | 1.222 ns | 0.100 ns (8%) | n/a | 0 / 0 / 0 |
| Mpsc_TryPublish_Full(Capacity: 1024, PayloadSize: 256) | 0.845 ns (2026-06-12, eb15567) | 1.212 ns | 1.174 ns | 0.038 ns (3%) | n/a | 0 / 0 / 0 |
| Mpsc_TryPublish_Full(Capacity: 1024, PayloadSize: 1024) | 0.645 ns (2026-06-12, eb15567) | 1.037 ns | 1.056 ns | 0.019 ns (2%) | n/a | 0 / 0 / 0 |
| Mpsc_TryPublish_Full(Capacity: 65536, PayloadSize: 8) | 0.767 ns (2026-06-12, eb15567) | 1.499 ns | 1.567 ns | 0.068 ns (4%) | n/a | 0 / 0 / 0 |
| Mpsc_TryPublish_Full(Capacity: 65536, PayloadSize: 64) | 0.844 ns (2026-06-12, eb15567) | 1.591 ns | 1.553 ns | 0.038 ns (2%) | n/a | 0 / 0 / 0 |
| Mpsc_TryPublish_Full(Capacity: 65536, PayloadSize: 256) | 0.868 ns (2026-06-12, eb15567) | 1.155 ns | 1.224 ns | 0.069 ns (6%) | n/a | 0 / 0 / 0 |
| Mpsc_TryPublish_Full(Capacity: 65536, PayloadSize: 1024) | 0.825 ns (2026-06-12, eb15567) | 1.243 ns | 1.226 ns | 0.017 ns (1%) | n/a | 0 / 0 / 0 |
| Spsc_RoundTrip(Capacity: 64, PayloadSize: 8) | 3.319 ns (2026-06-12, eb15567) | 5.060 ns | 5.099 ns | 0.039 ns (1%) | 1.53x | 0 / 0 / 0 |
| Spsc_RoundTrip(Capacity: 64, PayloadSize: 64) | 0.837 ns (2026-06-12, eb15567) | 1.125 ns | 1.127 ns | 0.002 ns (0%) | n/a | 0 / 0 / 0 |
| Spsc_RoundTrip(Capacity: 64, PayloadSize: 256) | 0.825 ns (2026-06-12, eb15567) | 0.859 ns | 1.117 ns | 0.257 ns (26%) | n/a | 0 / 0 / 0 |
| Spsc_RoundTrip(Capacity: 64, PayloadSize: 1024) | 0.881 ns (2026-06-12, eb15567) | 1.132 ns | 1.133 ns | 0.001 ns (0%) | n/a | 0 / 0 / 0 |
| Spsc_RoundTrip(Capacity: 1024, PayloadSize: 8) | 3.833 ns (2026-06-12, eb15567) | 4.992 ns | 5.091 ns | 0.098 ns (2%) | 1.32x | 0 / 0 / 0 |
| Spsc_RoundTrip(Capacity: 1024, PayloadSize: 64) | 3.524 ns (2026-06-12, eb15567) | 5.644 ns | 14.10 ns | 8.457 ns (86%) | 2.80x | 0 / 0 / 0 |
| Spsc_RoundTrip(Capacity: 1024, PayloadSize: 256) | 5.191 ns (2026-06-12, eb15567) | 7.373 ns | 7.384 ns | 0.011 ns (0%) | 1.42x | 0 / 0 / 0 |
| Spsc_RoundTrip(Capacity: 1024, PayloadSize: 1024) | 0.944 ns (2026-06-12, eb15567) | 1.149 ns | 1.169 ns | 0.020 ns (2%) | n/a | 0 / 0 / 0 |
| Spsc_RoundTrip(Capacity: 65536, PayloadSize: 8) | 3.372 ns (2026-06-12, eb15567) | 4.754 ns | 4.921 ns | 0.167 ns (3%) | 1.43x | 0 / 0 / 0 |
| Spsc_RoundTrip(Capacity: 65536, PayloadSize: 64) | 3.506 ns (2026-06-12, eb15567) | 5.811 ns | 5.917 ns | 0.106 ns (2%) | 1.67x | 0 / 0 / 0 |
| Spsc_RoundTrip(Capacity: 65536, PayloadSize: 256) | 6.105 ns (2026-06-12, eb15567) | 9.487 ns | 9.381 ns | 0.105 ns (1%) | 1.55x | 0 / 0 / 0 |
| Spsc_RoundTrip(Capacity: 65536, PayloadSize: 1024) | 14.79 ns (2026-06-12, eb15567) | 25.06 ns | 25.03 ns | 0.026 ns (0%) | 1.69x | 0 / 0 / 0 |

### MpscContentionBenchmarks

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| Mpsc_Throughput_TotalItems(ProducerCount: 1) (i) | 201.4 ms (2026-06-12, eb15567) | 66.37 ms | 73.49 ms | 7.116 ms (10%) | 0.35x | 464 / 760 / 760 |
| Mpsc_Throughput_TotalItems(ProducerCount: 2) (i) | 318.3 ms (2026-06-12, eb15567) | 176.7 ms | 236.3 ms | 59.62 ms (29%) | 0.65x | 464 / 760 / 760 |
| Mpsc_Throughput_TotalItems(ProducerCount: 4) (i) | 302.4 ms (2026-06-12, eb15567) | 525.6 ms | 638.0 ms | 112.3 ms (19%) | 1.92x | 464 / 760 / 760 |
| Mpsc_Throughput_TotalItems(ProducerCount: 8) (i) | 646.5 ms (2026-06-12, eb15567) | 1.423 s | 1.629 s | 206.1 ms (14%) | 2.36x | 464 / 760 / 424 |

### MpscSlotLayoutBenchmarks

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| LegacySlotLayout_Throughput(ProducerCount: 1, Capacity: 1024) (i) | 970.1 ms (2026-06-12, eb15567) | 779.8 ms | 793.9 ms | 14.05 ms (2%) | 0.81x | 424 / 760 / 760 |
| LegacySlotLayout_Throughput(ProducerCount: 1, Capacity: 65536) (i) | 175.3 ms (2026-06-12, eb15567) | 61.39 ms | 59.12 ms | 2.277 ms (4%) | 0.34x | 424 / 760 / 760 |
| LegacySlotLayout_Throughput(ProducerCount: 2, Capacity: 1024) (i) | 1.244 s (2026-06-12, eb15567) | 1.466 s | 1.195 s | 271.2 ms (20%) | 1.07x | 424 / 760 / 760 |
| LegacySlotLayout_Throughput(ProducerCount: 2, Capacity: 65536) (i) | 219.5 ms (2026-06-12, eb15567) | 206.9 ms | 220.7 ms | 13.82 ms (6%) | 0.97x | 424 / 760 / 760 |
| LegacySlotLayout_Throughput(ProducerCount: 4, Capacity: 1024) (i) | 1.223 s (2026-06-12, eb15567) | 1.696 s | 1.518 s | 178.3 ms (11%) | 1.31x | 424 / 760 / 760 |
| LegacySlotLayout_Throughput(ProducerCount: 4, Capacity: 65536) (i) | 340.0 ms (2026-06-12, eb15567) | 581.9 ms | 621.8 ms | 39.93 ms (7%) | 1.77x | 424 / 760 / 760 |
| LegacySlotLayout_Throughput(ProducerCount: 8, Capacity: 1024) (i) | 2.441 s (2026-06-12, eb15567) | 2.291 s | 2.345 s | 54.18 ms (2%) | 0.95x | 424 / 760 / 760 |
| LegacySlotLayout_Throughput(ProducerCount: 8, Capacity: 65536) (i) | 626.7 ms (2026-06-12, eb15567) | 1.465 s | 1.416 s | 49.02 ms (3%) | 2.30x | 424 / 760 / 760 |
| StrideLayout_Throughput(ProducerCount: 1, Capacity: 1024) (i) | 667.5 ms (2026-06-12, eb15567) | 748.2 ms | 748.5 ms | 297.5 us (0%) | 1.12x | 424 / 760 / 760 |
| StrideLayout_Throughput(ProducerCount: 1, Capacity: 65536) (i) | 135.4 ms (2026-06-12, eb15567) | 74.07 ms | 67.07 ms | 7.006 ms (10%) | 0.52x | 424 / 760 / 760 |
| StrideLayout_Throughput(ProducerCount: 2, Capacity: 1024) (i) | 1.556 s (2026-06-12, eb15567) | 1.259 s | 1.081 s | 177.6 ms (15%) | 0.75x | 424 / 760 / 760 |
| StrideLayout_Throughput(ProducerCount: 2, Capacity: 65536) (i) | 287.9 ms (2026-06-12, eb15567) | 216.2 ms | 176.6 ms | 39.56 ms (20%) | 0.68x | 424 / 760 / 760 |
| StrideLayout_Throughput(ProducerCount: 4, Capacity: 1024) (i) | 1.072 s (2026-06-12, eb15567) | 1.665 s | 1.196 s | 468.7 ms (33%) | 1.33x | 88 / 760 / 760 |
| StrideLayout_Throughput(ProducerCount: 4, Capacity: 65536) (i) | 513.7 ms (2026-06-12, eb15567) | 689.9 ms | 481.4 ms | 208.5 ms (36%) | 1.14x | 424 / 760 / 760 |
| StrideLayout_Throughput(ProducerCount: 8, Capacity: 1024) (i) | 2.045 s (2026-06-12, eb15567) | 2.246 s | 1.837 s | 409.8 ms (20%) | 1.00x | 424 / 760 / 760 |
| StrideLayout_Throughput(ProducerCount: 8, Capacity: 65536) (i) | 967.2 ms (2026-06-12, eb15567) | 1.645 s | 1.214 s | 431.8 ms (30%) | 1.48x | 424 / 760 / 760 |

### MultiEnqueueBenchmarks

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| Multi2_Enqueue | 3.379 ns (2026-06-12, eb15567) | 5.975 ns | 6.138 ns | 0.163 ns (3%) | 1.79x | 0 / 0 / 0 |
| Multi_Enqueue | 3.246 ns (2026-06-12, eb15567) | 5.387 ns | 5.551 ns | 0.164 ns (3%) | 1.68x | 0 / 0 / 0 |

### MultiIsHealthyBenchmarks

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| Multi2_IsHealthy | 0.447 ns (2026-06-12, eb15567) | 0.718 ns | 0.746 ns | 0.029 ns (4%) | n/a | 0 / 0 / 0 |
| Multi_IsHealthy | 0.428 ns (2026-06-12, eb15567) | 1.057 ns | 1.147 ns | 0.090 ns (8%) | n/a | 0 / 0 / 0 |

### PacketSinks.ChainBenchmark

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| FanOut_2Sinks (i) | 13.97 ns (2026-06-12, eb15567) | 60.17 ns | 65.37 ns | 5.202 ns (8%) | 4.49x | 0 / 0 / 0 |
| SerializeSink_Overhead (i) | 5.902 ns (2026-06-12, eb15567) | 60.15 ns | 83.38 ns | 23.23 ns (32%) | 12.16x | 0 / 0 / 0 |
| TcpSink_NoPropagation (i) | 13.29 ns (2026-06-12, eb15567) | 49.41 ns | 48.87 ns | 0.541 ns (1%) | 3.70x | 0 / 0 / 0 |

### PacketSinks.FileSinkBenchmark

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| FileSink_Enqueue_128B (i) | 7.017 ns (2026-06-12, eb15567) | 27.18 ns | 28.39 ns | 1.213 ns (4%) | 3.96x | 0 / 0 / 0 |

### PacketSinks.FilterPacketSinkBenchmarks

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| Filter_Packet_Pass | 6.336 ns (2026-06-12, eb15567) | 3.911 ns | 2.511 ns | 1.400 ns (44%) | 0.51x | 0 / 0 / 0 |
| Filter_Packet_Reject | 0.247 ns (2026-06-12, eb15567) | 0.586 ns | 0.393 ns | 0.193 ns (39%) | n/a | 0 / 0 / 0 |

### PacketSinks.MpscPacketQueueSinkThroughputBenchmarks

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| Push_Single(ItemCount: 100000) (i) | 7.652 ms (2026-06-12, eb15567) | 4.774 ms | 5.792 ms | 1.019 ms (19%) | 0.69x | 66528 / 66536 / 66536 |
| Push_Single(ItemCount: 1000000) (i) | 16.52 ms (2026-06-12, eb15567) | 52.04 ms | 58.82 ms | 6.784 ms (12%) | 3.36x | 66532 / 66602 / 66566 |
| Push_Single_SlowBackend(ItemCount: 100000) (i) | 2.525 ms (2026-06-12, eb15567) | 3.412 ms | 3.709 ms | 296.8 us (8%) | 1.41x | 66528 / 66536 / 66536 |
| Push_Single_SlowBackend(ItemCount: 1000000) (i) | 7.747 ms (2026-06-12, eb15567) | 13.69 ms | 13.02 ms | 665.7 us (5%) | 1.72x | 66532 / 66542 / 66542 |

### PacketSinks.MultiPacketEnqueueBenchmarks

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| Multi2_Packet_Enqueue | 4.189 ns (2026-06-12, eb15567) | 7.393 ns | 6.989 ns | 0.404 ns (6%) | 1.72x | 0 / 0 / 0 |
| Multi_Packet_Enqueue | 3.070 ns (2026-06-12, eb15567) | 5.325 ns | 5.300 ns | 0.026 ns (0%) | 1.73x | 0 / 0 / 0 |

### PacketSinks.MultiPacketIsHealthyBenchmarks

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| Multi_Packet_IsHealthy | 0.407 ns (2026-06-12, eb15567) | 1.136 ns | 1.050 ns | 0.085 ns (8%) | n/a | 0 / 0 / 0 |

### PacketSinks.PropagatePacketBenchmarks

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| Depth1_Healthy_Default | 0.217 ns (2026-06-12, eb15567) | 0.323 ns | 0.353 ns | 0.030 ns (9%) | n/a | 0 / 0 / 0 |
| Depth1_Healthy_Propagate_NoNext | 0.260 ns (2026-06-12, eb15567) | 0.361 ns | 0.333 ns | 0.028 ns (8%) | n/a | 0 / 0 / 0 |
| Depth2_Fork_Wrapped | 4.485 ns (2026-06-12, eb15567) | 6.944 ns | 6.715 ns | 0.229 ns (3%) | 1.52x | 0 / 0 / 0 |
| Depth2_Propagate_Fork | 5.108 ns (2026-06-12, eb15567) | 8.676 ns | 6.383 ns | 2.293 ns (30%) | 1.47x | 0 / 0 / 0 |

### PacketSinks.QueueSinkPacketThroughputBenchmarks

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| Push_Single(ItemCount: 100000) (i) | 5.067 ms (2026-06-12, eb15567) | 4.645 ms | 4.895 ms | 249.9 us (5%) | 0.94x | 66632 / 66640 / 66640 |
| Push_Single(ItemCount: 1000000) (i) | 15.10 ms (2026-06-12, eb15567) | 44.67 ms | 47.40 ms | 2.730 ms (6%) | 3.05x | 66636 / 66685 / 66691 |
| Push_Single_SlowBackend(ItemCount: 100000) (i) | 2.620 ms (2026-06-12, eb15567) | 3.203 ms | 3.618 ms | 414.9 us (12%) | 1.30x | 66632 / 66640 / 66640 |
| Push_Single_SlowBackend(ItemCount: 1000000) (i) | 8.037 ms (2026-06-12, eb15567) | 13.51 ms | 13.14 ms | 365.4 us (3%) | 1.66x | 66636 / 66646 / 66646 |

### PacketSinks.TcpSinkBenchmark

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| TcpSink_Enqueue_128B (i) | 9.830 ns (2026-06-12, eb15567) | 18.59 ns | 17.91 ns | 0.672 ns (4%) | 1.86x | 0 / 0 / 0 |

### PropagateBenchmarks

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| Depth1_Healthy_Default | 0.248 ns (2026-06-12, eb15567) | 0.396 ns | 0.481 ns | 0.085 ns (19%) | n/a | 0 / 0 / 0 |
| Depth1_Healthy_Propagate_NoNext | 0.277 ns (2026-06-12, eb15567) | 0.397 ns | 0.405 ns | 0.008 ns (2%) | n/a | 0 / 0 / 0 |
| Depth2_Fork_Wrapped | 3.439 ns (2026-06-12, eb15567) | 6.841 ns | 5.251 ns | 1.590 ns (26%) | 1.76x | 0 / 0 / 0 |
| Depth2_Propagate_Fork | 0.850 ns (2026-06-12, eb15567) | 4.968 ns | 3.864 ns | 1.105 ns (25%) | n/a | 0 / 0 / 0 |

### QueuePipeThroughputBenchmarks

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| MpscPush_Single(ItemCount: 100000) (i) | 4.287 ms (2026-06-12, eb15567) | 3.498 ms | 2.888 ms | 610.2 us (19%) | 0.74x | 17227 / 17230 / 17230 |
| MpscPush_Single(ItemCount: 1000000) (i) | 14.39 ms (2026-06-12, eb15567) | 25.96 ms | 31.24 ms | 5.273 ms (18%) | 1.99x | 17230 / 17247 / 17247 |
| MpscPush_Single_SlowBackend(ItemCount: 100000) (i) | 122.5 ms (2026-06-12, eb15567) | 142.8 ms | 143.8 ms | 1.042 ms (1%) | 1.17x | 17304 / 17408 / 17408 |
| MpscPush_Single_SlowBackend(ItemCount: 1000000) (i) | 124.4 ms (2026-06-12, eb15567) | 99.64 ms | 130.2 ms | 30.60 ms (27%) | 0.92x | 17324 / 17371 / 17408 |
| Push_Batch32(ItemCount: 100000) (i) | 1.810 ms (2026-06-12, eb15567) | 1.157 ms | 1.177 ms | 19.48 us (2%) | 0.64x | 17330 / 17332 / 17332 |
| Push_Batch32(ItemCount: 1000000) (i) | 3.887 ms (2026-06-12, eb15567) | 3.469 ms | 3.497 ms | 27.85 us (1%) | 0.90x | 17331 / 17334 / 17334 |
| Push_Batch32_SlowBackend(ItemCount: 100000) (i) | 121.7 ms (2026-06-12, eb15567) | 138.8 ms | 96.01 ms | 42.83 ms (36%) | 0.96x | 17408 / 17512 / 17451 |
| Push_Batch32_SlowBackend(ItemCount: 1000000) (i) | 125.8 ms (2026-06-12, eb15567) | 139.5 ms | 94.87 ms | 44.67 ms (38%) | 0.93x | 17408 / 17512 / 17451 |
| Push_Single(ItemCount: 100000) (i) | 1.971 ms (2026-06-12, eb15567) | 1.184 ms | 1.183 ms | 723.5 ns (0%) | 0.60x | 17331 / 17332 / 17332 |
| Push_Single(ItemCount: 1000000) (i) | 4.325 ms (2026-06-12, eb15567) | 6.340 ms | 5.923 ms | 417.1 us (7%) | 1.42x | 17331 / 17334 / 17334 |
| Push_Single_SlowBackend(ItemCount: 100000) (i) | 121.8 ms (2026-06-12, eb15567) | 94.15 ms | 139.8 ms | 45.61 ms (39%) | 0.96x | 17408 / 17451 / 17512 |
| Push_Single_SlowBackend(ItemCount: 1000000) (i) | 124.6 ms (2026-06-12, eb15567) | 142.4 ms | 98.52 ms | 43.87 ms (36%) | 0.97x | 17408 / 17512 / 17451 |

### Receivers.UdpReceiverBenchmark

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| Poll_Empty | 882.9 ns (2026-06-12, eb15567) | 352.7 ns | 262.6 ns | 90.09 ns (29%) | 0.35x | 0 / 0 / 0 |
| Roundtrip_PerFrame | 5.072 us (2026-06-12, eb15567) | 2.054 us | 2.254 us | 199.8 ns (9%) | 0.42x | 72 / 72 / 72 |

### RingBufferBenchmarks

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| RoundTrip(Capacity: 64) | 0.642 ns (2026-06-12, eb15567) | 1.349 ns | 1.302 ns | 0.046 ns (4%) | n/a | 0 / 0 / 0 |
| RoundTrip(Capacity: 1024) | 0.958 ns (2026-06-12, eb15567) | 2.341 ns | 1.794 ns | 0.547 ns (26%) | n/a | 0 / 0 / 0 |
| RoundTrip(Capacity: 65536) | 2.251 ns (2026-06-12, eb15567) | 1.871 ns | 1.504 ns | 0.368 ns (22%) | 0.75x | 0 / 0 / 0 |
| RoundTrip_Batch32(Capacity: 64) | 49.74 ns (2026-06-12, eb15567) | 57.52 ns | 55.63 ns | 1.890 ns (3%) | 1.14x | 0 / 0 / 0 |
| RoundTrip_Batch32(Capacity: 1024) | 52.82 ns (2026-06-12, eb15567) | 74.97 ns | 75.89 ns | 0.911 ns (1%) | 1.43x | 0 / 0 / 0 |
| RoundTrip_Batch32(Capacity: 65536) | 65.20 ns (2026-06-12, eb15567) | 113.4 ns | 113.0 ns | 0.375 ns (0%) | 1.74x | 0 / 0 / 0 |
| TryConsume_Empty(Capacity: 64) | 0.208 ns (2026-06-12, eb15567) | 0.354 ns | 0.300 ns | 0.054 ns (16%) | n/a | 0 / 0 / 0 |
| TryConsume_Empty(Capacity: 1024) | 0.208 ns (2026-06-12, eb15567) | 0.353 ns | 0.462 ns | 0.109 ns (27%) | n/a | 0 / 0 / 0 |
| TryConsume_Empty(Capacity: 65536) | 0.048 ns (2026-06-12, eb15567) | 0.001 ns | 0.015 ns | 0.014 ns (172%) | n/a | 0 / 0 / 0 |
| TryPublish_Full(Capacity: 64) | 0.169 ns (2026-06-12, eb15567) | 0.355 ns | 0.312 ns | 0.044 ns (13%) | n/a | 0 / 0 / 0 |
| TryPublish_Full(Capacity: 1024) | 0.180 ns (2026-06-12, eb15567) | 0.351 ns | 0.370 ns | 0.020 ns (5%) | n/a | 0 / 0 / 0 |
| TryPublish_Full(Capacity: 65536) | 0.236 ns (2026-06-12, eb15567) | 0.336 ns | 0.355 ns | 0.019 ns (5%) | n/a | 0 / 0 / 0 |

### Sinks.BatchSinkBenchmarks

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| Enqueue_RingPublish (i) | 13.64 ns (2026-06-12, eb15567) | 90.82 ns | 93.62 ns | 2.802 ns (3%) | 6.76x | 0 / 0 / 0 |

### Sinks.MmfSinkBenchmarks

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| Push_Single(ItemCount: 100000) (i) | 7.280 ms (2026-06-12, eb15567) | 6.178 ms | 4.974 ms | 1.204 ms (22%) | 0.77x | 18824 / 18624 / 18624 |
| Push_Single(ItemCount: 1000000) (i) | 11.28 ms (2026-06-12, eb15567) | 15.37 ms | 11.77 ms | 3.604 ms (27%) | 1.20x | 18824 / 18624 / 18624 |

### Sinks.NamedPipeSinkBenchmarks

The two sides use different transports: .NET implements named pipes over Unix domain sockets on Linux. The class is marked Windows-only and ran anyway.

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| Push_Single(ItemCount: 10000) (i) | 548.8 us (2026-06-12, eb15567) | 1.261 ms | 1.142 ms | 118.5 us (10%) | 2.19x | 137802 / 138958 / 138676 |
| Push_Single(ItemCount: 100000) (i) | 1.199 ms (2026-06-12, eb15567) | 2.318 ms | 2.472 ms | 153.9 us (6%) | 2.00x | 137802 / 139672 / 140147 |

### Sinks.RamPacketSinkBenchmarks

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| Accept_Single(PayloadSize: 64) | 4.514 ns (2026-06-12, eb15567) | 6.600 ns | 6.635 ns | 0.035 ns (1%) | 1.47x | 0 / 0 / 0 |
| Accept_Single(PayloadSize: 256) | 5.016 ns (2026-06-12, eb15567) | 6.560 ns | 7.610 ns | 1.051 ns (15%) | 1.41x | 0 / 0 / 0 |

### Sinks.RotatingFileSinkBenchmarks

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| ShouldRotate_HotPath | 24.31 ns (2026-06-12, eb15567) | 128.2 ns | 72.22 ns | 55.98 ns (56%) | 4.12x | 0 / 0 / 0 |
| ShouldRotate_Predicate | 0.248 ns (2026-06-12, eb15567) | 0.450 ns | 0.397 ns | 0.053 ns (12%) | n/a | 0 / 0 / 0 |

### Sinks.UdpSinkBenchmarks

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| Push_Single(ItemCount: 100000) (i) | 4.326 ms (2026-06-12, eb15567) | 3.565 ms | 3.021 ms | 544.2 us (17%) | 0.76x | 67248 / 67288 / 67288 |
| Push_Single(ItemCount: 1000000) (i) | 10.17 ms (2026-06-12, eb15567) | 15.73 ms | 14.36 ms | 1.368 ms (9%) | 1.48x | 67252 / 67295 / 67294 |

### Sinks.UnixSocketSinkBenchmarks

The class is marked Linux and macOS only, but the Windows history holds a run of it.

| Case | Windows (date, sha) | Linux A1 | Linux A2 | A/A spread | Linux/Windows | Alloc Win / A1 / A2 |
|---|---|---|---|---|---|---|
| Push_Single(ItemCount: 100000) (i) | 3.679 ms (2026-06-12, eb15567) | 2.477 ms | 2.480 ms | 3.022 us (0%) | 0.67x | 139275 / 139242 / 139242 |
| Push_Single(ItemCount: 1000000) (i) | 18.88 ms (2026-06-12, eb15567) | 31.63 ms | 32.75 ms | 1.118 ms (3%) | 1.71x | 139241 / 139262 / 139264 |

## Tests

At the measured SHA, on this host, before the benchmarks.

| Filter | Passed | Failed | Skipped |
|---|---|---|---|
| `Category!=Endurance&Category!=Stress&Category!=Perf` | 290 | 0 | 25 |
| `Category=Perf&Category!=Stress&Category!=Endurance` | 9 | 0 | 0 |

Log lines:

```text
Passed!  - Failed:     0, Passed:   290, Skipped:    25, Total:   315, Duration: 34 s - Relay.Tests.dll (net9.0)
Passed!  - Failed:     0, Passed:     9, Skipped:     0, Total:     9, Duration: 4 m 42 s - Relay.Tests.dll (net9.0)
```

No `Benchmark`, `Alloc` or `Throughput` category exists. Endurance, Stress and Chaos were not run.

Skips: 13 `ucrtbase.dll` not loadable, 8 named MMF, 2 static Linux/macOS skips in `UnixSocketSinkTests`, 1 Windows-only named memory-mapped files, 1 `ucrtbase.dll` oracle.

## Not available on Linux

Both suites failed in every case with `System.PlatformNotSupportedException: Named maps are not supported.` Their result files were deleted before ingest.

| Suite | Cases |
|---|---|
| `Receivers.SharedMemorySpscReceiverBenchmark` (`Poll_Empty`, `Roundtrip_PerFrame` at 64, 256, 1024) | 6 |
| `Sinks.SharedMemorySinkBenchmarks.Accept_Single` (64, 256) | 2 |

## Archive notes

- Ingested in a clean clone detached at the measured SHA, so every run carries `git_sha` 5a28711 and `git_dirty` false.
- Those runs carry `methodology_version` 1, the version at that SHA; the `linux-cloud` rules are version 2 on this branch.
- With the two failed suites removed, `ingest` also picked up the tracked Windows report of `SharedMemorySinkBenchmarks` under `benchmarks/artifacts/`. That run was not copied to the branch.
- `gate`: PASS, 215 gated benches, before and after. `gate_candidates` (215) and `open_regressions` (0) are equal before and after.
- The engine orders equal timestamps by directory order, so derived Windows rows may move. In this run the 35 Windows run views and their order did not change.
- No pre-existing file under `runs/` changed; `README.md` is unchanged.
