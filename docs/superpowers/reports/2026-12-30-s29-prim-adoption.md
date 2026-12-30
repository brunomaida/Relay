# Implementation Report — s29-prim-adoption

- **Branch:** `refactor/261229-s29-prim-adoption`
- **Range:** `effb4165db0a..HEAD`
- **Período:** 2026-12-29 09:58 → 2026-12-30 20:35
- **Status:** `final`
- **Spec:** [docs/superpowers/specs/2026-12-29-s29-prim-adoption-design.md](../specs/2026-12-29-s29-prim-adoption-design.md)
- **Gerado em:** 2026-12-30 20:35

## Resumo

**S29 Relay adopts Prim: Design**

title: "S29 Relay adopts Prim: Design" type: spec solution: Relay status: approved created: 2026-12-29 Relay deletes its internal copies of the typed rings, the clock, the CPU affinity helper and the native buffer, and references the `Prim` package instead. The byte rings stay in Relay. Roadmap leaf: S29 in the [Relay roadmap](../../roadmap.md). It implements row S5.1 of the Libs roadmap (Libs framework v1 design, §§ 5.6 and 8, in the Libs repository) and unblocks [S28 Relay.Pipes](2026-12-28-s28-relay-pipes-design.md). The same clock, ring and affinity code exists in eight places across the o…

## Solicitação & Spec

### Spec definida

**S29 Relay adopts Prim: Design**

title: "S29 Relay adopts Prim: Design" type: spec solution: Relay status: approved created: 2026-12-29 Relay deletes its internal copies of the typed rings, the clock, the CPU affinity helper and the native buffer, and references the `Prim` package instead. The byte rings stay in Relay. Roadmap leaf: S29 in the [Relay roadmap](../../roadmap.md). It implements row S5.1 of the Libs roadmap (Libs framework v1 design, §§ 5.6 and 8, in the Libs repository) and unblocks [S28 Relay.Pipes](2026-12-28-s28-relay-pipes-design.md). The same clock, ring and affinity code exists in eight places across the o…

[Ver spec completa: `docs/superpowers/specs/2026-12-29-s29-prim-adoption-design.md`](../specs/2026-12-29-s29-prim-adoption-design.md)

## Mudanças

### Added (15)

- `NuGet.config` (+43/-0, config)
- `benchmarks/Relay.Benchmarks/BatchConsumeBenchmarks.cs` (+42/-0, src)
- `benchmarks/Relay.Benchmarks/packages.lock.json` (+269/-0, config)
- `changelog.d/refactor-261229-s29-prim-adoption.md` (+15/-0, doc)
- `docs/superpowers/plans/2026-12-29-s29-prim-adoption.md` (+227/-0, doc)
- `docs/superpowers/reports/2026-12-30-s29-prim-adoption.html` (+845/-0, doc)
- `docs/superpowers/reports/2026-12-30-s29-prim-adoption.md` (+395/-0, doc)
- `docs/superpowers/specs/2026-12-29-s29-prim-adoption-design.md` (+146/-0, test)
- `src/Relay.Sinks.Http/packages.lock.json` (+39/-0, config)
- `src/Relay.Sinks.Observability/packages.lock.json` (+45/-0, config)
- `src/Relay/Memory/LazyNativeBuffer.cs` (+37/-0, src)
- `src/Relay/packages.lock.json` (+33/-0, config)
- `tests/Relay.Tests/ArchitectureTests.cs` (+27/-0, test)
- `tests/Relay.Tests/QueueSinkAfterDisposeTests.cs` (+48/-0, test)
- `tests/Relay.Tests/packages.lock.json` (+159/-0, test)

### Changed (44)

- `.github/workflows/build.yml` (+15/-3, config)
- `.github/workflows/release.yml` (+10/-18, config)
- `CLAUDE.md` (+12/-12, doc)
- `Directory.Packages.props` (+3/-0, config)
- `README.md` (+9/-8, doc)
- `benchmarks/Relay.Benchmarks/Internal/QueueSinkLatencyBenchmark.cs` (+1/-1, src)
- `benchmarks/Relay.Benchmarks/MpscBenchmarks.cs` (+8/-8, src)
- `benchmarks/Relay.Benchmarks/MpscContentionBenchmarks.cs` (+4/-4, src)
- `benchmarks/Relay.Benchmarks/MpscSlotLayoutBenchmarks.cs` (+4/-4, src)
- `benchmarks/Relay.Benchmarks/RingBufferBenchmarks.cs` (+6/-6, src)
- `docs/TOPOLOGY.md` (+23/-24, doc)
- `docs/_index.md` (+5/-4, doc)
- `docs/architecture-decisions.md` (+12/-4, doc)
- `docs/roadmap.config.json` (+7/-0, doc)
- `docs/roadmap.data.json` (+94/-2, doc)
- `docs/roadmap.md` (+1/-0, doc)
- `src/Relay.Sinks.Http/HttpBatchSink.cs` (+1/-1, src)
- `src/Relay/Buffers/MpscByteRingBuffer.cs` (+1/-0, src)
- `src/Relay/Buffers/SpscByteRingBuffer.cs` (+2/-1, src)
- `src/Relay/MpscQueueSink.Packet.cs` (+4/-3, src)
- `src/Relay/MpscQueueSink.cs` (+7/-5, src)
- `src/Relay/Relay.csproj` (+1/-0, build)
- `src/Relay/Sinks/FileSink.cs` (+1/-1, src)
- `src/Relay/Sinks/FileStreamSink.cs` (+1/-1, src)
- `src/Relay/Sinks/MemorySink.Packet.cs` (+1/-1, src)
- `src/Relay/Sinks/MemorySink.cs` (+3/-3, src)
- `src/Relay/Sinks/NamedPipeSink.cs` (+1/-1, src)
- `src/Relay/Sinks/RotatingFileSink.cs` (+1/-1, src)
- `src/Relay/Sinks/TcpSink.Packet.cs` (+1/-1, src)
- `src/Relay/Sinks/TcpSink.cs` (+1/-1, src)
- `src/Relay/Sinks/UdpSink.cs` (+1/-1, src)
- `src/Relay/Sinks/UnixSocketSink.cs` (+1/-1, src)
- `src/Relay/SpscQueueSink.Packet.cs` (+4/-3, src)
- `src/Relay/SpscQueueSink.cs` (+7/-5, src)
- `tests/Relay.Tests/FileStreamSinkCrashTests.cs` (+1/-1, test)
- `tests/Relay.Tests/Memory/AllocationAccountingTests.cs` (+13/-13, test)
- `tests/Relay.Tests/Memory/NativeAllocationGateTests.cs` (+11/-11, test)
- `tests/Relay.Tests/Memory/NativeAllocationSizeTests.cs` (+9/-10, test)
- `tests/Relay.Tests/Memory/NativeSizeProbe.cs` (+2/-2, test)
- `tests/Relay.Tests/MemorySinkTests.cs` (+28/-0, test)
- `tests/Relay.Tests/MpscRingBufferTests.cs` (+13/-13, test)
- `tests/Relay.Tests/MpscThroughputHarness.cs` (+4/-3, test)
- `tests/Relay.Tests/Sinks/RotatingFileSinkTests.cs` (+2/-1, test)
- `tests/Relay.Tests/SpscQueueSinkTests.cs` (+33/-3, test)

