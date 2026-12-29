# Implementation Report — s29-prim-adoption

- **Branch:** `refactor/261229-s29-prim-adoption`
- **Range:** `7348de01c894..HEAD`
- **Período:** 2026-12-29 09:58 → 2026-12-29 10:33
- **Status:** `final`
- **Spec:** [docs/superpowers/specs/2026-12-29-s29-prim-adoption-design.md](../specs/2026-12-29-s29-prim-adoption-design.md)
- **Gerado em:** 2026-12-29 10:33

## Resumo

**S29 Relay adopts Prim: Design**

title: "S29 Relay adopts Prim: Design" type: spec solution: Relay status: approved created: 2026-12-29 Relay deletes its internal copies of the typed rings, the clock, the CPU affinity helper and the native buffer, and references the `Prim` package instead. The byte rings stay in Relay. Roadmap leaf: S29 in the [Relay roadmap](../../roadmap.md). It implements row S5.1 of the Libs roadmap (Libs framework v1 design, §§ 5.6 and 8, in the Libs repository) and unblocks [S28 Relay.Pipes](2026-12-28-s28-relay-pipes-design.md). The same clock, ring and affinity code exists in eight places across the o…

## Solicitação & Spec

### Spec definida

**S29 Relay adopts Prim: Design**

title: "S29 Relay adopts Prim: Design" type: spec solution: Relay status: approved created: 2026-12-29 Relay deletes its internal copies of the typed rings, the clock, the CPU affinity helper and the native buffer, and references the `Prim` package instead. The byte rings stay in Relay. Roadmap leaf: S29 in the [Relay roadmap](../../roadmap.md). It implements row S5.1 of the Libs roadmap (Libs framework v1 design, §§ 5.6 and 8, in the Libs repository) and unblocks [S28 Relay.Pipes](2026-12-28-s28-relay-pipes-design.md). The same clock, ring and affinity code exists in eight places across the o…

[Ver spec completa: `docs/superpowers/specs/2026-12-29-s29-prim-adoption-design.md`](../specs/2026-12-29-s29-prim-adoption-design.md)

## Mudanças

### Added (8)

- `NuGet.config` (+37/-0, config)
- `benchmarks/Relay.Benchmarks/BatchConsumeBenchmarks.cs` (+42/-0, src)
- `changelog.d/refactor-261229-s29-prim-adoption.md` (+16/-0, doc)
- `docs/superpowers/plans/2026-12-29-s29-prim-adoption.md` (+223/-0, doc)
- `docs/superpowers/specs/2026-12-29-s29-prim-adoption-design.md` (+146/-0, test)
- `src/Relay/Memory/LazyNativeBuffer.cs` (+37/-0, src)
- `tests/Relay.Tests/ArchitectureTests.cs` (+27/-0, test)
- `tests/Relay.Tests/QueueSinkAfterDisposeTests.cs` (+137/-0, test)

### Changed (44)

