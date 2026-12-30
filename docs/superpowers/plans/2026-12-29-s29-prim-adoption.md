---
title: "S29 Relay adopts Prim: Implementation Plan"
type: plan
solution: Relay
status: approved
created: 2026-12-29
---

# S29 Relay adopts Prim: Implementation Plan

> **For agentic workers:** REQUIRED SUB-SKILL: Use superpowers:subagent-driven-development (recommended) or superpowers:executing-plans to implement this plan task-by-task. Steps use checkbox (`- [ ]`) syntax for tracking.

**Goal:** Replace Relay's internal clock, affinity, typed rings and native buffer with the `Prim` package.

**Architecture:** Call sites use the Prim types directly, with explicit `using` lines. The byte rings stay. `MemorySink<T>` keeps its lazy allocation through one internal helper, `LazyNativeBuffer`.

**Tech Stack:** .NET 9, C# 13, Prim 0.2.1, xUnit, FluentAssertions, BenchmarkDotNet.

**Spec:** [S29 design](../specs/2026-12-29-s29-prim-adoption-design.md). Read it with this plan.

## Global Constraints

- `Prim` is pinned as `[0.2.2]` in `Directory.Packages.props` (`[0.2.1]` until 2026-12-30; the Task steps below keep the version they ran with). No other production dependency.
- No public signature of Relay changes.
- `ImplicitUsings` stays disabled: explicit `using` lines, `System.*` first, then `Prim.*`, then `Relay.*`. No `global using`.
- Never commit a cloud feed path, a `packages.lock.json` or a hash produced in the cloud.
- In the cloud, export `NUGET_PACKAGES` (scratch cache) and `RestoreConfigFile` (scratch config with a local `Prim` 0.2.1 feed) before every `dotnet` command.
- Lines in `src/` that trip the banned-API hooks outside `Enqueue → Accept` carry `// [cold-path]`.
- Commits: `refactor(S29): … (S29 Task N)`, with no AI attribution.
- Commit gate: `dotnet test Relay.sln -c Release --filter "Category!=Endurance&Category!=Stress&Category!=Perf"`, 0 failures. Build gate: `dotnet build Relay.sln -c Release -warnaserror`.

> **Superseded on 2026-12-30.** Libs ADR D3: `NuGet.config` maps own ids to GitHub Packages, the cloud restores with that same file, and the committed lock files hold the published hash; the scratch feed, "byte copy of Reply's" and the removal of the `permissions` block no longer apply. S30: `Dispose` keeps the ring of a live consumer, so Review Focus 2 cannot happen.

## Review Focus

1. Publishing to a queue sink after `Dispose` throws `NullReferenceException` and never writes freed memory. (Task 2)
2. A consumer that outlives `Stop` and then drains to `Prev` on a disposed ring records its exception and does not deliver garbage. (Task 2)
3. A default `MemorySink<T>` does not make 512 MB resident. (Task 3)
4. A `MemorySink<T>` buffer goes to the matching free, on `Dispose` and in the finalizer: mixing `AlignedFree` and `Free` corrupts the heap on Windows. (Task 3)
5. An affinity CPU index outside the machine leaves the consumer running, unpinned. (Task 1)

## Context

A spike proved the swap: the build is clean, 288 tests pass and object sizes are identical. The spike used `global using` aliases and the eager allocation; this plan does neither.

Reuses: `Prim.Buffers.{SpscRing,MpscRing,PaddedLong,NativeBuffer}`, `Prim.Time.HfClock`, `Prim.Threading.ThreadAffinity`; `RelayMemory` and `SinkConstraints` from Relay; the `NuGet.config` and workflow wording from Reply.
ADRs: ADR-2, ADR-5, ADR-7 (amended), ADR-8; ADR-11 is new.
Out of scope: Relay.Pipes, any Prim change, consumer repositories, the release.

## Design: Architecture & Flows

One package arrives; five internal files leave.

### Topology

