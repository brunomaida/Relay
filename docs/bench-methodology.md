---
title: "Relay — Benchmark Methodology"
type: bench-methodology
solution: Relay
created: 2026-06-11
---

# Relay — Benchmark Methodology

> Per-project methodology consumed by the `bench-report` skill. Prose is for humans; the machine
> block below drives verdict thresholds and the regression gate. Relay is **ultra-low-latency,
> zero-alloc** — ring-buffer, MPSC, and packet-sink hot paths measured at ns scale.

## Setup
| Parameter | Value |
|-----------|-------|
| Tool | BenchmarkDotNet (see `Relay.Benchmarks.csproj`) |
| Runtime | net9.0, Release |
| Diagnosers | `[MemoryDiagnoser]` on every benchmark (zero-alloc invariant) |

## Suites (all `micro`, ns scale, no external comparison)
ByteRingBuffer · ByteEnqueue · Enqueue · MultiEnqueue · MPSC · MpscByte · MpscByteContention ·
MpscContention · MpscSlotLayout · RingBuffer · FilterSink · PropagateBench · QueuePipeThroughput ·
PacketSinks (Chain · File · Filter · MpscPacket · MultiPacket · QueueSink · TcpSink) ·
Sinks (Batch · Mmf · NamedPipe · RamPacket · RotatingFile · SharedMemory · Unix · Udp) ·
Receivers (SharedMemorySpsc · Udp) · Baselines (TypedSinkBaseline) · Internal (QueueSinkLatency).
All are the project's own code → all gated.

## How to Run
```powershell
dotnet run -c Release --project benchmarks/Relay.Benchmarks/Relay.Benchmarks.csproj -- --filter "*"
# then archive:
python ~/.claude/hooks/bench-history-cli.py ingest --repo . --tag micro --gc Server
```

## Noise Floor
**TODO — calibrate.** Run the suite 3× on the target machine and record the run-to-run variance (ns).
Set `noiseFloorNs` (machine block) to the observed indistinguishable band so sub-floor deltas are
treated as noise. Until calibrated it stays `10` (typical ultra-low-latency floor — tighten after
calibration).

## Decision rules
A delta is a regression when it is beyond `noiseSigma`·σ AND exceeds `regressionPct` (and, once set,
beyond `noiseFloorNs`). Any new allocation where a bench was 0-alloc is a hard regression.

## Interpreting Results
Focus on **Mean** and **Allocated**. `[Benchmark(Baseline = true)]` sets the in-suite Ratio reference.

## Known Limitations

`[MemoryDiagnoser]` only sees managed-heap allocations made inside the measured invocation. It cannot
detect `NativeMemory` over-allocation: `NativeMemory.Alloc`/`AllocZeroed`/`AlignedAlloc` bypass the GC
heap entirely, and every Relay ring/sink benchmark allocates its native buffer once in `[GlobalSetup]`
— outside the measured window, not per-invocation. A regression like the Wave `(elementCount,
elementSize)` argument-order bug (`docs/architecture-decisions.md`, 2026-08-20 entry) would report
0 B allocated and produce no BDN signal at all. This is why native-allocation footprint coverage lives
in `Relay.Tests` (`tests\Relay.Tests\Memory\NativeAllocationSizeTests.cs`,
`AllocationAccountingTests.cs`), not the benchmark suite.

## Pre-regression Gate
`bench-report gate` fails CI when a gated bench regresses beyond `gateMaxRegression` (statistically
significant changes only). The thresholds below are **conservative starting values** — tighten after
calibration.

## Linux cloud reference

Second reference, tag `linux-cloud`: a 4 vCPU cloud VM, same .NET patch (9.0.14) as the Windows history.
The CPU differs between sessions: each report states its own `lscpu`. The S27 session ran on a KVM guest,
`Intel Xeon Processor @ 2.10GHz`, family 6 model 207, 1 thread per core, AVX-512.
Each session runs the same binary twice (A1, A2); the A/A spread is the noise of that host. The tag is not gated.

- Allocation of single-operation cases is comparable with Windows, and so is a change from 0 to non-zero. Threaded cases vary between
  two rounds of one binary (1 B to 12 KB in S27); only the one-op-per-iteration contention suites move in 336 B steps, see the [S27 report](reports/2026-12-26-s27-linux-cloud-bench.md). Absolute ns is not: CPU, ISA and OS differ.
- Never ingest a gated tag (`micro` or any other) on the cloud host.
- The CPU name is masked, so two hosts can share one `env_key`. Trust deltas only inside one session.
- One suite at a time, nothing else running on the VM. Contention and multi-thread throughput suites are indicative only on 4 vCPU.
- Named memory maps are Windows-only: `SharedMemorySinkBenchmarks` and `SharedMemorySpscReceiverBenchmark` do not run.
- Archive with `ingest --tag linux-cloud --no-readme --window-hours 0`, otherwise the README headline switches to Linux.
- Run that `ingest` in a clean clone detached at the measured SHA (it stamps the HEAD of its repo), after deleting the result
  files of suites that failed in every case. For a suite without results, `ingest` picks up the tracked
  Windows report under `benchmarks/artifacts/` and stamps it as Linux: leave that run out. Copy only the measured Linux runs to the branch,
  then `render --no-readme` there.
- The tag has `noiseFloorNs` 1, not the default 10, because most cases run under 10 ns. It only affects the markers of A2 against A1: the tag is not gated.

## Machine knobs

The block below is parsed by the `bench-report` tooling. Edit the values; keep the sentinel comments
and the ```json fence intact.

<!-- bench-methodology:begin -->
```json
{
  "schemaVersion": 1,
  "version": 2,
  "defaults": { "regressionPct": 0.05, "noiseSigma": 2.0, "noiseFloorNs": 10, "gateMaxRegression": 0.05, "gated": true },
  "perTag": {
    "linux-cloud": {"gated": false, "gateBenchIds": [], "noiseFloorNs": 1, "run": "dotnet run -c Release --project benchmarks/Relay.Benchmarks/Relay.Benchmarks.csproj -- --filter \"*\" --exporters json"},
    "micro": { "run": "dotnet run -c Release --project benchmarks/Relay.Benchmarks/Relay.Benchmarks.csproj -- --filter \"*\"" }
  }
}
```
<!-- bench-methodology:end -->

<!-- doc-links:auto -->
## Related

- [Bench history](reports/bench-history/bench-history.md)