- `.github/workflows/build.yml` (+2/-0, config)
- `.github/workflows/release.yml` (+2/-16, config)
- `CLAUDE.md` (+12/-12, doc)
- `Directory.Packages.props` (+2/-0, config)
- `README.md` (+10/-9, doc)
- `benchmarks/Relay.Benchmarks/Internal/QueueSinkLatencyBenchmark.cs` (+1/-1, src)
- `benchmarks/Relay.Benchmarks/MpscBenchmarks.cs` (+8/-8, src)
- `benchmarks/Relay.Benchmarks/MpscContentionBenchmarks.cs` (+4/-4, src)
- `benchmarks/Relay.Benchmarks/MpscSlotLayoutBenchmarks.cs` (+4/-4, src)
- `benchmarks/Relay.Benchmarks/RingBufferBenchmarks.cs` (+6/-6, src)
- `docs/TOPOLOGY.md` (+22/-23, doc)
- `docs/_index.md` (+3/-2, doc)
- `docs/architecture-decisions.md` (+8/-4, doc)
- `docs/roadmap.config.json` (+7/-0, doc)
- `docs/roadmap.data.json` (+56/-7, doc)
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
- Relay now depends on `Prim`, pinned as `[0.2.1]`: the typed rings, clock, thread affinity and aligned native buffer come from it, and the internal copies are gone ([ADR-11](../docs/architecture-decisions.md)). No public API change. `Relay.Sinks.Http` and `Relay.Sinks.Observability` now list Prim too. Consumers that also reference Prim must pin the same version.
- **Upgrade `Relay`, `Relay.Sinks.Http` and `Relay.Sinks.Observability` together.** The 1.2.0 satellites call an internal clock that is gone: on the new `Relay`, their consumer thread stops with `TypeLoadException` at the first flush. NuGet does not report the mismatch.
- A typed queue sink used after `Dispose` now throws `NullReferenceException`, except a full SPSC ring, which still refuses the item. Before, it read or wrote freed native memory.
- Dispose fallbacks before the head. A fallback that drains to a disposed predecessor stops with `NullReferenceException` and loses its backlog; before, it wrote to freed memory.
- Hosted CI no longer gates or publishes: `build.yml` cannot restore Prim until a remote feed exists, and `release.yml` only packs.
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

### test (14)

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
- [`tests/Relay.Tests/QueueSinkAfterDisposeTests.cs`](../../../tests/Relay.Tests/QueueSinkAfterDisposeTests.cs) — A (+137/-0)
- [`tests/Relay.Tests/Sinks/RotatingFileSinkTests.cs`](../../../tests/Relay.Tests/Sinks/RotatingFileSinkTests.cs) — M (+2/-1)
- [`tests/Relay.Tests/SpscQueueSinkTests.cs`](../../../tests/Relay.Tests/SpscQueueSinkTests.cs) — M (+33/-3)

### doc (10)

- [`CLAUDE.md`](../../../CLAUDE.md) — M (+12/-12)
- [`README.md`](../../../README.md) — M (+10/-9)
- [`changelog.d/refactor-261229-s29-prim-adoption.md`](../../../changelog.d/refactor-261229-s29-prim-adoption.md) — A (+16/-0)
- [`docs/TOPOLOGY.md`](../../TOPOLOGY.md) — M (+22/-23)
- [`docs/_index.md`](../../_index.md) — M (+3/-2)
- [`docs/architecture-decisions.md`](../../architecture-decisions.md) — M (+8/-4)
- [`docs/roadmap.config.json`](../../roadmap.config.json) — M (+7/-0)
- [`docs/roadmap.data.json`](../../roadmap.data.json) — M (+56/-7)
- [`docs/roadmap.md`](../../roadmap.md) — M (+1/-0)
- [`docs/superpowers/plans/2026-12-29-s29-prim-adoption.md`](../plans/2026-12-29-s29-prim-adoption.md) — A (+223/-0)

### config (4)

- [`.github/workflows/build.yml`](../../../.github/workflows/build.yml) — M (+2/-0)
- [`.github/workflows/release.yml`](../../../.github/workflows/release.yml) — M (+2/-16)
- [`Directory.Packages.props`](../../../Directory.Packages.props) — M (+2/-0)
- [`NuGet.config`](../../../NuGet.config) — A (+37/-0)

### build (1)

- [`src/Relay/Relay.csproj`](../../../src/Relay/Relay.csproj) — M (+1/-0)

## Arquitetura impactada

**`docs/TOPOLOGY.md` diff:**