### Removed (6)

- `src/Relay/Buffers/MpscRingBuffer.cs` (+0/-185, src)
- `src/Relay/Buffers/SpscRingBuffer.cs` (+0/-208, src)
- `src/Relay/Internal/HfClock.cs` (+0/-13, src)
- `src/Relay/Internal/ThreadAffinity.cs` (+0/-71, src)
- `src/Relay/Memory/NativeBuffer.cs` (+0/-84, src)
- `tests/Relay.Tests/Internal/ThreadAffinityTests.cs` (+0/-78, test)

### Changelog fragment

**refactor/261229-s29-prim-adoption — 2026-12-29:**
- Relay now depends on `Prim`, pinned as `[0.2.2]`: the typed rings, clock, thread affinity and aligned native buffer come from it, and the internal copies are gone ([ADR-11, ADR-12](../docs/architecture-decisions.md)). No public API change. `Relay.Sinks.Http` and `Relay.Sinks.Observability` now list Prim too. Consumers that also reference Prim must pin the same version.
- **Upgrade `Relay`, `Relay.Sinks.Http` and `Relay.Sinks.Observability` together.** The 1.2.x satellites call an internal clock that is gone: on the new `Relay`, their consumer thread stops with `TypeLoadException` at the first flush. NuGet does not report the mismatch.
- A typed queue sink used after `Dispose` now throws `NullReferenceException`; before, it read or wrote freed native memory. A full ring still refuses the item, and a sink whose consumer outlived `Stop` keeps its ring and can still accept items that nobody drains.
- `NuGet.config` resolves the framework packages from GitHub Packages: restore needs `GITHUB_PACKAGES_TOKEN` with `read:packages`. Hosted CI also runs on Windows. It no longer gates or publishes: `release.yml` only packs.
- `BatchConsumeBenchmarks`: publish plus drain of 1, 4 and 32 items.
- [Design](../docs/superpowers/specs/2026-12-29-s29-prim-adoption-design.md) and [plan](../docs/superpowers/plans/2026-12-29-s29-prim-adoption.md) for S29.

## Arquivos tocados

### src (29)

- [`benchmarks/Relay.Benchmarks/BatchConsumeBenchmarks.cs`](../../../benchmarks/Relay.Benchmarks/BatchConsumeBenchmarks.cs) — A (+42/-0)
- [`benchmarks/Relay.Benchmarks/Internal/QueueSinkLatencyBenchmark.cs`](../../../benchmarks/Relay.Benchmarks/Internal/QueueSinkLatencyBenchmark.cs) — M (+1/-1)
- [`benchmarks/Relay.Benchmarks/MpscBenchmarks.cs`](../../../benchmarks/Relay.Benchmarks/MpscBenchmarks.cs) — M (+8/-8)
- [`benchmarks/Relay.Benchmarks/MpscContentionBenchmarks.cs`](../../../benchmarks/Relay.Benchmarks/MpscContentionBenchmarks.cs) — M (+4/-4)
- [`benchmarks/Relay.Benchmarks/MpscSlotLayoutBenchmarks.cs`](../../../benchmarks/Relay.Benchmarks/MpscSlotLayoutBenchmarks.cs) — M (+4/-4)
- [`benchmarks/Relay.Benchmarks/RingBufferBenchmarks.cs`](../../../benchmarks/Relay.Benchmarks/RingBufferBenchmarks.cs) — M (+6/-6)
- [`src/Relay.Sinks.Http/HttpBatchSink.cs`](../../../src/Relay.Sinks.Http/HttpBatchSink.cs) — M (+1/-1)
- [`src/Relay/Buffers/MpscByteRingBuffer.cs`](../../../src/Relay/Buffers/MpscByteRingBuffer.cs) — M (+1/-0)
- `src/Relay/Buffers/MpscRingBuffer.cs` — D (+0/-185)
- [`src/Relay/Buffers/SpscByteRingBuffer.cs`](../../../src/Relay/Buffers/SpscByteRingBuffer.cs) — M (+2/-1)
- `src/Relay/Buffers/SpscRingBuffer.cs` — D (+0/-208)
- `src/Relay/Internal/HfClock.cs` — D (+0/-13)
- `src/Relay/Internal/ThreadAffinity.cs` — D (+0/-71)
- [`src/Relay/Memory/LazyNativeBuffer.cs`](../../../src/Relay/Memory/LazyNativeBuffer.cs) — A (+37/-0)
- `src/Relay/Memory/NativeBuffer.cs` — D (+0/-84)
- [`src/Relay/MpscQueueSink.Packet.cs`](../../../src/Relay/MpscQueueSink.Packet.cs) — M (+4/-3)
- [`src/Relay/MpscQueueSink.cs`](../../../src/Relay/MpscQueueSink.cs) — M (+7/-5)
- [`src/Relay/Sinks/FileSink.cs`](../../../src/Relay/Sinks/FileSink.cs) — M (+1/-1)
- [`src/Relay/Sinks/FileStreamSink.cs`](../../../src/Relay/Sinks/FileStreamSink.cs) — M (+1/-1)
- [`src/Relay/Sinks/MemorySink.Packet.cs`](../../../src/Relay/Sinks/MemorySink.Packet.cs) — M (+1/-1)
- [`src/Relay/Sinks/MemorySink.cs`](../../../src/Relay/Sinks/MemorySink.cs) — M (+3/-3)
- [`src/Relay/Sinks/NamedPipeSink.cs`](../../../src/Relay/Sinks/NamedPipeSink.cs) — M (+1/-1)
- [`src/Relay/Sinks/RotatingFileSink.cs`](../../../src/Relay/Sinks/RotatingFileSink.cs) — M (+1/-1)
- [`src/Relay/Sinks/TcpSink.Packet.cs`](../../../src/Relay/Sinks/TcpSink.Packet.cs) — M (+1/-1)
- [`src/Relay/Sinks/TcpSink.cs`](../../../src/Relay/Sinks/TcpSink.cs) — M (+1/-1)
- [`src/Relay/Sinks/UdpSink.cs`](../../../src/Relay/Sinks/UdpSink.cs) — M (+1/-1)
- [`src/Relay/Sinks/UnixSocketSink.cs`](../../../src/Relay/Sinks/UnixSocketSink.cs) — M (+1/-1)
- [`src/Relay/SpscQueueSink.Packet.cs`](../../../src/Relay/SpscQueueSink.Packet.cs) — M (+4/-3)
- [`src/Relay/SpscQueueSink.cs`](../../../src/Relay/SpscQueueSink.cs) — M (+7/-5)

