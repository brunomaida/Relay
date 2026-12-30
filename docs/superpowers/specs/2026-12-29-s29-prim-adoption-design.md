---
title: "S29 Relay adopts Prim: Design"
type: spec
solution: Relay
status: approved
created: 2026-12-29
---

# S29 Relay adopts Prim: Design

Relay deletes its internal copies of the typed rings, the clock, the CPU affinity helper and the native buffer, and references the `Prim` package instead. The byte rings stay in Relay.

Roadmap leaf: S29 in the [Relay roadmap](../../roadmap.md). It implements row S5.1 of the Libs roadmap (Libs framework v1 design, §§ 5.6 and 8, in the Libs repository) and unblocks [S28 Relay.Pipes](2026-12-28-s28-relay-pipes-design.md).

## Intent

The same clock, ring and affinity code exists in eight places across the owner's repositories and has diverged. Prim is the single copy. Relay is the first library to give up its own.

## Goals

- `src/Relay` holds no copy of a type that Prim ships.
- Relay's public API and its behaviour before `Dispose` do not change.
- Typed-ring performance stays within the gate: in-run Prim/Relay ratio on `net9.0` at most 1.05 to pass, at most 1.15 with a warning.

## Non-goals

- `Relay.Pipes` (S28), or any change in Prim.
- Injecting `IClock`. Relay reads `HfClock.NowTicks` only; both versions are `Stopwatch.GetTimestamp()`.
- Moving the byte rings to Prim. Prim has none.
- Moving Relay's consumers to the new version, or releasing it.

## Owner's rulings (2026-12-29)

| Question | Ruling |
|---|---|
| Is the cloud spike enough? | Start now. The quiet-host A/B on the owner's machine was a gate before the merge; on 2026-12-30 the owner postponed it to leaf S31 and approved the merge without it |
| Prim pin | Exact `[0.2.2]`, published on 2026-12-30 (first `[0.2.1]`; changed for the small-batch fix, see Benchmarks) |
| Hosted CI | Same as Reply and Journal: `build.yml` does not gate, `release.yml` only packs. O1 was decided on 2026-12-29: both restore Prim from GitHub Packages |
| `MemorySink<T>` | Keeps its lazy allocation, in a small internal Relay helper |

## Spike evidence (cloud VM, indicative only)

Relay v1.2.0 against Relay on Prim 0.2.1 (`4a0240d`), same rows and rules as the Libs S1.8 spike.

- Strict verdict: FAIL, with 28 of 36 rows inconclusive because of noise. One failing row, `TryConsume_Empty(65536)`, runs byte-identical machine code on both sides. `Push_Batch32_SlowBackend(100000)` at 1.34 has no explanation yet and is the row to watch on the quiet host.
- Object sizes are identical, and every ring row allocates 0 B/op.
- Single-item SPSC code differs by one field offset. MPSC code is shorter in Prim (publish plus consume: 296 to 227 bytes).
- Batch consume is different code: two span copies instead of a loop. Batches of 32 read faster. Batches of 1 were not measured, and they are the common case when the queue is nearly empty.

## Approaches

| Approach | Trade-off | Result |
|---|---|---|
| **A. Delete the copies, use Prim types directly with explicit `using` lines** | Touches each file that names a moved type; nothing is left to diverge | **Chosen** |
| B. Delete the copies, alias the Prim types with `global using` | Smaller diff (the spike did this), but it hides where a type comes from and breaks the repository rule of explicit `using` lines | Rejected |
| C. Keep the Relay types as wrappers over Prim | No call site changes, but keeps a second name for each type and adds an inlining layer on the hot path | Rejected |

## Design

```
  Relay (net9.0)                                   Prim [0.2.2] (BCL only)
  ├─ SpscQueueSink<T> ───────────────────────────► Prim.Buffers.SpscRing<T>
  ├─ MpscQueueSink<T> ───────────────────────────► Prim.Buffers.MpscRing<T>
  ├─ queue sinks, file/tcp/udp/pipe sinks ───────► Prim.Time.HfClock
  ├─ queue sinks (affinityCpu) ──────────────────► Prim.Threading.ThreadAffinity
  ├─ SpscByteRingBuffer, MpscByteRingBuffer ─────► Prim.Buffers.PaddedLong
  ├─ MemorySink (packet) ────────────────────────► Prim.Buffers.NativeBuffer
  └─ MemorySink<T> ──► Relay.Memory.LazyNativeBuffer (calloc, stays here)
  Relay.Sinks.Http ──────────────────────────────► Prim.Time.HfClock (through Relay)
```

### Deleted and replaced

| Deleted from `src/Relay` | Replacement |
|---|---|
| `Buffers/SpscRingBuffer.cs` (with `PaddedLong`) | `SpscRing<T>`, `PaddedLong` |
| `Buffers/MpscRingBuffer.cs` | `MpscRing<T>` |
| `Internal/HfClock.cs` | `HfClock` |
| `Internal/ThreadAffinity.cs` | `ThreadAffinity.TryPin`, result ignored as today (best effort) |
| `Memory/NativeBuffer.cs` | `NativeBuffer`, plus `LazyNativeBuffer` for `MemorySink<T>` |

`RelayMemory`, `SinkConstraints` and both byte rings stay.

### `LazyNativeBuffer`

Internal, in `Relay.Memory`, with two methods and a counter: `AllocZeroed(nuint bytes)`, `Free(void* p, nuint bytes)` and the thread-static `BytesOutstanding`. It moves the unaligned half of today's `NativeBuffer` unchanged.