```diff
diff --git a/docs/TOPOLOGY.md b/docs/TOPOLOGY.md
index cecbdd4..2fe2f83 100644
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
@@ -513,10 +513,9 @@ created: 2026-06-11
     _tail.Value - Volatile.Read(_head.Value) >= Capacity
     (read by producer as part of IsHealthy check; no cache used here — cold path)
 
-  Batched-write API (for Multi2Sink with shared mfence):
+  Batched-write API:
     TryReserveTail(out tail) → reserve slot without write (uses _cachedHead)
     WriteSlot(tail, in item) → Unsafe.Add write, no fence
-    Thread.MemoryBarrier()   → single mfence for N writes
     CommitTail(tail)         → Volatile.Write advances tail
 
 
@@ -529,8 +528,8 @@ created: 2026-06-11
     _headCache    ← producer local copy of _head (avoids cross-core reads)
     _head         ← consumer advance
 
-  Typed (MpscRingBuffer<T>):
-    Slot { int Published; T Value } on POH-pinned Slot[].
+  Typed (Prim MpscRing<T>):
+    Native slots, stride 64 + sizeof(T): int Published, then T Value.
     Producer: CAS(_claimedTail, +1) → write slot.Value → Volatile.Write(Published, 1)
     Consumer: Volatile.Read(Published) → copy out T → zero Value →
               Volatile.Write(Published, 0) → advance _head
@@ -675,15 +674,15 @@ created: 2026-06-11
   ┌────────────────────────┬──────────────────────────────────────────────────┐
   │ Primitive              │ Where used                                       │
   ├────────────────────────
```

## Testes

- **Atributos `[Fact]`/`[Theory]` em arquivos de teste tocados:** 53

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