### test (15)

- [`docs/superpowers/specs/2026-12-29-s29-prim-adoption-design.md`](../specs/2026-12-29-s29-prim-adoption-design.md) — A (+146/-0)
- [`tests/Relay.Tests/ArchitectureTests.cs`](../../../tests/Relay.Tests/ArchitectureTests.cs) — A (+27/-0)
- [`tests/Relay.Tests/FileStreamSinkCrashTests.cs`](../../../tests/Relay.Tests/FileStreamSinkCrashTests.cs) — M (+1/-1)
- `tests/Relay.Tests/Internal/ThreadAffinityTests.cs` — D (+0/-78)
- [`tests/Relay.Tests/Memory/AllocationAccountingTests.cs`](../../../tests/Relay.Tests/Memory/AllocationAccountingTests.cs) — M (+13/-13)
- [`tests/Relay.Tests/Memory/NativeAllocationGateTests.cs`](../../../tests/Relay.Tests/Memory/NativeAllocationGateTests.cs) — M (+11/-11)
- [`tests/Relay.Tests/Memory/NativeAllocationSizeTests.cs`](../../../tests/Relay.Tests/Memory/NativeAllocationSizeTests.cs) — M (+9/-10)
- [`tests/Relay.Tests/Memory/NativeSizeProbe.cs`](../../../tests/Relay.Tests/Memory/NativeSizeProbe.cs) — M (+2/-2)
- [`tests/Relay.Tests/MemorySinkTests.cs`](../../../tests/Relay.Tests/MemorySinkTests.cs) — M (+28/-0)
- [`tests/Relay.Tests/MpscRingBufferTests.cs`](../../../tests/Relay.Tests/MpscRingBufferTests.cs) — M (+13/-13)
- [`tests/Relay.Tests/MpscThroughputHarness.cs`](../../../tests/Relay.Tests/MpscThroughputHarness.cs) — M (+4/-3)
- [`tests/Relay.Tests/QueueSinkAfterDisposeTests.cs`](../../../tests/Relay.Tests/QueueSinkAfterDisposeTests.cs) — A (+48/-0)
- [`tests/Relay.Tests/Sinks/RotatingFileSinkTests.cs`](../../../tests/Relay.Tests/Sinks/RotatingFileSinkTests.cs) — M (+2/-1)
- [`tests/Relay.Tests/SpscQueueSinkTests.cs`](../../../tests/Relay.Tests/SpscQueueSinkTests.cs) — M (+33/-3)
- [`tests/Relay.Tests/packages.lock.json`](../../../tests/Relay.Tests/packages.lock.json) — A (+159/-0)

### doc (12)

- [`CLAUDE.md`](../../../CLAUDE.md) — M (+12/-12)
- [`README.md`](../../../README.md) — M (+9/-8)
- [`changelog.d/refactor-261229-s29-prim-adoption.md`](../../../changelog.d/refactor-261229-s29-prim-adoption.md) — A (+15/-0)
- [`docs/TOPOLOGY.md`](../../TOPOLOGY.md) — M (+23/-24)
- [`docs/_index.md`](../../_index.md) — M (+5/-4)
- [`docs/architecture-decisions.md`](../../architecture-decisions.md) — M (+12/-4)
- [`docs/roadmap.config.json`](../../roadmap.config.json) — M (+7/-0)
- [`docs/roadmap.data.json`](../../roadmap.data.json) — M (+94/-2)
- [`docs/roadmap.md`](../../roadmap.md) — M (+1/-0)
- [`docs/superpowers/plans/2026-12-29-s29-prim-adoption.md`](../plans/2026-12-29-s29-prim-adoption.md) — A (+227/-0)
- [`docs/superpowers/reports/2026-12-30-s29-prim-adoption.html`](2026-12-30-s29-prim-adoption.html) — A (+845/-0)
- [`docs/superpowers/reports/2026-12-30-s29-prim-adoption.md`](2026-12-30-s29-prim-adoption.md) — A (+395/-0)

### config (8)

- [`.github/workflows/build.yml`](../../../.github/workflows/build.yml) — M (+15/-3)
- [`.github/workflows/release.yml`](../../../.github/workflows/release.yml) — M (+10/-18)
- [`Directory.Packages.props`](../../../Directory.Packages.props) — M (+3/-0)
- [`NuGet.config`](../../../NuGet.config) — A (+43/-0)
- [`benchmarks/Relay.Benchmarks/packages.lock.json`](../../../benchmarks/Relay.Benchmarks/packages.lock.json) — A (+269/-0)
- [`src/Relay.Sinks.Http/packages.lock.json`](../../../src/Relay.Sinks.Http/packages.lock.json) — A (+39/-0)
- [`src/Relay.Sinks.Observability/packages.lock.json`](../../../src/Relay.Sinks.Observability/packages.lock.json) — A (+45/-0)
- [`src/Relay/packages.lock.json`](../../../src/Relay/packages.lock.json) — A (+33/-0)

### build (1)

- [`src/Relay/Relay.csproj`](../../../src/Relay/Relay.csproj) — M (+1/-0)

## Arquitetura impactada

**`docs/TOPOLOGY.md` diff:**