It exists because Prim zeroes at allocation. For the default `MemorySink<T>` with a 64-byte `T`, that would raise construction from about 0.7 ms to 230 ms and resident memory from 5 MiB to 517 MiB. `calloc` lets the system hand out zeroed pages on first use.

The source-scan gate of ADR-7 stays: `NativeMemory` calls are allowed only in `LazyNativeBuffer.cs`.

### Behaviour change after `Dispose`

Today, publishing to or draining a queue sink after `Dispose` touches freed native memory silently. Prim's rings null their pointer, so the same misuse throws `NullReferenceException` in the typed sinks, once their threads are idle. A full ring returns false instead. A thread inside a ring call at the moment of `Dispose` can still touch freed memory, as before. Relay does not catch it: a visible fault is better than memory corruption. The changelog and the ADR record it.

Relay 1.2.1 (S30, merged here on 2026-12-30) closes the two other cases this design first described. `Dispose` keeps the ring while the consumer thread is alive, so a consumer that outlives `Stop` never sees a freed ring. A stopped or disposed predecessor refuses the shutdown drain, so the fallback writes its backlog to its own backend.

### Package wiring

- `Directory.Packages.props`: `Prim` at `[0.2.2]`, and transitive pinning on.
- `NuGet.config`: new, the form of Libs ADR D3. Own ids resolve only from GitHub Packages, with the token in `GITHUB_PACKAGES_TOKEN`. The same file serves the owner's machine, the cloud and hosted CI.
- `Relay.csproj` references `Prim`. The packed `.nuspec` then shows one dependency, `Prim [0.2.2]`.
- `build.yml` and `release.yml`: map the workflow token to `GITHUB_PACKAGES_TOKEN`; `build.yml` runs on Linux and Windows. `release.yml` loses its push steps and its `packages: write` permission.
- Lock files hold the hash of the Prim package published on GitHub Packages; both workflows restore with `--locked-mode`.

An exact pin reaches Relay's consumers. Reply and Journal pin Prim `[0.1.0]` and must move to `[0.2.2]` when they take this Relay version; so must any solution that combines it with Metrics or KStream. The orchestrator tracks that work.

### Documentation

- ADR-11, "Production dependency on Prim", from the Libs template.
- ADR-7 gets a note: the single entry point is now Prim's `NativeBuffer` plus `LazyNativeBuffer`.
- `CLAUDE.md`, `README.md` and `docs/TOPOLOGY.md`: "zero production dependencies" becomes "Prim only", and the type names follow.
- A changelog fragment. The version bump is decided at release.

## Tests

| Concern | Check |
|---|---|
| No copy left | An architecture test fails if `Relay` defines a type named `HfClock`, `ThreadAffinity`, `PaddedLong`, `NativeBuffer`, `SpscRingBuffer` or `MpscRingBuffer` |
| Dependencies | `Relay` references only the BCL and `Prim`; the packed `.nuspec` holds exactly `Prim [0.2.2]` |
| Lazy allocation | Constructing a large `MemorySink<T>` does not make its memory resident (Linux, reads `/proc/self/status`) |
| Footprint | The existing allocation tests, on both counters |
| After `Dispose` | Publishing throws `NullReferenceException`. The S30 shutdown tests cover a consumer that outlives `Stop` and a stopped predecessor |
| Everything else | The existing suite, unchanged except for type names. The two tests of the deleted `ThreadAffinity` go; Prim owns them |

The commit gate stays the one in `CLAUDE.md`. In the cloud, the same `NuGet.config` restores through the environment's read credential.

## Benchmarks

The voting rows stay the 36 of S1.8. One benchmark is added: batch consume with 1, 4 and 32 items, to cover the case the spike missed. Its 3 rows join the quiet-host A/B (S31) under the same rules, because batch 4 read slower with Prim in the cloud.

Cause, found on 2026-12-30 with an in-run A/B (cloud VM, 6 launches, batch 4, ratio to the v1.2.0 code): Prim 0.2.1 reads 1.40. `TryPublishBatch` and `TryConsumeBatch` always made a second `Span.CopyTo` for the wrapped part, and it is empty unless the batch crosses the end of the ring. Skipping it when empty reads 1.10; copying batches of up to 8 items with a loop as well reads 0.88. Batch 32 keeps its gain in both forms. The old fence is not the cause: removing it from the old code changed little. Prim 0.2.2 holds the fix (Prim leaf S4.4), and this branch pins it. Checked on 2026-12-30 with the published 0.2.2 (cloud VM, indicative, order A1 B1 B2 A2 against v1.2.1): batch 1 at 0.29, batch 4 at 0.76 and batch 32 at 0.61, 0 B/op.

## Steps on the owner's machine, postponed to S31

The owner decided on 2026-12-30 to merge first. Until S31 runs, the only timing evidence is from the cloud VM, which is indicative.

1. Prim S4.2 (ring parity), on 0.2.2.
2. Quiet-host A/B: v1.2.1 (same rings as v1.2.0) against this branch, order A1 B1 B2 A2, S1.8 rules. A FAIL needs a fix in a new version, because the merge is already done.
3. Locked restore and the commit gate on Windows: done on a hosted runner, see the plan.

Then: official baselines, tag and feed publish. S31 lists all of these.

## Exit

- The branch passes the commit gate and the `adversarial-reviewer` review.
- The quiet-host A/B is not an exit condition any more: S31 holds it.
- ADR-11 is merged.