- **refactor/261229-s29-prim-adoption — 2026-12-29:** Relay now depends on `Prim`, pinned as `[0.2.1]`: the typed rings, clock, thread affinity and aligned native buffer come from it, and the internal copies are gone ([ADR-11](../docs/architecture-decisions.md)). No public API change. `Relay.Sinks.Http` and `Relay.Sinks.Observability` now list Prim too. Consumers that also reference Prim must pin the same version.
  - [`c314929`](https://github.com/brunomaida/relay/commit/c31492979496f71289dedfc9c8addaa0515c4124) docs(S29): reserve the roadmap leaf for the Prim adoption
  - [`ad93896`](https://github.com/brunomaida/relay/commit/ad938967e88a5c9fc4a06b58b58e4c57b4f5532e) docs(S29): propose the Prim adoption design
  - [`a4ceece`](https://github.com/brunomaida/relay/commit/a4ceece9d37c0461bd23aff0e0006c369abbeb62) docs(S29): approve the design and add the implementation plan
  - [`7dad1e2`](https://github.com/brunomaida/relay/commit/7dad1e227df628baf7a7778c3505bb8f6ff11fa8) chore: regenerate docs index and roadmap data
  - [`ab0e51d`](https://github.com/brunomaida/relay/commit/ab0e51dfc9b11d546104cea415e89bcc947214af) refactor(S29): take the clock and affinity from Prim (S29 Task 1)
  - [`06b377c`](https://github.com/brunomaida/relay/commit/06b377c29b23d81373a75f498bb242f8c12e67a4) refactor(S29): take the typed rings from Prim (S29 Task 2)
  - [`0c998df`](https://github.com/brunomaida/relay/commit/0c998df588b3b2de8bb7c787798198c620c28b73) refactor(S29): take the aligned native buffer from Prim (S29 Task 3)
  - [`5b05671`](https://github.com/brunomaida/relay/commit/5b0567100dcbf585d8e3c333aa87196c08b3e7c3) docs(S29): record the Prim dependency (S29 Task 5)
  - [`93da0c8`](https://github.com/brunomaida/relay/commit/93da0c8f3d79457dcd5a57699f8845ce34f6133c) chore: regenerate docs index and roadmap data
  - [`80e9c69`](https://github.com/brunomaida/relay/commit/80e9c694ab147b3747d92c64553d3a5a1424ee92) docs(S29): fit ADR-7 to its budget and amend it in place
  - [`c63310a`](https://github.com/brunomaida/relay/commit/c63310a0ff93bfdea422af9c75df79b8365dfe77) chore: regenerate docs index and roadmap data
  - [`d93004a`](https://github.com/brunomaida/relay/commit/d93004ad5176754ffc30e169f7f45566b33f84e9) docs(S28): restore the roadmap row changed by mistake
- **refactor/261229-s29-prim-adoption — 2026-12-29:** **Upgrade `Relay`, `Relay.Sinks.Http` and `Relay.Sinks.Observability` together.** The 1.2.0 satellites call an internal clock that is gone: on the new `Relay`, their consumer thread stops with `TypeLoadException` at the first flush. NuGet does not report the mismatch.
  - [`ab0e51d`](https://github.com/brunomaida/relay/commit/ab0e51dfc9b11d546104cea415e89bcc947214af) refactor(S29): take the clock and affinity from Prim (S29 Task 1)
- **refactor/261229-s29-prim-adoption — 2026-12-29:** A typed queue sink used after `Dispose` now throws `NullReferenceException`, except a full SPSC ring, which still refuses the item. Before, it read or wrote freed native memory.
  - [`06b377c`](https://github.com/brunomaida/relay/commit/06b377c29b23d81373a75f498bb242f8c12e67a4) refactor(S29): take the typed rings from Prim (S29 Task 2)
  - [`0c998df`](https://github.com/brunomaida/relay/commit/0c998df588b3b2de8bb7c787798198c620c28b73) refactor(S29): take the aligned native buffer from Prim (S29 Task 3)
- **refactor/261229-s29-prim-adoption — 2026-12-29:** Dispose fallbacks before the head. A fallback that drains to a disposed predecessor stops with `NullReferenceException` and loses its backlog; before, it wrote to freed memory.
  - [`80e9c69`](https://github.com/brunomaida/relay/commit/80e9c694ab147b3747d92c64553d3a5a1424ee92) docs(S29): fit ADR-7 to its budget and amend it in place
- **refactor/261229-s29-prim-adoption — 2026-12-29:** Hosted CI no longer gates or publishes: `build.yml` cannot restore Prim until a remote feed exists, and `release.yml` only packs.
  - [`c314929`](https://github.com/brunomaida/relay/commit/c31492979496f71289dedfc9c8addaa0515c4124) docs(S29): reserve the roadmap leaf for the Prim adoption
  - [`ad93896`](https://github.com/brunomaida/relay/commit/ad938967e88a5c9fc4a06b58b58e4c57b4f5532e) docs(S29): propose the Prim adoption design
  - [`ab0e51d`](https://github.com/brunomaida/relay/commit/ab0e51dfc9b11d546104cea415e89bcc947214af) refactor(S29): take the clock and affinity from Prim (S29 Task 1)
  - [`06b377c`](https://github.com/brunomaida/relay/commit/06b377c29b23d81373a75f498bb242f8c12e67a4) refactor(S29): take the typed rings from Prim (S29 Task 2)
  - [`0c998df`](https://github.com/brunomaida/relay/commit/0c998df588b3b2de8bb7c787798198c620c28b73) refactor(S29): take the aligned native buffer from Prim (S29 Task 3)
  - [`5b05671`](https://github.com/brunomaida/relay/commit/5b0567100dcbf585d8e3c333aa87196c08b3e7c3) docs(S29): record the Prim dependency (S29 Task 5)
  - [`d93004a`](https://github.com/brunomaida/relay/commit/d93004ad5176754ffc30e169f7f45566b33f84e9) docs(S28): restore the roadmap row changed by mistake
- **refactor/261229-s29-prim-adoption — 2026-12-29:** `BatchConsumeBenchmarks`: publish plus drain of 1, 4 and 32 items.
  - [`c314929`](https://github.com/brunomaida/relay/commit/c31492979496f71289dedfc9c8addaa0515c4124) docs(S29): reserve the roadmap leaf for the Prim adoption
  - [`ad93896`](https://github.com/brunomaida/relay/commit/ad938967e88a5c9fc4a06b58b58e4c57b4f5532e) docs(S29): propose the Prim adoption design
  - [`a4ceece`](https://github.com/brunomaida/relay/commit/a4ceece9d37c0461bd23aff0e0006c369abbeb62) docs(S29): approve the design and add the implementation plan
  - [`7dad1e2`](https://github.com/brunomaida/relay/commit/7dad1e227df628baf7a7778c3505bb8f6ff11fa8) chore: regenerate docs index and roadmap data
  - [`ab0e51d`](https://github.com/brunomaida/relay/commit/ab0e51dfc9b11d546104cea415e89bcc947214af) refactor(S29): take the clock and affinity from Prim (S29 Task 1)
  - [`06b377c`](https://github.com/brunomaida/relay/commit/06b377c29b23d81373a75f498bb242f8c12e67a4) refactor(S29): take the typed rings from Prim (S29 Task 2)
  - [`0c998df`](https://github.com/brunomaida/relay/commit/0c998df588b3b2de8bb7c787798198c620c28b73) refactor(S29): take the aligned native buffer from Prim (S29 Task 3)
  - [`1dfa699`](https://github.com/brunomaida/relay/commit/1dfa69921187ed3e0036b5b132caf1a5f620e323) test(S29): benchmark small batch consumes (S29 Task 4)
  - [`5b05671`](https://github.com/brunomaida/relay/commit/5b0567100dcbf585d8e3c333aa87196c08b3e7c3) docs(S29): record the Prim dependency (S29 Task 5)
  - [`93da0c8`](https://github.com/brunomaida/relay/commit/93da0c8f3d79457dcd5a57699f8845ce34f6133c) chore: regenerate docs index and roadmap data
  - [`80e9c69`](https://github.com/brunomaida/relay/commit/80e9c694ab147b3747d92c64553d3a5a1424ee92) docs(S29): fit ADR-7 to its budget and amend it in place
  - [`28efcbf`](https://github.com/brunomaida/relay/commit/28efcbfd92df236ac2bd8e1b8b30d0d99c1149aa) fix(S29): address the whole-branch review
  - [`c63310a`](https://github.com/brunomaida/relay/commit/c63310a0ff93bfdea422af9c75df79b8365dfe77) chore: regenerate docs index and roadmap data
  - [`d93004a`](https://github.com/brunomaida/relay/commit/d93004ad5176754ffc30e169f7f45566b33f84e9) docs(S28): restore the roadmap row changed by mistake
- **refactor/261229-s29-prim-adoption — 2026-12-29:** [Design](../docs/superpowers/specs/2026-12-29-s29-prim-adoption-design.md) and [plan](../docs/superpowers/plans/2026-12-29-s29-prim-adoption.md) for S29.
  - [`c314929`](https://github.com/brunomaida/relay/commit/c31492979496f71289dedfc9c8addaa0515c4124) docs(S29): reserve the roadmap leaf for the Prim adoption
  - [`ad93896`](https://github.com/brunomaida/relay/commit/ad938967e88a5c9fc4a06b58b58e4c57b4f5532e) docs(S29): propose the Prim adoption design
  - [`a4ceece`](https://github.com/brunomaida/relay/commit/a4ceece9d37c0461bd23aff0e0006c369abbeb62) docs(S29): approve the design and add the implementation plan
  - [`7dad1e2`](https://github.com/brunomaida/relay/commit/7dad1e227df628baf7a7778c3505bb8f6ff11fa8) chore: regenerate docs index and roadmap data
  - [`ab0e51d`](https://github.com/brunomaida/relay/commit/ab0e51dfc9b11d546104cea415e89bcc947214af) refactor(S29): take the clock and affinity from Prim (S29 Task 1)
  - [`06b377c`](https://github.com/brunomaida/relay/commit/06b377c29b23d81373a75f498bb242f8c12e67a4) refactor(S29): take the typed rings from Prim (S29 Task 2)
  - [`0c998df`](https://github.com/brunomaida/relay/commit/0c998df588b3b2de8bb7c787798198c620c28b73) refactor(S29): take the aligned native buffer from Prim (S29 Task 3)
  - [`1dfa699`](https://github.com/brunomaida/relay/commit/1dfa69921187ed3e0036b5b132caf1a5f620e323) test(S29): benchmark small batch consumes (S29 Task 4)
  - [`5b05671`](https://github.com/brunomaida/relay/commit/5b0567100dcbf585d8e3c333aa87196c08b3e7c3) docs(S29): record the Prim dependency (S29 Task 5)
  - [`93da0c8`](https://github.com/brunomaida/relay/commit/93da0c8f3d79457dcd5a57699f8845ce34f6133c) chore: regenerate docs index and roadmap data
  - [`80e9c69`](https://github.com/brunomaida/relay/commit/80e9c694ab147b3747d92c64553d3a5a1424ee92) docs(S29): fit ADR-7 to its budget and amend it in place
  - [`28efcbf`](https://github.com/brunomaida/relay/commit/28efcbfd92df236ac2bd8e1b8b30d0d99c1149aa) fix(S29): address the whole-branch review
  - [`c63310a`](https://github.com/brunomaida/relay/commit/c63310a0ff93bfdea422af9c75df79b8365dfe77) chore: regenerate docs index and roadmap data
  - [`d93004a`](https://github.com/brunomaida/relay/commit/d93004ad5176754ffc30e169f7f45566b33f84e9) docs(S28): restore the roadmap row changed by mistake

### Todos os commits

- [`c314929`](https://github.com/brunomaida/relay/commit/c31492979496f71289dedfc9c8addaa0515c4124) docs(S29): reserve the roadmap leaf for the Prim adoption
- [`ad93896`](https://github.com/brunomaida/relay/commit/ad938967e88a5c9fc4a06b58b58e4c57b4f5532e) docs(S29): propose the Prim adoption design
- [`a4ceece`](https://github.com/brunomaida/relay/commit/a4ceece9d37c0461bd23aff0e0006c369abbeb62) docs(S29): approve the design and add the implementation plan
- [`7dad1e2`](https://github.com/brunomaida/relay/commit/7dad1e227df628baf7a7778c3505bb8f6ff11fa8) chore: regenerate docs index and roadmap data
- [`ab0e51d`](https://github.com/brunomaida/relay/commit/ab0e51dfc9b11d546104cea415e89bcc947214af) refactor(S29): take the clock and affinity from Prim (S29 Task 1)
- [`06b377c`](https://github.com/brunomaida/relay/commit/06b377c29b23d81373a75f498bb242f8c12e67a4) refactor(S29): take the typed rings from Prim (S29 Task 2)
- [`0c998df`](https://github.com/brunomaida/relay/commit/0c998df588b3b2de8bb7c787798198c620c28b73) refactor(S29): take the aligned native buffer from Prim (S29 Task 3)
- [`1dfa699`](https://github.com/brunomaida/relay/commit/1dfa69921187ed3e0036b5b132caf1a5f620e323) test(S29): benchmark small batch consumes (S29 Task 4)
- [`5b05671`](https://github.com/brunomaida/relay/commit/5b0567100dcbf585d8e3c333aa87196c08b3e7c3) docs(S29): record the Prim dependency (S29 Task 5)
- [`93da0c8`](https://github.com/brunomaida/relay/commit/93da0c8f3d79457dcd5a57699f8845ce34f6133c) chore: regenerate docs index and roadmap data
- [`80e9c69`](https://github.com/brunomaida/relay/commit/80e9c694ab147b3747d92c64553d3a5a1424ee92) docs(S29): fit ADR-7 to its budget and amend it in place
- [`28efcbf`](https://github.com/brunomaida/relay/commit/28efcbfd92df236ac2bd8e1b8b30d0d99c1149aa) fix(S29): address the whole-branch review
- [`c63310a`](https://github.com/brunomaida/relay/commit/c63310a0ff93bfdea422af9c75df79b8365dfe77) chore: regenerate docs index and roadmap data
- [`d93004a`](https://github.com/brunomaida/relay/commit/d93004ad5176754ffc30e169f7f45566b33f84e9) docs(S28): restore the roadmap row changed by mistake

## Custo (tokens + tempo)

_Sem sessões Claude detectadas no range._