```diff
diff --git a/docs/TOPOLOGY.md b/docs/TOPOLOGY.md
index aed4755..24c5785 100644
--- a/docs/TOPOLOGY.md
+++ b/docs/TOPOLOGY.md
@@ -22,7 +22,7 @@ created: 2026-06-11
        │  Flush() / Dispose()         ← abstract lifecycle
        │
        ├── SpscQueueSink<T>  (abstract)
-       │       │  _ring: SpscRingBuffer<T>       ← SPSC lock-free, POH pinned
+       │       │  _ring: SpscRing<T>             ← SPSC lock-free, native memory (Prim)
        │       │  _healthy: volatile bool        ← consumer thread only
        │       │  Prev: DispatchSink<T>?         ← set by SinkChain.To() on fallback nodes
        │       │  IsHealthy => _healthy && !_ring.IsFull
@@ -35,7 +35,7 @@ created: 2026-06-11
        │       └── MmfSink<T>         (sealed)  ← MemoryMappedViewAccessor
        │
        ├── MpscQueueSink<T>  (abstract)
-       │       │  _ring: MpscRingBuffer<T>       ← MPSC lock-free (Log2 FIX #18 layout)
+       │       │  _ring: MpscRing<T>             ← MPSC lock-free (Log2 FIX #18 layout, Prim)
        │       │  Prev: DispatchSink<T>?
        │       │  (same lifecycle API as SpscQueueSink<T>)
        │
@@ -138,8 +138,8 @@ created: 2026-06-11
   │                            ForkSink, MultiSink, Multi2PacketSink<TC1,TC2>,
   │                            FilterSink, NullSink, BatchSink,
   │                            PacketCallback<TState>, PacketReceiver
-  ├── namespace Relay.Buffers  SpscRingBuffer<T>, MpscRingBuffer<T>,
-  │                            SpscByteRingBuffer, MpscByteRingBuffer    [internal]
+  ├── namespace Relay.Buffers  SpscByteRingBuffer, MpscByteRingBuffer    [internal]
+  │                            (SpscRing<T>, MpscRing<T>, PaddedLong: Prim.Buffers)
   ├── namespace Relay.Sinks    FileStreamSink<T>, MmfSink<T>, TcpSink<T>, MemorySink<T>
   │                            FileSink, RotatingFileSink, NamedPipeSink,
   │                            UdpSink, TcpSink, MemorySink, SharedMemorySpscSink,
@@ -152,8 +152,8 @@ created: 2026-06-11
   │                            FilterBinding<THead>                      [packet chain]
   │                            RelayBuilder.From<TState>, FromTcp<TState>,
   │                            FromSharedMemory<TState>, FromNamedPipe<TState>
-  ├── namespace Relay.Memory   RelayMemory, NativeBuffer                 [internal]
-  └── namespace Relay.Internal HfClock, SinkConstraints                 [internal]
+  ├── namespace Relay.Memory   RelayMemory, LazyNativeBuffer             [internal]
+  └── namespace Relay.Internal SinkConstraints                          [internal]
 
   Relay.Sinks.Http.csproj  (src/Relay.Sinks.Http)
   └── namespace Relay.Sinks.Http     HttpBatchSink
@@ -524,10 +524,9 @@ created: 2026-06-11
     _tail.Value - Volatile.Read(_head.Value) >= Capacity
     (read by producer as part of IsHealthy check; no cache used here — cold path)
 
-  Batched-write API (for Multi2Sink with shared mfence):
+  Batched-write API:
     TryReserveTail(out tail) → reserve slot without write (uses _cachedHead)
     WriteSlot(tail, in item) → Unsafe.Add write, no fence
-    Thread.MemoryBarrier()   → single mfence for N writes
     CommitTail(tail)         → Volatile.Write advances tail
 
 
@@ -540,8 +539,8 @@ created: 2026-06-11
     _headCache    ← producer local copy of _head (avoids cross-core reads)
     _head         ← consumer advance
 
-  Typed (MpscRingBuffer<T>):
-    Slot { int Published; T Value } on POH-pinned Slot[].
+  Typed (Prim MpscRing<T>):
+    Native slots, stride 64 + sizeof(T): int Published, then T Value.
     Producer: CAS(_claimedTail, +1) → write slot.Value → Volatile.Write(Published, 1)
     Consumer: Volatile.Read(Published) → copy out T → zero Value →
               Volatile.Write(Published, 0) → advance _head
@@ -686,18 +685,18 @@ created: 2026-06-11
   ┌────────────────────────┬──────────────────────────────────────────────────┐
   │ Primitive              │ Where used                                       │
   ├────────────────────────
```

## Testes

- **Atributos `[Fact]`/`[Theory]` em arquivos de teste tocados:** 50

**Arquivos:**
- [`tests/Relay.Tests/ArchitectureTests.cs`](../../../tests/Relay.Tests/ArchitectureTests.cs)
- [`tests/Relay.Tests/FileStreamSinkCrashTests.cs`](../../../tests/Relay.Tests/FileStreamSinkCrashTests.cs)
- [`tests/Relay.Tests/Memory/AllocationAccountingTests.cs`](../../../tests/Relay.Tests/Memory/AllocationAccountingTests.cs)
- [`tests/Relay.Tests/Memory/NativeAllocationGateTests.cs`](../../../tests/Relay.Tests/Memory/NativeAllocationGateTests.cs)
- [`tests/Relay.Tests/Memory/NativeAllocationSizeTests.cs`](../../../tests/Relay.Tests/Memory/NativeAllocationSizeTests.cs)
- [`tests/Relay.Tests/Memory/NativeSizeProbe.cs`](../../../tests/Relay.Tests/Memory/NativeSizeProbe.cs)
- [`tests/Relay.Tests/MemorySinkTests.cs`](../../../tests/Relay.Tests/MemorySinkTests.cs)
- [`tests/Relay.Tests/MpscRingBufferTests.cs`](../../../tests/Relay.Tests/MpscRingBufferTests.cs)
- [`tests/Relay.Tests/MpscThroughputHarness.cs`](../../../tests/Relay.Tests/MpscThroughputHarness.cs)
- [`tests/Relay.Tests/QueueSinkAfterDisposeTests.cs`](../../../tests/Relay.Tests/QueueSinkAfterDisposeTests.cs)
- [`tests/Relay.Tests/Sinks/RotatingFileSinkTests.cs`](../../../tests/Relay.Tests/Sinks/RotatingFileSinkTests.cs)
- [`tests/Relay.Tests/SpscQueueSinkTests.cs`](../../../tests/Relay.Tests/SpscQueueSinkTests.cs)

## Commits ↔ changelog