```
┌──────────────────────────────┐            ┌──────────────────────┐
│ Relay                        │            │ Prim [0.2.1]         │
│  queue sinks        [EDIT] ──┼─ rings ───▶│  SpscRing, MpscRing  │
│  queue sinks        [EDIT] ──┼─ pin ─────▶│  ThreadAffinity      │
│  all timed sinks    [EDIT] ──┼─ ticks ───▶│  HfClock             │
│  byte rings         [EDIT] ──┼─ padding ─▶│  PaddedLong          │
│  MemorySink packet  [EDIT] ──┼─ alloc ───▶│  NativeBuffer        │
│  MemorySink<T>      [EDIT] ─┐│            └──────────────────────┘
│  LazyNativeBuffer   [NEW] ◀─┘│                       ▲
└──────────────▲───────────────┘                       │
┌──────────────┴───────────────┐                       │
│ Relay.Sinks.Http    [EDIT] ──┼─ ticks ───────────────┘
└──────────────────────────────┘
```

## Critical Files

| File | Change |
|---|---|
| `src/Relay/SpscQueueSink.cs`, `MpscQueueSink.cs` | Ring type, affinity, clock |
| `src/Relay/Memory/LazyNativeBuffer.cs` | New |
| `src/Relay/Sinks/MemorySink.cs` | Allocation helper |
| `NuGet.config`, `Directory.Packages.props`, `src/Relay/Relay.csproj` | Package wiring |

### Task 1: Package wiring, clock and affinity

**Files:**
- Create: `NuGet.config`, `tests/Relay.Tests/ArchitectureTests.cs`
- Modify: `Directory.Packages.props`, `src/Relay/Relay.csproj`, `.github/workflows/build.yml`, `.github/workflows/release.yml`, every file under `src/`, `tests/` and `benchmarks/` that names `HfClock` or `ThreadAffinity`
- Delete: `src/Relay/Internal/HfClock.cs`, `src/Relay/Internal/ThreadAffinity.cs`, `tests/Relay.Tests/Internal/ThreadAffinityTests.cs`

**Interfaces:**
- Produces: the `Prim` reference; `ArchitectureTests` with the field `private static readonly string[] MovedToPrim`.

- [ ] **Step 1: Write the failing tests** in `ArchitectureTests`:

```csharp
private static readonly Assembly s_relay = typeof(DispatchSink<>).Assembly;

// Tasks 2 and 3 add their type names here.
private static readonly string[] MovedToPrim = ["HfClock", "ThreadAffinity"];

[Fact]
public void Relay_DefinesNoTypeThatPrimShips() =>
    s_relay.GetTypes().Select(t => t.Name.Split('`')[0]).Should().NotIntersectWith(MovedToPrim);

[Fact]
public void Relay_ReferencesOnlyTheBclAndPrim() =>
    s_relay.GetReferencedAssemblies().Select(a => a.Name!)
        .Where(n => !n.StartsWith("System.", StringComparison.Ordinal) && !n.StartsWith("Microsoft.Win32.", StringComparison.Ordinal))
        .Should().BeEquivalentTo("Prim");