- **refactor/261229-s29-prim-adoption — 2026-12-29:** Relay now depends on `Prim`, pinned as `[0.2.2]`: the typed rings, clock, thread affinity and aligned native buffer come from it, and the internal copies are gone ([ADR-11, ADR-12](../docs/architecture-decisions.md)). No public API change. `Relay.Sinks.Http` and `Relay.Sinks.Observability` now list Prim too. Consumers that also reference Prim must pin the same version.
  - [`c314929`](https://github.com/brunomaida/Relay/commit/c31492979496f71289dedfc9c8addaa0515c4124) docs(S29): reserve the roadmap leaf for the Prim adoption
  - [`ad93896`](https://github.com/brunomaida/Relay/commit/ad938967e88a5c9fc4a06b58b58e4c57b4f5532e) docs(S29): propose the Prim adoption design
  - [`a4ceece`](https://github.com/brunomaida/Relay/commit/a4ceece9d37c0461bd23aff0e0006c369abbeb62) docs(S29): approve the design and add the implementation plan
  - [`7dad1e2`](https://github.com/brunomaida/Relay/commit/7dad1e227df628baf7a7778c3505bb8f6ff11fa8) chore: regenerate docs index and roadmap data
  - [`ab0e51d`](https://github.com/brunomaida/Relay/commit/ab0e51dfc9b11d546104cea415e89bcc947214af) refactor(S29): take the clock and affinity from Prim (S29 Task 1)
  - [`06b377c`](https://github.com/brunomaida/Relay/commit/06b377c29b23d81373a75f498bb242f8c12e67a4) refactor(S29): take the typed rings from Prim (S29 Task 2)
  - [`0c998df`](https://github.com/brunomaida/Relay/commit/0c998df588b3b2de8bb7c787798198c620c28b73) refactor(S29): take the aligned native buffer from Prim (S29 Task 3)
  - [`5b05671`](https://github.com/brunomaida/Relay/commit/5b0567100dcbf585d8e3c333aa87196c08b3e7c3) docs(S29): record the Prim dependency (S29 Task 5)
  - [`93da0c8`](https://github.com/brunomaida/Relay/commit/93da0c8f3d79457dcd5a57699f8845ce34f6133c) chore: regenerate docs index and roadmap data
  - [`80e9c69`](https://github.com/brunomaida/Relay/commit/80e9c694ab147b3747d92c64553d3a5a1424ee92) docs(S29): fit ADR-7 to its budget and amend it in place
  - [`c63310a`](https://github.com/brunomaida/Relay/commit/c63310a0ff93bfdea422af9c75df79b8365dfe77) chore: regenerate docs index and roadmap data
  - [`d93004a`](https://github.com/brunomaida/Relay/commit/d93004ad5176754ffc30e169f7f45566b33f84e9) docs(S28): restore the roadmap row changed by mistake
  - [`f9a33f7`](https://github.com/brunomaida/Relay/commit/f9a33f7f1a1560c7f5daf5625061f63c0827c806) docs(S29): implementation report
  - [`bc55cfc`](https://github.com/brunomaida/Relay/commit/bc55cfcc827fc43de39d5b81b24a89fea3d047b9) chore: regenerate docs index and roadmap data
  - [`e7ce3d1`](https://github.com/brunomaida/Relay/commit/e7ce3d1d1c677a6f1ef1508d80c700c17e9da489) ci(S29): restore Prim from GitHub Packages on hosted runners
  - [`2ad5062`](https://github.com/brunomaida/Relay/commit/2ad5062cc2e76742d718f75d328211811145cc51) build(S29): lock packages to the published Prim 0.2.1
  - [`79a6e0c`](https://github.com/brunomaida/Relay/commit/79a6e0c218d49877042b96e95ff1849258c9a995) docs(S29): record the Prim publish and the lock files
  - [`2b9b01a`](https://github.com/brunomaida/Relay/commit/2b9b01a44e590eeb24d780fa32f50e0b450d9542) chore: regenerate docs index and roadmap data
  - [`885c7f7`](https://github.com/brunomaida/Relay/commit/885c7f70183001f4e40f6d74e35fe07bf000603b) docs(S29): record the hosted Windows gate and drop the branch trigger
  - [`70470e4`](https://github.com/brunomaida/Relay/commit/70470e49de6f2236064b94ffb3b36601678d8abb) chore: regenerate docs index and roadmap data
  - [`9a65933`](https://github.com/brunomaida/Relay/commit/9a6593350212aa97a72facb60567bafc224339a4) merge: develop 1.2.1 into refactor/261229-s29-prim-adoption; NuGet.config moves to GitHub Packages
  - [`348dac7`](https://github.com/brunomaida/Relay/commit/348dac73f2b775b118747f8a4c61e2f4d6269273) chore: regenerate docs index and roadmap data
  - [`e304ade`](https://github.com/brunomaida/Relay/commit/e304ade9252388959912676839f7162e3513dd6a) docs(S29): align docs with 1.2.1 and the GitHub Packages feed; drop the temporary CI trigger
  - [`47e0fc4`](https://github.com/brunomaida/Relay/commit/47e0fc4a679d242035d6ee8f158116c1f9f3db72) docs(S29): regenerate the implementation report after the merge
  - [`b6d880e`](https://github.com/brunomaida/Relay/commit/b6d880ebb649419f91246a9973f207b2f3960be1) chore: regenerate docs index and roadmap data
  - [`72e86f0`](https://github.com/brunomaida/Relay/commit/72e86f04a08996b2d197b83ef3492630db66e6c7) docs(S29): shorten the release step
  - [`89a4467`](https://github.com/brunomaida/Relay/commit/89a44679bb668ba13d045ec21d51d863100d1310) docs(S29): record that Prim becomes public
  - [`d3e67cb`](https://github.com/brunomaida/Relay/commit/d3e67cb7feb68eeccdb1d1fa77b65b712c366618) chore: regenerate docs index and roadmap data
  - [`a431310`](https://github.com/brunomaida/Relay/commit/a4313103baa3ca899df5ed14ed9072daa8c7e483) docs(S29): Prim is public
  - [`ce96fa0`](https://github.com/brunomaida/Relay/commit/ce96fa0ee33f0c96d2b73ed02af42aff5fb503d1) chore: regenerate docs index and roadmap data
  - [`9fbff36`](https://github.com/brunomaida/Relay/commit/9fbff36d17a3e6a74c0b2c1efa3569fcd91be33d) build(S29): pin Prim 0.2.2 and lock to the published package
  - [`4ee4132`](https://github.com/brunomaida/Relay/commit/4ee41327f2b4a03b97e9f43575db01e6d8dc3abc) docs(S29): record the batch A/B on Prim 0.2.2
- **refactor/261229-s29-prim-adoption — 2026-12-29:** **Upgrade `Relay`, `Relay.Sinks.Http` and `Relay.Sinks.Observability` together.** The 1.2.x satellites call an internal clock that is gone: on the new `Relay`, their consumer thread stops with `TypeLoadException` at the first flush. NuGet does not report the mismatch.
  - [`ab0e51d`](https://github.com/brunomaida/Relay/commit/ab0e51dfc9b11d546104cea415e89bcc947214af) refactor(S29): take the clock and affinity from Prim (S29 Task 1)
  - [`f9a33f7`](https://github.com/brunomaida/Relay/commit/f9a33f7f1a1560c7f5daf5625061f63c0827c806) docs(S29): implementation report
  - [`9a65933`](https://github.com/brunomaida/Relay/commit/9a6593350212aa97a72facb60567bafc224339a4) merge: develop 1.2.1 into refactor/261229-s29-prim-adoption; NuGet.config moves to GitHub Packages
  - [`47e0fc4`](https://github.com/brunomaida/Relay/commit/47e0fc4a679d242035d6ee8f158116c1f9f3db72) docs(S29): regenerate the implementation report after the merge
  - [`89a4467`](https://github.com/brunomaida/Relay/commit/89a44679bb668ba13d045ec21d51d863100d1310) docs(S29): record that Prim becomes public
- **refactor/261229-s29-prim-adoption — 2026-12-29:** A typed queue sink used after `Dispose` now throws `NullReferenceException`; before, it read or wrote freed native memory. A full ring still refuses the item, and a sink whose consumer outlived `Stop` keeps its ring and can still accept items that nobody drains.
  - [`06b377c`](https://github.com/brunomaida/Relay/commit/06b377c29b23d81373a75f498bb242f8c12e67a4) refactor(S29): take the typed rings from Prim (S29 Task 2)
  - [`0c998df`](https://github.com/brunomaida/Relay/commit/0c998df588b3b2de8bb7c787798198c620c28b73) refactor(S29): take the aligned native buffer from Prim (S29 Task 3)
  - [`80e9c69`](https://github.com/brunomaida/Relay/commit/80e9c694ab147b3747d92c64553d3a5a1424ee92) docs(S29): fit ADR-7 to its budget and amend it in place
  - [`47e0fc4`](https://github.com/brunomaida/Relay/commit/47e0fc4a679d242035d6ee8f158116c1f9f3db72) docs(S29): regenerate the implementation report after the merge
  - [`89a4467`](https://github.com/brunomaida/Relay/commit/89a44679bb668ba13d045ec21d51d863100d1310) docs(S29): record that Prim becomes public
- **refactor/261229-s29-prim-adoption — 2026-12-29:** `NuGet.config` resolves the framework packages from GitHub Packages: restore needs `GITHUB_PACKAGES_TOKEN` with `read:packages`. Hosted CI also runs on Windows. It no longer gates or publishes: `release.yml` only packs.
  - [`ab0e51d`](https://github.com/brunomaida/Relay/commit/ab0e51dfc9b11d546104cea415e89bcc947214af) refactor(S29): take the clock and affinity from Prim (S29 Task 1)
  - [`06b377c`](https://github.com/brunomaida/Relay/commit/06b377c29b23d81373a75f498bb242f8c12e67a4) refactor(S29): take the typed rings from Prim (S29 Task 2)
  - [`0c998df`](https://github.com/brunomaida/Relay/commit/0c998df588b3b2de8bb7c787798198c620c28b73) refactor(S29): take the aligned native buffer from Prim (S29 Task 3)
  - [`d93004a`](https://github.com/brunomaida/Relay/commit/d93004ad5176754ffc30e169f7f45566b33f84e9) docs(S28): restore the roadmap row changed by mistake
  - [`e7ce3d1`](https://github.com/brunomaida/Relay/commit/e7ce3d1d1c677a6f1ef1508d80c700c17e9da489) ci(S29): restore Prim from GitHub Packages on hosted runners
  - [`2ad5062`](https://github.com/brunomaida/Relay/commit/2ad5062cc2e76742d718f75d328211811145cc51) build(S29): lock packages to the published Prim 0.2.1
  - [`885c7f7`](https://github.com/brunomaida/Relay/commit/885c7f70183001f4e40f6d74e35fe07bf000603b) docs(S29): record the hosted Windows gate and drop the branch trigger
  - [`9a65933`](https://github.com/brunomaida/Relay/commit/9a6593350212aa97a72facb60567bafc224339a4) merge: develop 1.2.1 into refactor/261229-s29-prim-adoption; NuGet.config moves to GitHub Packages
  - [`e304ade`](https://github.com/brunomaida/Relay/commit/e304ade9252388959912676839f7162e3513dd6a) docs(S29): align docs with 1.2.1 and the GitHub Packages feed; drop the temporary CI trigger
  - [`72e86f0`](https://github.com/brunomaida/Relay/commit/72e86f04a08996b2d197b83ef3492630db66e6c7) docs(S29): shorten the release step
- **refactor/261229-s29-prim-adoption — 2026-12-29:** `BatchConsumeBenchmarks`: publish plus drain of 1, 4 and 32 items.
  - [`79a6e0c`](https://github.com/brunomaida/Relay/commit/79a6e0c218d49877042b96e95ff1849258c9a995) docs(S29): record the Prim publish and the lock files
- **refactor/261229-s29-prim-adoption — 2026-12-29:** [Design](../docs/superpowers/specs/2026-12-29-s29-prim-adoption-design.md) and [plan](../docs/superpowers/plans/2026-12-29-s29-prim-adoption.md) for S29.
  - [`c314929`](https://github.com/brunomaida/Relay/commit/c31492979496f71289dedfc9c8addaa0515c4124) docs(S29): reserve the roadmap leaf for the Prim adoption
  - [`ad93896`](https://github.com/brunomaida/Relay/commit/ad938967e88a5c9fc4a06b58b58e4c57b4f5532e) docs(S29): propose the Prim adoption design
  - [`a4ceece`](https://github.com/brunomaida/Relay/commit/a4ceece9d37c0461bd23aff0e0006c369abbeb62) docs(S29): approve the design and add the implementation plan
  - [`7dad1e2`](https://github.com/brunomaida/Relay/commit/7dad1e227df628baf7a7778c3505bb8f6ff11fa8) chore: regenerate docs index and roadmap data
  - [`ab0e51d`](https://github.com/brunomaida/Relay/commit/ab0e51dfc9b11d546104cea415e89bcc947214af) refactor(S29): take the clock and affinity from Prim (S29 Task 1)
  - [`06b377c`](https://github.com/brunomaida/Relay/commit/06b377c29b23d81373a75f498bb242f8c12e67a4) refactor(S29): take the typed rings from Prim (S29 Task 2)
  - [`0c998df`](https://github.com/brunomaida/Relay/commit/0c998df588b3b2de8bb7c787798198c620c28b73) refactor(S29): take the aligned native buffer from Prim (S29 Task 3)
  - [`1dfa699`](https://github.com/brunomaida/Relay/commit/1dfa69921187ed3e0036b5b132caf1a5f620e323) test(S29): benchmark small batch consumes (S29 Task 4)
  - [`5b05671`](https://github.com/brunomaida/Relay/commit/5b0567100dcbf585d8e3c333aa87196c08b3e7c3) docs(S29): record the Prim dependency (S29 Task 5)
  - [`93da0c8`](https://github.com/brunomaida/Relay/commit/93da0c8f3d79457dcd5a57699f8845ce34f6133c) chore: regenerate docs index and roadmap data
  - [`80e9c69`](https://github.com/brunomaida/Relay/commit/80e9c694ab147b3747d92c64553d3a5a1424ee92) docs(S29): fit ADR-7 to its budget and amend it in place
  - [`28efcbf`](https://github.com/brunomaida/Relay/commit/28efcbfd92df236ac2bd8e1b8b30d0d99c1149aa) fix(S29): address the whole-branch review
  - [`c63310a`](https://github.com/brunomaida/Relay/commit/c63310a0ff93bfdea422af9c75df79b8365dfe77) chore: regenerate docs index and roadmap data
  - [`d93004a`](https://github.com/brunomaida/Relay/commit/d93004ad5176754ffc30e169f7f45566b33f84e9) docs(S28): restore the roadmap row changed by mistake
  - [`f9a33f7`](https://github.com/brunomaida/Relay/commit/f9a33f7f1a1560c7f5daf5625061f63c0827c806) docs(S29): implementation report
  - [`bc55cfc`](https://github.com/brunomaida/Relay/commit/bc55cfcc827fc43de39d5b81b24a89fea3d047b9) chore: regenerate docs index and roadmap data
  - [`e7ce3d1`](https://github.com/brunomaida/Relay/commit/e7ce3d1d1c677a6f1ef1508d80c700c17e9da489) ci(S29): restore Prim from GitHub Packages on hosted runners
  - [`2ad5062`](https://github.com/brunomaida/Relay/commit/2ad5062cc2e76742d718f75d328211811145cc51) build(S29): lock packages to the published Prim 0.2.1
  - [`79a6e0c`](https://github.com/brunomaida/Relay/commit/79a6e0c218d49877042b96e95ff1849258c9a995) docs(S29): record the Prim publish and the lock files
  - [`2b9b01a`](https://github.com/brunomaida/Relay/commit/2b9b01a44e590eeb24d780fa32f50e0b450d9542) chore: regenerate docs index and roadmap data
  - [`885c7f7`](https://github.com/brunomaida/Relay/commit/885c7f70183001f4e40f6d74e35fe07bf000603b) docs(S29): record the hosted Windows gate and drop the branch trigger
  - [`70470e4`](https://github.com/brunomaida/Relay/commit/70470e49de6f2236064b94ffb3b36601678d8abb) chore: regenerate docs index and roadmap data
  - [`9a65933`](https://github.com/brunomaida/Relay/commit/9a6593350212aa97a72facb60567bafc224339a4) merge: develop 1.2.1 into refactor/261229-s29-prim-adoption; NuGet.config moves to GitHub Packages
  - [`348dac7`](https://github.com/brunomaida/Relay/commit/348dac73f2b775b118747f8a4c61e2f4d6269273) chore: regenerate docs index and roadmap data
  - [`4eb5c49`](https://github.com/brunomaida/Relay/commit/4eb5c49e42509813a0e9b90caf5680898aa9f5e6) ci: run on the S29 branch (temporary)
  - [`e304ade`](https://github.com/brunomaida/Relay/commit/e304ade9252388959912676839f7162e3513dd6a) docs(S29): align docs with 1.2.1 and the GitHub Packages feed; drop the temporary CI trigger
  - [`47e0fc4`](https://github.com/brunomaida/Relay/commit/47e0fc4a679d242035d6ee8f158116c1f9f3db72) docs(S29): regenerate the implementation report after the merge
  - [`b6d880e`](https://github.com/brunomaida/Relay/commit/b6d880ebb649419f91246a9973f207b2f3960be1) chore: regenerate docs index and roadmap data
  - [`72e86f0`](https://github.com/brunomaida/Relay/commit/72e86f04a08996b2d197b83ef3492630db66e6c7) docs(S29): shorten the release step
  - [`89a4467`](https://github.com/brunomaida/Relay/commit/89a44679bb668ba13d045ec21d51d863100d1310) docs(S29): record that Prim becomes public
  - [`d3e67cb`](https://github.com/brunomaida/Relay/commit/d3e67cb7feb68eeccdb1d1fa77b65b712c366618) chore: regenerate docs index and roadmap data
  - [`a431310`](https://github.com/brunomaida/Relay/commit/a4313103baa3ca899df5ed14ed9072daa8c7e483) docs(S29): Prim is public
  - [`ce96fa0`](https://github.com/brunomaida/Relay/commit/ce96fa0ee33f0c96d2b73ed02af42aff5fb503d1) chore: regenerate docs index and roadmap data
  - [`9fbff36`](https://github.com/brunomaida/Relay/commit/9fbff36d17a3e6a74c0b2c1efa3569fcd91be33d) build(S29): pin Prim 0.2.2 and lock to the published package
  - [`4ee4132`](https://github.com/brunomaida/Relay/commit/4ee41327f2b4a03b97e9f43575db01e6d8dc3abc) docs(S29): record the batch A/B on Prim 0.2.2

### Todos os commits

- [`c314929`](https://github.com/brunomaida/Relay/commit/c31492979496f71289dedfc9c8addaa0515c4124) docs(S29): reserve the roadmap leaf for the Prim adoption
- [`ad93896`](https://github.com/brunomaida/Relay/commit/ad938967e88a5c9fc4a06b58b58e4c57b4f5532e) docs(S29): propose the Prim adoption design
- [`a4ceece`](https://github.com/brunomaida/Relay/commit/a4ceece9d37c0461bd23aff0e0006c369abbeb62) docs(S29): approve the design and add the implementation plan
- [`7dad1e2`](https://github.com/brunomaida/Relay/commit/7dad1e227df628baf7a7778c3505bb8f6ff11fa8) chore: regenerate docs index and roadmap data
- [`ab0e51d`](https://github.com/brunomaida/Relay/commit/ab0e51dfc9b11d546104cea415e89bcc947214af) refactor(S29): take the clock and affinity from Prim (S29 Task 1)
- [`06b377c`](https://github.com/brunomaida/Relay/commit/06b377c29b23d81373a75f498bb242f8c12e67a4) refactor(S29): take the typed rings from Prim (S29 Task 2)
- [`0c998df`](https://github.com/brunomaida/Relay/commit/0c998df588b3b2de8bb7c787798198c620c28b73) refactor(S29): take the aligned native buffer from Prim (S29 Task 3)
- [`1dfa699`](https://github.com/brunomaida/Relay/commit/1dfa69921187ed3e0036b5b132caf1a5f620e323) test(S29): benchmark small batch consumes (S29 Task 4)
- [`5b05671`](https://github.com/brunomaida/Relay/commit/5b0567100dcbf585d8e3c333aa87196c08b3e7c3) docs(S29): record the Prim dependency (S29 Task 5)
- [`93da0c8`](https://github.com/brunomaida/Relay/commit/93da0c8f3d79457dcd5a57699f8845ce34f6133c) chore: regenerate docs index and roadmap data
- [`80e9c69`](https://github.com/brunomaida/Relay/commit/80e9c694ab147b3747d92c64553d3a5a1424ee92) docs(S29): fit ADR-7 to its budget and amend it in place
- [`28efcbf`](https://github.com/brunomaida/Relay/commit/28efcbfd92df236ac2bd8e1b8b30d0d99c1149aa) fix(S29): address the whole-branch review
- [`c63310a`](https://github.com/brunomaida/Relay/commit/c63310a0ff93bfdea422af9c75df79b8365dfe77) chore: regenerate docs index and roadmap data
- [`d93004a`](https://github.com/brunomaida/Relay/commit/d93004ad5176754ffc30e169f7f45566b33f84e9) docs(S28): restore the roadmap row changed by mistake
- [`f9a33f7`](https://github.com/brunomaida/Relay/commit/f9a33f7f1a1560c7f5daf5625061f63c0827c806) docs(S29): implementation report
- [`bc55cfc`](https://github.com/brunomaida/Relay/commit/bc55cfcc827fc43de39d5b81b24a89fea3d047b9) chore: regenerate docs index and roadmap data
- [`e7ce3d1`](https://github.com/brunomaida/Relay/commit/e7ce3d1d1c677a6f1ef1508d80c700c17e9da489) ci(S29): restore Prim from GitHub Packages on hosted runners
- [`2ad5062`](https://github.com/brunomaida/Relay/commit/2ad5062cc2e76742d718f75d328211811145cc51) build(S29): lock packages to the published Prim 0.2.1
- [`79a6e0c`](https://github.com/brunomaida/Relay/commit/79a6e0c218d49877042b96e95ff1849258c9a995) docs(S29): record the Prim publish and the lock files
- [`2b9b01a`](https://github.com/brunomaida/Relay/commit/2b9b01a44e590eeb24d780fa32f50e0b450d9542) chore: regenerate docs index and roadmap data
- [`885c7f7`](https://github.com/brunomaida/Relay/commit/885c7f70183001f4e40f6d74e35fe07bf000603b) docs(S29): record the hosted Windows gate and drop the branch trigger
- [`70470e4`](https://github.com/brunomaida/Relay/commit/70470e49de6f2236064b94ffb3b36601678d8abb) chore: regenerate docs index and roadmap data
- [`9a65933`](https://github.com/brunomaida/Relay/commit/9a6593350212aa97a72facb60567bafc224339a4) merge: develop 1.2.1 into refactor/261229-s29-prim-adoption; NuGet.config moves to GitHub Packages
- [`348dac7`](https://github.com/brunomaida/Relay/commit/348dac73f2b775b118747f8a4c61e2f4d6269273) chore: regenerate docs index and roadmap data
- [`4eb5c49`](https://github.com/brunomaida/Relay/commit/4eb5c49e42509813a0e9b90caf5680898aa9f5e6) ci: run on the S29 branch (temporary)
- [`e304ade`](https://github.com/brunomaida/Relay/commit/e304ade9252388959912676839f7162e3513dd6a) docs(S29): align docs with 1.2.1 and the GitHub Packages feed; drop the temporary CI trigger
- [`47e0fc4`](https://github.com/brunomaida/Relay/commit/47e0fc4a679d242035d6ee8f158116c1f9f3db72) docs(S29): regenerate the implementation report after the merge
- [`b6d880e`](https://github.com/brunomaida/Relay/commit/b6d880ebb649419f91246a9973f207b2f3960be1) chore: regenerate docs index and roadmap data
- [`72e86f0`](https://github.com/brunomaida/Relay/commit/72e86f04a08996b2d197b83ef3492630db66e6c7) docs(S29): shorten the release step
- [`89a4467`](https://github.com/brunomaida/Relay/commit/89a44679bb668ba13d045ec21d51d863100d1310) docs(S29): record that Prim becomes public
- [`d3e67cb`](https://github.com/brunomaida/Relay/commit/d3e67cb7feb68eeccdb1d1fa77b65b712c366618) chore: regenerate docs index and roadmap data
- [`a431310`](https://github.com/brunomaida/Relay/commit/a4313103baa3ca899df5ed14ed9072daa8c7e483) docs(S29): Prim is public
- [`ce96fa0`](https://github.com/brunomaida/Relay/commit/ce96fa0ee33f0c96d2b73ed02af42aff5fb503d1) chore: regenerate docs index and roadmap data
- [`9fbff36`](https://github.com/brunomaida/Relay/commit/9fbff36d17a3e6a74c0b2c1efa3569fcd91be33d) build(S29): pin Prim 0.2.2 and lock to the published package
- [`4ee4132`](https://github.com/brunomaida/Relay/commit/4ee41327f2b4a03b97e9f43575db01e6d8dc3abc) docs(S29): record the batch A/B on Prim 0.2.2

## Custo (tokens + tempo)

_Sem sessões Claude detectadas no range._