```

And in `SpscQueueSinkTests`, `AffinityCpuOutOfRange_ConsumerStillRuns`: a sink built with `affinityCpu: 1000` delivers one item before `Stop(2_000)`, and `ConsumerException` is null. This one passes before the change too; it pins the behaviour.

- [ ] **Step 2: Run them.** `dotnet test tests/Relay.Tests -c Release --filter "FullyQualifiedName~ArchitectureTests"`. Expected: both fail.
- [ ] **Step 3: Wire the package.** `Directory.Packages.props`: `<CentralPackageTransitivePinningEnabled>true</CentralPackageTransitivePinningEnabled>` and `<PackageVersion Include="Prim" Version="[0.2.1]" />`. `Relay.csproj`: `<PackageReference Include="Prim" />`. `NuGet.config`: byte copy of Reply's.
- [ ] **Step 4: Swap.** Delete the two source files and the affinity tests. Add `using Prim.Time;` or `using Prim.Threading;` where the types are used, and drop `using Relay.Internal;` where nothing else needs it. `ThreadAffinity.Pin(x)` becomes `ThreadAffinity.TryPin(x)`; the result stays ignored. The `<see cref>` in the four `affinityCpu` docs follows.
- [ ] **Step 5: Workflows.** `build.yml`: add Reply's two "Non-gating (spec C2)" comment lines, naming Prim only. `release.yml`: add Reply's "Pack only" comment, rename the job to `pack`, remove both push steps and the `permissions` block. The .NET version and build commands stay.
- [ ] **Step 6: Build gate and commit gate.** Expected: 0 warnings, 0 failures.
- [ ] **Step 7: Commit** `refactor(S29): take the clock and affinity from Prim (S29 Task 1)`.

### Task 2: Typed rings and padding

**Files:**
- Modify: `src/Relay/SpscQueueSink.cs`, `src/Relay/MpscQueueSink.cs`, `src/Relay/Buffers/SpscByteRingBuffer.cs`, `src/Relay/Buffers/MpscByteRingBuffer.cs`, tests and benchmarks that name the old rings
- Delete: `src/Relay/Buffers/SpscRingBuffer.cs`, `src/Relay/Buffers/MpscRingBuffer.cs`
- Test: `tests/Relay.Tests/QueueSinkAfterDisposeTests.cs`

**Interfaces:**
- Consumes: `MovedToPrim` from Task 1.
- Produces: `_ring` is `SpscRing<T>` / `MpscRing<T>`.

- [ ] **Step 1: Write the failing tests.** Add `"SpscRingBuffer"`, `"MpscRingBuffer"`, `"PaddedLong"` to `MovedToPrim`. In `QueueSinkAfterDisposeTests`:

```csharp
[Fact] public void Spsc_EnqueueAfterDispose_Throws();   // ring empty at Dispose; Enqueue → NullReferenceException
[Fact] public void Mpsc_EnqueueAfterDispose_Throws();   // same, multi-producer sink
[Fact] public void Spsc_ConsumerOutlivesStop_RecordsExceptionAndDeliversNothingToPrev();
```

Superseded by S30: the merge of 1.2.1 removed the third test, because `Dispose` now keeps the ring of a live consumer. `QueueSinkShutdownTests` covers it.

The third test uses a sink with `flushIntervalMs: 1`, a healthy counting predecessor in `Prev`, and a backend that signals `entered` and then waits on `gate`. Publish one item, wait for `entered`, publish a second, `Stop(50)`, `Dispose()`, set `gate`, and wait at most 5 s for the backend's `DisposeBackend`. Assert `ConsumerException` is `NullReferenceException` and the predecessor received 0 items.

- [ ] **Step 2: Run them.** Expected: the architecture test and all three new tests fail. Run each new test in its own process: today they touch freed memory.
- [ ] **Step 3: Swap.** Delete both ring files; use `SpscRing<T>` and `MpscRing<T>` in the sinks, and `using Prim.Buffers;` in the byte rings for `PaddedLong`. No catch and no extra check in the sinks.
- [ ] **Step 4: Retarget tests and benchmarks** by type name only. Class and method names stay, so benchmark history keeps its keys. In `NativeAllocationGateTests`, the known scanned file becomes `Buffers/SpscByteRingBuffer.cs`. In `AllocationAccountingTests`, the ring test reads `Prim.Buffers.NativeBuffer.BytesOutstanding`.
- [ ] **Step 5: Build gate and commit gate.** Expected: 0 warnings, 0 failures.
- [ ] **Step 6: Commit** `refactor(S29): take the typed rings from Prim (S29 Task 2)`.

### Task 3: Native buffers

**Files:**
- Create: `src/Relay/Memory/LazyNativeBuffer.cs`
- Modify: `src/Relay/Sinks/MemorySink.cs`, `src/Relay/Sinks/MemorySink.Packet.cs`, the four files in `tests/Relay.Tests/Memory/`, `tests/Relay.Tests/MemorySinkTests.cs`
- Delete: `src/Relay/Memory/NativeBuffer.cs`

**Interfaces:**
- Produces: `internal static unsafe class LazyNativeBuffer` with `[ThreadStatic] internal static long BytesOutstanding`, `internal static void* AllocZeroed(nuint byteCount)` (throws `ArgumentOutOfRangeException` for 0) and `internal static void Free(void* ptr, nuint byteCount)`.

- [ ] **Step 1: Write the failing tests.** Add `"NativeBuffer"` to `MovedToPrim`; the match is on the whole name, so `LazyNativeBuffer` is allowed. Point the two `MemorySink<T>` accounting tests at `LazyNativeBuffer.BytesOutstanding`. In `MemorySinkTests`, `LargeTypedSink_StaysNonResidentUntilWritten`: Linux only (return early elsewhere), build `MemorySink<Entry64>(1 << 22)` (256 MB) and assert that `VmRSS` in `/proc/self/status` grew by less than 64 MB.
- [ ] **Step 2: Run them.** Expected: does not compile, because `LazyNativeBuffer` is missing.
- [ ] **Step 3: Implement.** Move `AllocZeroed`, `Free` and the unaligned counter out of `NativeBuffer.cs` unchanged, then delete that file. `MemorySink<T>` calls `LazyNativeBuffer` in the constructor, the finalizer and `Dispose`. The packet `MemorySink` uses `Prim.Buffers.NativeBuffer`.
- [ ] **Step 4: Update the gate.** The exempt file, the root check and the messages in `NativeAllocationGateTests` name `LazyNativeBuffer.cs`. In `NativeAllocationSizeTests`, the argument name becomes `bytes:`; `NativeSizeProbe` calibrates through `LazyNativeBuffer`.
- [ ] **Step 5: Prove the tests bite.** Replace `LazyNativeBuffer.Free(...)` with an empty statement: the two accounting tests must fail. Swap the constructor to `NativeBuffer.AllocZeroedAligned`: the residency test must fail. Restore both.
- [ ] **Step 6: Build gate and commit gate.** Expected: 0 warnings, 0 failures.
- [ ] **Step 7: Commit** `refactor(S29): take the aligned native buffer from Prim (S29 Task 3)`.

### Task 4: Batch-size benchmark

**Files:**
- Create: `benchmarks/Relay.Benchmarks/BatchConsumeBenchmarks.cs`

**Interfaces:**
- Produces: `BatchConsumeBenchmarks.RoundTrip(int BatchSize)`, not a voting row.

- [ ] **Step 1: Write it.** `[MemoryDiagnoser]`, `SpscRing<Entry64>` of capacity 1024, `[Params(1, 4, 32)] public int BatchSize`. Each operation publishes `BatchSize` items with `TryPublishBatch` and drains them with one `TryConsumeBatch` into a 256-item buffer, as the sink does.
- [ ] **Step 2: Run it** on this branch and on v1.2.0 (a detached worktree with the file copied in and `SpscRing` replaced by `SpscRingBuffer`), order A B B A, nothing else running. Expected: 3 rows per run, 0 B/op. Report the ratios as indicative. If batch 1 reads above 1.15 in both B runs, stop and report it to the owner: it is a Prim finding.
- [ ] **Step 3: Commit** `test(S29): benchmark small batch consumes (S29 Task 4)`.

### Task 5: Documentation and package check

**Files:**
- Modify: `docs/architecture-decisions.md`, `CLAUDE.md`, `README.md`, `docs/TOPOLOGY.md`, `docs/roadmap.md`
- Create: `changelog.d/refactor-261229-s29-prim-adoption.md`

- [ ] **Step 1: ADR-11** "Production dependency on Prim", from the Libs template (at most 1,200 B), with the pin `[0.2.1]`, the lazy-allocation exception and the after-`Dispose` fault. ADR-7 and ADR-2 each get one line that points to it.
- [ ] **Step 2: Type names and claims.** In `CLAUDE.md`, `README.md` and `docs/TOPOLOGY.md`, "zero production dependencies" becomes "Prim only", and deleted type names become the Prim ones. Correct "POH pinned" only on lines this task already edits. Check: `grep -nE "SpscRingBuffer|MpscRingBuffer|Relay.Internal.*HfClock|Zero (external )?production" CLAUDE.md README.md docs/TOPOLOGY.md` prints nothing.
- [ ] **Step 3: Changelog fragment**: the dependency, the exact pin and what it asks of consumers, the after-`Dispose` fault, no public API change.
- [ ] **Step 4: Package check.** `dotnet pack src/Relay/Relay.csproj -c Release -o <scratch>`; the `.nuspec` lists one dependency, `Prim` with version `[0.2.1]`.
- [ ] **Step 5: Commit gate, then commit** `docs(S29): record the Prim dependency (S29 Task 5)`.

## Owner-side steps, postponed to S31

They need the owner's machine. On 2026-12-30 the owner postponed steps 1 and 2 to leaf S31 and approved the merge without them. After the merge, B is `develop`.

1. Prim S4.2 (ring parity on a quiet host), on 0.2.2. Restore needs `GITHUB_PACKAGES_TOKEN` with `read:packages`; Prim 0.2.2 comes from GitHub Packages, never from a second pack, because the lock files hold its hash.
2. Quiet-host A/B. A is a worktree at `v1.2.1` (the rings of v1.2.0 plus the S30 shutdown fix, which this branch also has); B is this branch. Copy `benchmarks/Relay.Benchmarks/BatchConsumeBenchmarks.cs` into A, with `SpscRing<` replaced by `SpscRingBuffer<` and `using Prim.Buffers;` by `using Relay.Buffers;`. Order A1 B1 B2 A2, from each root:

```powershell
dotnet run -c Release --project benchmarks/Relay.Benchmarks/Relay.Benchmarks.csproj -- --filter "*.RingBufferBenchmarks.*" "*.MpscBenchmarks.*" "*.QueuePipeThroughputBenchmarks.*" "*.BatchConsumeBenchmarks.*" --launchCount 2 --warmupCount 6 --iterationCount 10 --exporters json --artifacts <out>/<run>/main
```

   Rules of S1.8 apply to the 36 rows and to the 3 `BatchConsumeBenchmarks` rows. A FAIL needs a fix in a new version.
3. Done on 2026-12-29 on hosted runners at `2b9b01a` (run 52552346755): locked restore against the published Prim, build and commit gate. Windows: 339 passed, 11 skipped. Linux: 299 passed, 25 skipped.

## Model Routing

| Step | Role | Tier | Model | Rationale |
|---|---|---|---|---|
| 1 | gen | Standard | Workhorse | Package wiring and tests |
| 2, 3 | gen | Architectural | Architect | Native memory lifetime and cross-thread stop |
| 4 | gen | Standard | Workhorse | Benchmark authoring and reading |
| 5 | gen | Standard | Workhorse | ADR and doc prose |
| Pre-merge review | review | Architectural | Architect | `adversarial-reviewer`, whole branch; verifier ≥ generator |

Executor: none — every task mixes the rename with tests, memory lifetime or prose.

> [!DECISION] gh-issue-gate
> Issue-worthy: **No** — the work is already tracked by Relay S29 and Libs S5.1.

> [!DECISION] phase-intake
> Classification: **macro** `S29` in the new group **P12 Prim Adoption**, target **Unreleased**.
> Current tree (relevant slice): P11 › S28 Relay.Pipes (in progress, waits for this leaf); P12 › S29 (this leaf).
> Fork of an existing row? **No**.
> - **Option A**: `S29` as reserved (recommended)
> - **Option B**: another place in the tree, named by the owner

> [!DECISION] execution
> Method: Default **Subagent-driven**, Native only by reviewer note.
