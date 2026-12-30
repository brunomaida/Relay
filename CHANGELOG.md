# Changelog

Todas as alterações relevantes do projeto Relay são documentadas aqui.  
Formato baseado em [Keep a Changelog](https://keepachangelog.com/pt-BR/1.1.0/).

---

## [Unreleased]

## [1.2.1] - 2026-12-30

### Added

- Linux cloud benchmark reference (S27): two `linux-cloud` rounds, 207 cases each, of `develop` at `5a28711`, and its [report](docs/reports/2026-12-26-s27-linux-cloud-bench.md). ([chore-261225-s27-linux-cloud-bench](changelog.d/archived/1.2.1/chore-261225-s27-linux-cloud-bench.md))
- Approved [design](docs/superpowers/specs/2026-12-28-s28-relay-pipes-design.md) and [plan](docs/superpowers/plans/2026-12-28-s28-relay-pipes.md) for `Relay.Pipes` (S28): a named-pipe broadcast sink and a reconnecting reader. No product code; execution waits for Libs S5.1. ([docs-261228-s28-relay-pipes-design](changelog.d/archived/1.2.1/docs-261228-s28-relay-pipes-design.md))

### Changed

- Roadmap tracker moved to project mode: its config now lives in `docs/roadmap.config.json` and the built `docs/roadmap.data.json` + `docs/roadmap.html` are committed, so `pr-precheck` Check 8 can verify tracker freshness per branch. Regenerated `docs/_index.md`, which still linked the removed release-skills design spec. ([chore-260924-roadmap-project-mode](changelog.d/archived/1.2.1/chore-260924-roadmap-project-mode.md))
- `docs/bench-methodology.md` v2 adds the non-gated `linux-cloud` tag; the Windows gate is unchanged. ([chore-261225-s27-linux-cloud-bench](changelog.d/archived/1.2.1/chore-261225-s27-linux-cloud-bench.md))
- `docs\architecture-decisions.md` rewritten to the new ADR convention (PR #21, commit `860ee8e`): bytes-first cut, English-only, single-tag date discipline; `docs\architecture-decisions-archive.md` created alongside it, empty — ADR-1 through ADR-8 were all live at the time, so no entries were archived. Fragment added retroactively — PR #21 merged without one. ([docs-260917-0-adr-convention-migration](changelog.d/archived/1.2.1/docs-260917-0-adr-convention-migration.md))
- `README.md`: removed the instruction to append an AI-attribution suffix to commit messages; added `UnixSocketSink`, `SharedMemorySpscSink` (with its `[Obsolete]` `SharedMemorySink` alias) and `Memory/NativeBuffer` to the source-layout table, type hierarchy and concrete-sink list. ([docs-260921-5-doc-sync](changelog.d/archived/1.2.1/docs-260921-5-doc-sync.md))
- `docs\TOPOLOGY.md`: added `UnixSocketSink` and `SharedMemorySpscSink` to the `PacketSink` hierarchy, namespace list, concrete-sink detail and threading tables (the type previously listed there, `SharedMemorySink`, is an `[Obsolete]` shim). ([docs-260921-5-doc-sync](changelog.d/archived/1.2.1/docs-260921-5-doc-sync.md))
- `docs\architecture-decisions.md`: added ADR-9 (SHM wire protocol, single producer) and ADR-10 (Http/Observability assembly split), retroactive and citing sources; unrecorded rationale is marked as such. ([docs-260921-5-doc-sync](changelog.d/archived/1.2.1/docs-260921-5-doc-sync.md))
- `docs\roadmap.md`: repointed S14, S20, S22 to files that exist (`2026-07-02-hot-path-audit-relay.md`, `changelog.d\archived\1.0.5\260611-doc-taxonomy.md`, `2026-07-02-resource-cost-map-relay.md`); cleared S12's spec cell (file never committed). ([docs-260921-5-doc-sync](changelog.d/archived/1.2.1/docs-260921-5-doc-sync.md))
- The S27 implementation report has frontmatter and working relative links. ([docs-261226-linux-bench-doc-metadata](changelog.d/archived/1.2.1/docs-261226-linux-bench-doc-metadata.md))
- The S27 bench report and plan have status `implemented`; no number changed. ([docs-261226-linux-bench-doc-metadata](changelog.d/archived/1.2.1/docs-261226-linux-bench-doc-metadata.md))
- `bench-history.md` has frontmatter and a link to the methodology; `bench-report render` drops both and `retrofit_docs.py` puts them back. ([docs-261226-linux-bench-doc-metadata](changelog.d/archived/1.2.1/docs-261226-linux-bench-doc-metadata.md))
- Added SWAN flow tests under `tests/Relay.Tests/SwanRoutes/` for the frozen SWAN hot routes of Relay (SWAN S5.5d): one test per route builds the route's own sink chain, calls its first code hop in the body and asserts the exit's effect (file bytes, deleted files, peer-received frames, HTTP batches, predicate decisions). Deadline-gated hops (backend recovery, drain to `Prev`) are driven by their condition; every wait is a bounded, asserted `SpinWait.SpinUntil`, including after each `Stop`. ([feature-261125-swan-hot-route-proofs](changelog.d/archived/1.2.1/feature-261125-swan-hot-route-proofs.md))
- 41 of the 48 listed routes are linked in `.swan/swan.links.json` (34 new tests, 7 existing tests linked as-is); 7 routes carry owner-signed H3 exclusions (5 type-level `ForkSink`/`MultiSink` hops, 2 exits whose write is unreachable after the consumer's final `FlushBackend`). ([feature-261125-swan-hot-route-proofs](changelog.d/archived/1.2.1/feature-261125-swan-hot-route-proofs.md))
- Committed the `.swan/` v2 slice of Relay as a byte copy of the SWAN fixture. ([feature-261125-swan-hot-route-proofs](changelog.d/archived/1.2.1/feature-261125-swan-hot-route-proofs.md))
- At shutdown a fallback no longer moves its backlog into a `ForkSink`, `MultiSink`, `Multi2Sink`, `Multi2PacketSink`, `MemorySink` or `SharedMemorySpscSink` predecessor. ([fix-261230-s30-queue-sink-shutdown](changelog.d/archived/1.2.1/fix-261230-s30-queue-sink-shutdown.md))
- `README.md`, `docs/TOPOLOGY.md`: the `Prev` drain runs at shutdown only, never on recovery; every queue sink needs its own `Start()`; producers stop first, then the sinks from last to first. Examples 1, 2, 3, 4 and 6 fixed; `DrainTo` limits stated. ([fix-261230-s30-queue-sink-shutdown](changelog.d/archived/1.2.1/fix-261230-s30-queue-sink-shutdown.md))
- Standardized legacy R-prefixed roadmap ids to the cross-project S-prefixed grammar (S<n>) (brunomaida/claude-config#64) in `docs/roadmap.md`, `docs/roadmap.config.json` (members, releases and aliases) and `changelog.d/docs-260921-5-doc-sync.md`. The `docs/roadmap.config.json` `tree` phase-group ids are a separate grouping namespace, not covered by this id map, and were left untouched. Regenerated `docs/_index.md` via `retrofit_docs.py` (pre-existing staleness, unrelated to the rename). ([refactor-260924-24-roadmap-id-standard](changelog.d/archived/1.2.1/refactor-260924-24-roadmap-id-standard.md))
- Declared Relay's performance tiers for the banned-api hooks (S26): `.claude/config/path-tiers.json` marks `src/` as hot; seven lines outside the `Enqueue → Accept` path (four consumer idle `Thread.Sleep`, the default `_utcNow` clock and two LINQ calls in `RotatingFileSink`) carry `// [cold-path]`. `CLAUDE.md` § Tier and `docs/TOPOLOGY.md` § Assembly Roles state the same scope. ([refactor-261218-path-tiers](changelog.d/archived/1.2.1/refactor-261218-path-tiers.md))

### Fixed

- Queue sinks (typed and packet, SPSC and MPSC): the shutdown drain to `Prev` could run forever when `Prev` was full or a `ForkSink`, because refused items came back through `Prev.Next`. `Stop` then timed out, and in the typed sinks `Dispose` freed the native ring under the live consumer: an uncatchable `AccessViolationException`. Present in the published 1.2.0. The drain now ends at the first refusal or at the `Stop` deadline. ([fix-261230-s30-queue-sink-shutdown](changelog.d/archived/1.2.1/fix-261230-s30-queue-sink-shutdown.md))
- Typed queue sinks: `Dispose` keeps the native ring while the consumer thread is alive; a later `Dispose` frees it. ([fix-261230-s30-queue-sink-shutdown](changelog.d/archived/1.2.1/fix-261230-s30-queue-sink-shutdown.md))
- The backlog of a fallback was lost when `Prev` had already stopped, or was a `MultiSink`, `Multi2Sink`, `MemorySink` or `HttpBatchSink`/`SeqSink` whose last request failed. The fallback now writes those items to its own backend. ([fix-261230-s30-queue-sink-shutdown](changelog.d/archived/1.2.1/fix-261230-s30-queue-sink-shutdown.md))
- An exception from the final `FlushBackend` or `DisposeBackend` ended the process. It now goes to `ConsumerException`, and `DisposeBackend` always runs. ([fix-261230-s30-queue-sink-shutdown](changelog.d/archived/1.2.1/fix-261230-s30-queue-sink-shutdown.md))

## [1.2.0] - 2026-08-20

### Docs
- CLAUDE.md hygiene: Project Layout tree replaced with a pointer to `docs/TOPOLOGY.md` (tree had drifted ~20 files stale); removed the stale Phase-1 `Status` section (SinkChainBuilder, SinkChain.Packet.cs, ForkSink.Packet.cs all shipped) while preserving the still-true MPSC-no-concrete-backends note; deduplicated the two conflicting commit-gate lines down to the `Relay.sln --filter` gate; collapsed the duplicated Model Routing section to a pointer at global `fact-workflow-and-planning`; fixed provenance tag on the Multi2/Multi BDN claim (previously cited MultiEnqueue/MultiPacketEnqueue bench-history, which measures 3.25/3.38 ns, not the documented 3.31/3.18 ns) to cite `docs/reports/2026-07-02-resource-cost-map-relay.md` instead.

### Perf
- N/A — documentation only

### Added
- `Relay.Memory.NativeBuffer` (internal): single sanctioned entry point for `NativeMemory.*` calls under `src\Relay`. Exposes only single-argument-shape members — `AllocZeroedAligned(byteCount, alignment = 64)` / `FreeAligned(ptr, byteCount)` for the aligned family, `AllocZeroed(byteCount)` / `Free(ptr, byteCount)` for the unaligned family, `Clear(ptr, byteCount)` for post-construction zeroing — plus `[ThreadStatic]` outstanding-bytes counters (`AlignedBytesOutstanding`, `UnalignedBytesOutstanding`) incremented/decremented by the wrappers. Guards against the `NativeMemory.AllocZeroed`/`Alloc` 2-arg overload confusion (`(elementCount, elementSize)`, not `(bytes, alignment)`) that shipped a production leak in a sibling project (Wave issue #136, 406MB→38MB after fix).
- Native-allocation footprint tests (`tests\Relay.Tests\Memory\NativeAllocationSizeTests.cs`): oracle-based (`_msize`/`_aligned_msize` via `ucrtbase.dll`) assertions that `SpscRingBuffer<T>`, `MpscRingBuffer<T>`, `MemorySink<T>`, and `MemorySink` (packet) allocate exactly the expected byte count, across multiple payload sizes and capacities, plus a regression test for the exact Wave bug shape (swapped `byteCount`/`alignment` arguments) and a non-power-of-two alignment rejection test.
- Allocation-accounting tests (`tests\Relay.Tests\Memory\AllocationAccountingTests.cs`): assert `NativeBuffer`'s outstanding-bytes counters return to zero after `Dispose()` (aligned and unaligned families) and, via a same-thread reflection-invoked call, after the `MemorySink<T>` finalizer body runs. The finalizer test validates free-path routing only — the counters are `[ThreadStatic]`, so they are not expected to reconcile under genuine GC-driven finalization, which runs on a separate finalizer thread from the one that allocated.
- Self-proving source-scan gate (`tests\Relay.Tests\Memory\NativeAllocationGateTests.cs`): `NativeMemory_IsNotCalledOutsideNativeBuffer` scans every `.cs` file under `src\Relay` and fails if any file other than `NativeBuffer.cs` contains a `NativeMemory.` token outside comments/XML-doc. Backed by positive-control fixtures (`Detector_FlagsKnownViolationFixture`, `Detector_FlagsUsingStaticImportFixture`) proving the detector actually fires, and negative-control fixtures (`Detector_IgnoresXmlDocReferences`, `Detector_FlagsRealCallButNotAdjacentXmlDoc`) proving it doesn't false-positive on `<see cref="NativeMemory...">` doc references.

### Changed
- Migrated all 4 production `NativeMemory.*` call sites (`SpscRingBuffer<T>`, `MpscRingBuffer<T>`, `MemorySink<T>`, `MemorySink` (packet)) plus `MpscRingBuffer.Reset()`'s `Clear` call to route through `NativeBuffer`. Behavior-preserving for all sites except `MemorySink` (packet) — see below.
- `MemorySink` (packet, `src\Relay\Sinks\MemorySink.Packet.cs`, default capacity 4 MiB): now zeroes its buffer at construction via `NativeBuffer.AllocZeroedAligned`, where it previously did not (`NativeMemory.AlignedAlloc` never zeroes). Recorded as an explicit exception in `docs\architecture-decisions.md` (2026-08-20 entry) — accepted because construction is one-time init, not steady-state hot path, and is beneficial here since this sink's first writes happen during a failure event.

### Docs
- `docs\architecture-decisions.md`: new entry for the bug class, why `NativeBuffer` deliberately omits relational alignment/byteCount validation, and the `MemorySink` (packet) zeroing ruling above.
- `docs\bench-methodology.md`: note that `[MemoryDiagnoser]` cannot detect `NativeMemory` over-allocation, and why footprint coverage lives in `Relay.Tests` instead.
- `docs\TOPOLOGY.md` and `CLAUDE.md`: add `NativeBuffer` to the `Relay.Memory` namespace entry alongside `RelayMemory`.

### Perf
- N/A — all 4 migrated call sites are constructor/`Reset()`/dispose-path only (ring/sink allocation and teardown), never on the `Enqueue`→`Accept` hot path. No BDN re-run required.

### Fixed
- `Probe_Calibration_ReportsSaneSizeForKnownAllocation` test asserted the Windows-only `ucrtbase.dll` oracle always calibrates, failing on non-Windows CI. Gated to Windows-only via `WindowsOracleFactAttribute`.

---

## [1.1.0] - 2026-07-03

### Changed
- Version alignment release across the `libs` solution (Relay, Log2, Reddy, Schedule, KStream) — no functional changes since v1.0.5.

---

## [1.0.5] - 2026-07-02

### Fixed

- `FileStreamSink<T>`: prevent consumer thread crash on sustained backend failure — reset `_bufferPos` on `IOException` in `FlushBuffer`; null the disposed `_stream` reference in `TryRecoverBackend` after a failed reopen.
- `MemorySink<T>`: add a finalizer as a safety net against native-memory leaks when `Dispose()` is omitted; `Dispose()` remains the primary release path via `GC.SuppressFinalize`.

### Perf

- `PacketSink._dropCount` moved to a 128-byte explicit-layout padded struct, removing false sharing between the Interlocked-incremented counter and adjacent `Next`/`PropagateAfterAccept` fields.
- `RotatingFileSink.ShouldRotate`: RDTSC sampling (`HfClock.NowTicks`) throttled from every record to 1-in-256 via a counter mask.
- `MpscByteRingBuffer.TryPeek`: wrap-padding skip rewritten from a recursive call to an iterative loop, restoring JIT inlining eligibility at call sites.

### Docs

- Doc-taxonomy: frontmatter on primordials, `docs/_index.md` hub, relative cross-links (fact-doc-structure).

---

## [1.0.4] - 2026-05-28

### Added

- Circular ring topology test suite (`PureSinkRingTests`, `BackendSinkRingTests`, `SaturationTests`, `ReceiverSinkRingTests`) — multi-hop ring scenarios with 30s stress + 5s warmup windows.
- `CircularThroughputPerfTests` — steady-state throughput benchmarks for circular ring topologies.
- `MpscThroughputHarness` — JIT warmup run before MPSC perf measurements.
- `RingTopology`, `RingNode`, `RingTestReport` — shared helpers for ring test infrastructure.

---

## [1.0.3] - 2026-05-26

### Added

- `PacketCallback<TState>` delegate — zero-alloc span-compatible callback; sidesteps `Action<ReadOnlySpan<byte>>` C# restriction; static-lambda dispatch eliminates closure allocation.
- `PacketReceiver` abstract base — passive receiver hierarchy (caller's loop drives via `Poll()`); optional `Next: PacketSink?` forward-chain.
- `UdpReceiver<TState>` (hot path) — non-blocking `Poll()` via `Socket.Poll(0, SelectRead)`; `stackalloc byte[1432]` per call (MTU-safe, cache-hot, zero GC); configurable kernel RX buffer (default 1 MB).
- `TcpReceiver<TState>` (management-plane) — blocking `Accept()`; non-blocking at frame boundaries, may block mid-frame on TCP segmentation; POH-pinned buffer pre-touched per fTL TcpGateway; wire format `[4B BE length][payload]` matching `TcpSink`/`NamedPipeSink`.
- `SharedMemorySpscReceiver<TState>` (hot path) — Windows-only SPSC ring consumer; matches `SharedMemorySpscSink` wire format (Log2 protocol: 128-byte header, BE length-prefixed frames, ring-wrapped); `Volatile.Read/Write` on indices.
- `NamedPipeReceiver<TState>` (management-plane) — synchronous named-pipe reader compatible with `NamedPipeSink`; `WaitForConnection()` once, then `Poll()` from management thread.
- `RelayBuilder.From<TState>` / `FromTcp<TState>` / `FromSharedMemory<TState>` / `FromNamedPipe<TState>` factory methods.

### Fixed

- `TcpReceiver<TState>.Poll` / `NamedPipeReceiver<TState>.Poll`: on invalid frame length (≤0 or > buffer), tear down the underlying stream/pipe and throw `InvalidDataException` instead of silently leaving the wire mid-frame. Subsequent `Poll()` returns `false`; the caller restarts the session. (Audit F0.)
- `SharedMemorySpscReceiver<TState>` ctor: validate `SHM_MAGIC` (`0x4C473200`); throw `InvalidDataException` on mismatch instead of accepting a foreign/uninitialised MMF. (Audit F0b.)
- `SharedMemorySpscReceiver<TState>.Poll`: throw `InvalidDataException` on invalid frame length instead of returning `false` without advancing `_readIndex` (which caused an infinite re-read stall). (Audit F0b.)
- `TcpReceiver<TState>` XML doc: removed misleading "non-blocking poll" wording; documents non-blocking at frame boundaries + possible mid-frame block on TCP segmentation (matches `NamedPipeReceiver` management-plane wording). No behavioural change. (Audit F1.)
- `NamedPipeReceiver<TState>`: removed POH-pinned 4-byte `_header` field; `Poll` uses `Span<byte> header = stackalloc byte[4]` instead, mirroring `TcpReceiver`. One fewer per-instance pinned object. (Audit F3.)

### Perf

- Hot-path audit (post v1.0.2 back-merge) — 27 dimensions across the receiver delta. Report: `docs/reports/2026-05-26-hot-path-audit-receivers.md`. Resource cost map: `docs/reports/2026-05-26-resource-cost-map-receivers.md`. Verdict: PASS — zero allocations on the hot path; correctness bugs F0/F0b/F1/F3 closed in the same release.
- First BDN harness for receivers (`benchmarks/Relay.Benchmarks/Receivers/`). Measured on Intel i7-12700 / .NET 9.0.14:
  - `SharedMemorySpscReceiver.Poll_Empty`: 0.66 ns / 0 B.
  - `SharedMemorySpscReceiver.Roundtrip_PerFrame` (sink Enqueue + receiver Poll): 20.7 ns @ 64 B, 24.3 ns @ 256 B, 38.4 ns @ 1 KiB / 0 B.
  - `UdpReceiver.Poll_Empty`: 858 ns (syscall-bound, `Socket.Poll(0, SelectRead)`) / 0 B.
  - `UdpReceiver.Roundtrip_PerFrame` (loopback send + receive, 128 B): 4.69 µs / 0 B receiver path (72 B sender-side `UdpClient.Send` alloc).
- Receiver fast paths preserve project invariants: `[AggressiveInlining]` on `Poll`; `stackalloc` for ephemeral spans; POH-pinned buffers pre-touched in ctor; no LINQ, no `async`, no `lock`.

---

## [1.0.2] - 2026-05-25

### Added

- `SpscQueueSink<T>` / `MpscQueueSink<T>`: opt-in `threadPriority` and `affinityCpu` constructor parameters — enables consumer-thread priority control and CPU pinning for reduced scheduling jitter on shared/multi-tenant machines. Default: `BelowNormal`, no pinning. Best-effort: pin failure is silent.
- `RotatingFileSink`: optional `fileNameFormat` constructor parameter — custom filename patterns with `{0}` (prefix), `{1}` (date), `{2}` (seq). Defaults to `DefaultFileNameFormat` (`{0}-{1:yyyyMMdd}.{2:D4}.log`).

### Fixed

- `RotatingFileSink`: inject `Func<DateTime>? utcNow` — removes `DateTime.UtcNow` from all production methods. Default factory `(static () => DateTime.UtcNow)` is a static lambda (no closure). Called only at construction and rotation events (cold path); `ShouldRotate` predicate unaffected.
- `RotatingFileSink`: anchor day-boundary detection to absolute UTC date at rotation — prevents boundary drift when HfClock-tick estimate diverges from wall-clock over long uptimes.
- `SinkConstraints.AssertCacheLineAligned<T>()`: enforce in Release builds (was DEBUG-only); fixes silent misalignment in production.
- `SharedMemorySink`: enforce SPSC publish ordering — missing `Volatile.Write` before consumer copy corrected.
- `TcpSink`: guard bypass path against unhealthy-but-open connection — `_stream != null` check was insufficient; now also checks `_healthy`.
- Packet sinks (`TcpSink`, `NamedPipeSink`): loop `Send/Write` for partial-send correctness — single call was not guaranteed to write all bytes.
- Fixed-buffer sinks: guard oversized payload — payload > buffer capacity no longer silently truncates.
- `SinkChain.Packet` builder: wire `MpscQueueSink.Prev` — was not wired, causing recovery drain to never fire on MPSC packet chains.
- `ThreadAffinity.PinLinux`: remove dead code path.
- `SharedMemorySink` (packet, non-generic): add `[Obsolete]` shim → `SharedMemorySpscSink`; planned removal in 2.0.

### Perf

- `RotatingFileSink.ShouldRotate` predicate: **13.59 ns** (baseline 13.76 ns, Δ −0.17 ns within noise). `Func<DateTime>` cold-path delegate adds zero overhead to the per-record predicate. Allocation: 0 B.
- Audit: `docs/reports/2026-05-25-hot-path-audit-relay.md` — 27/27 dimensions PASS, no regressions.

---

## [1.0.1] - 2026-05-09

### Fixed

- `SharedMemorySinkTests`: mark 4 facts as `[Fact(Skip = "Windows only")]` — `MemoryMappedFile.CreateOrOpen` with a named map throws `PlatformNotSupportedException` on Linux; the `[SupportedOSPlatform("windows")]` attribute is a Roslyn hint only and does not cause xUnit to skip at runtime.
- `BatchSinkTests.Flush_signal_drains_pending_payload`: replaced `Thread.Sleep(100)` with `sink.Stop(1_000)` — consumer thread runs at `BelowNormal` priority and was not guaranteed to be scheduled within 100 ms on a loaded CI VM; `Stop` joins the thread, giving a hard happens-before before assertion.

### Perf

No performance-sensitive code changed.

---

## [1.0.0] - 2026-05-09

### refactor: rename `RamSink` → `MemorySink` + `[Obsolete]` compat shims

`RamSink<T>` and `RamSink` (packet, non-generic) renamed to `MemorySink<T>` and `MemorySink`
respectively. Both classes unsealed to permit inheritance by the backward-compatibility shims.

Compat shims preserved at `src/Relay/Sinks/_Compat/RamSink.cs`:
- `RamSink<T>` — `[Obsolete]` sealed subclass of `MemorySink<T>`; delegates all ctors.
- `RamSink` — `[Obsolete]` sealed subclass of `MemorySink`; delegates all ctors.

Planned removal in 2.0.

**Files touched:** `src/Relay/Sinks/MemorySink.cs`, `src/Relay/Sinks/MemorySink.Packet.cs`,
`src/Relay/Sinks/_Compat/RamSink.cs`, `tests/Relay.Tests/RamSinkObsoleteTests.cs`,
`benchmarks/Relay.Benchmarks/Sinks/RamPacketSinkBenchmarks.cs`,
`README.md`, `docs/topology.md`.

---

### fix: `RotatingFileSink.ShouldRotate` — remove `DateTime.UtcNow.Date` from consumer hot path

`RotatingFileSink.ShouldRotate` no longer calls `DateTime.UtcNow.Date` per consumed payload;
caches the next UTC-midnight boundary in `HfClock` ticks. Resamples wall-clock only inside
`RotateNow` (cold path).

BDN gate (Phase 1, `benchmarks/artifacts/2026-04-29-phase1/`):
predicate `21.84 ns → 13.76 ns` (Δ 8.08 ns absolute, matches the canonical
`GetSystemTimePreciseAsFileTime` cost on Win32); full `WriteToBackend`
`69.23 ns → 66.22 ns` (predicate savings diluted by the buffer-copy envelope).
Resolves regression flagged in `docs/reports/2026-04-29-resource-cost-map-relay.md` §5.

**Files touched:** `src/Relay/Sinks/RotatingFileSink.cs`,
`tests/Relay.Tests/Sinks/RotatingFileSinkTests.cs`,
`benchmarks/Relay.Benchmarks/Sinks/RotatingFileSinkBenchmarks.cs`.

---

### feat: `Multi2PacketSink<TC1, TC2>` — CRTP 2-branch broadcast for packet hierarchy

Adds `Multi2PacketSink<TC1, TC2>` (sealed, `PacketSink` subclass) — the packet-hierarchy
counterpart of typed `Multi2Sink<T,TC1,TC2>`. When both children are sealed concrete types
the JIT can devirtualize both `Enqueue` calls, reducing emitted code size and eliminating
vtable dispatch overhead on the broadcast path.

`IsHealthy` is OR over both children. `Accept` always delivers to both children and returns
`true` (broadcast-not-redundancy semantics, identical to `MultiSink`). Fallback to `Next`
fires only when both children are unhealthy.

Builder overload `.Multi<TC1,TC2>(c1, c2)` added to `SinkChain<THead>` (`Relay.Builder`
packet chain). Emits `Multi2PacketSink<TC1, TC2>` and wires it as the new tail.

BDN gate (Phase 6, `benchmarks/artifacts/2026-04-29-phase6/`):
`Depth1_Byte_MultiPacket2_BothHealthy` ~22 ns; ~1.23× overhead vs. `MultiSink` (2-child
array). Primary win is code-size reduction (690B → 458B JIT-emitted code), not cycle
savings — reference-typed `TC1`/`TC2` limits devirtualization compared to the typed CRTP
variant.

**Files touched:** `src/Relay/MultiSink.Packet.cs`, `src/Relay/Builder/SinkChain.Packet.cs`,
`tests/Relay.Tests/MultiSinkPacketTests.cs`.

---

### refactor!: renomeia `TeePipe`→`ForkPipe`, `FanOutPipe`→`MultiPipe`, `FanOut2Pipe`→`Multi2Pipe` + builder expandido

**Breaking.** Renomeações públicas em `namespace Relay` e nova superfície fluente em
`Relay.Builder`.

**Renames:**
- `TeePipe<T>` → `ForkPipe<T>` (`src/Relay/TeePipe.cs` → `ForkPipe.cs`)
- `FanOutPipe<T>` → `MultiPipe<T>`, `FanOut2Pipe<T,TC1,TC2>` → `Multi2Pipe<T,TC1,TC2>`
  (`src/Relay/FanOutPipe.cs` → `MultiPipe.cs`)
- Testes: `TeePipeTests` → `ForkPipeTests`, `FanOutPipeTests` → `MultiPipeTests`,
  `Examples/TeeAuditMpscSmoke` → `Examples/ForkAuditMpscSmoke`
- Benchmarks: `FanOutEnqueueBenchmarks` / `FanOutIsHealthyBenchmarks` → `MultiEnqueueBenchmarks` /
  `MultiIsHealthyBenchmarks`; `Depth2_Propagate_Tee` / `Depth2_Tee_Wrapped` → `_Fork_`

**Builder novo (`Relay.Builder`):**
- `RelayBuilder.StartSpsc<T,THead>(head)` — constraint `THead : SpscQueuePipe<T>`, didático.
- `RelayBuilder.StartMpsc<T,THead>(head)` — constraint `THead : MpscQueuePipe<T>`, didático.
- `PipeChain<T,THead>.Fork(primary)` — insere `ForkPipe<T>` no tail; propaga após accept.
- `PipeChain<T,THead>.When(pred).To(downstream)` — gate condicional via `FilterBinding<T,THead>`.
- `PipeChain<T,THead>.Multi(cfg)` — sub-builder `MultiBuilder<T>`; coleta branches, emite
  `MultiPipe<T>`. Cada branch pode ter sub-chain própria (fallback por ramo).
- `PipeChain<T,THead>.Multi<TC1,TC2>(c1,c2)` — overload sealed-CRTP → `Multi2Pipe`.
- `PipeChain.To(next)` agora também wira `Prev` para `MpscQueuePipe<T>` (antes: só SPSC) —
  alinhado com o contrato `TryDrainToPrev`.

**Rationale:**
- `Tee` → `Fork`: separação sem ambiguidade de redundância (tee sugeria apenas side-effect Unix).
- `FanOut` → `Multi(plex)`: termo descreve broadcast N-way em linguagem de domínio sem sugerir
  redundância. Variante curta `Multi` prevaleceu sobre `Multiplex`.
- Builder fluente cobre fallback/fork/filter/multi sem obrigar construção manual de pipes
  intermediários. Cada operador mapeia 1:1 a tipo existente — nada novo em runtime.

**Files touched:** `src/Relay/{ForkPipe,MultiPipe}.cs`, `src/Relay/Builder/*`,
`src/Relay/Buffers/SpscRingBuffer.cs` (comentário), `tests/Relay.Tests/{ForkPipeTests,
MultiPipeTests,Examples/ForkAuditMpscSmoke}.cs`, `benchmarks/Relay.Benchmarks/{MultiBenchmarks,
PropagateBenchmarks}.cs`, `README.md`, `docs/topology.md`.

---

### perf: Otimizações hot-path nos SPSC ring buffers

**Performance impact:** `TryPublish`/`TryConsume` fast path ~25c → ~8-12c. Spin idle path ~60-80c/iter → ~25-40c/iter.

**What changed:**
- Remote index caching em `SpscRingBuffer<T>` e `SpscByteRingBuffer`: produtor mantém
  `_cachedHead`, consumidor mantém `_cachedTail` como snapshots `PaddedLong` (128B padded).
  `Volatile.Read` cross-core ocorre apenas quando o buffer aparenta cheio/vazio — caminho
  feliz vira load L1-owned, eliminando tráfego MESIF entre cores.
- Bounds check elimination em ambos os ring buffers: `_buffer[idx & _mask]` substituído por
  `Unsafe.Add(ref MemoryMarshal.GetArrayDataReference(...))`. Em `SpscByteRingBuffer`, headers
  migrados de `BinaryPrimitives` para `Unsafe.WriteUnaligned`/`Unsafe.ReadUnaligned`; spans de
  payload construídos via `MemoryMarshal.CreateSpan`/`CreateReadOnlySpan` — elimina bounds
  checks em `AsSpan(pos, 4)` e `AsSpan(pos + HeaderSize, len)`. `System.Buffers.Binary` removido.
- Flush deadline throttling em `SpscQueuePipe<T>` e `SpscByteQueuePipe`: `HfClock.NowTicks`
  (QPC, ~25c + LFENCE stall) antes verificado em toda iteração do loop; agora: sempre após
  batch ativo, a cada 8 iterações no spin phase (máscara `0x7`), sempre em yield/sleep.
- `docs/topology.md` atualizado: protocolo SPSC, memory layout, performance reference e
  descrição do consumer loop refletem os novos invariantes.

**Files touched:** `src/Relay/Buffers/SpscRingBuffer.cs`,
`src/Relay/Buffers/SpscByteRingBuffer.cs`, `src/Relay/SpscQueuePipe.cs`,
`src/Relay/SpscByteQueuePipe.cs`, `docs/topology.md`

---

### docs: BDN report — byte hierarchy vs typed baseline (`210b200`)

Relatório BDN comparando `SpscByteRingBuffer` e `SpscByteQueuePipe` contra a baseline tipada
(`SpscRingBuffer<T>`). Cobre `TryPeek_Empty`, `RoundTrip`, `TryPublish_Full` e profundidades
de chain 1/2/3 com payload fixo de 64B.

**Files touched:** `docs/reports/2026-04-23-bdn-byte-vs-typed.md`

---

### docs: byte-pipe hierarchy no CLAUDE.md (`34024b9`, `ffd4bbd`)

Documentação da hierarquia BytePipe adicionada ao CLAUDE.md: `SpscByteRingBuffer` (sentinel
padding marker, alinhamento 4B), quando usar cada árvore, e itens diferidos (MPSC /
PropagateAfterAccept / builder). Correção de typo subsequente.

---

### test: benchmarks byte hierarchy A/B vs typed (`7314426`)

- `ByteRingBufferBenchmarks`: `TryPeek_Empty`, `RoundTrip`, `TryPublish_Full` com sweep de
  `Capacity × PayloadSize`.
- `ByteEnqueueBenchmarks`: Depth1/2/3 com payload 64B para comparação direta contra
  `EnqueueBenchmarks` da hierarquia tipada.

**Files touched:** `benchmarks/Relay.Benchmarks/ByteRingBufferBenchmarks.cs`,
`benchmarks/Relay.Benchmarks/ByteEnqueueBenchmarks.cs`

---

### test: suite xUnit para hierarquia byte-pipe (`0353184`)

47 testes cobrindo `SpscByteRingBuffer`, `SpscByteQueuePipe` e `BytePipe` chain:
construtor/validação, round-trip, wrap/padding marker, ring cheio/fallback,
lifecycle (Start/Stop/Dispose), crash exposure via `ConsumerException`,
`TryDrainToPrev` recovery, `Flush` propagation e fidelidade byte-a-byte.

**Files touched:** `tests/Relay.Tests/SpscByteRingBufferTests.cs`,
`tests/Relay.Tests/SpscByteQueuePipeTests.cs`, `tests/Relay.Tests/BytePipeChainTests.cs`

---

### feat: hierarquia BytePipe com SPSC byte ring (`2e2e223`)

Árvore paralela a `DispatchPipe<T>` para payloads `ReadOnlySpan<byte>` de comprimento variável:

- `SpscByteRingBuffer`: ring lock-free length-prefixed. Cada record = `[uint32 length LE]
  [payload, 4-byte aligned]`. Wrap tratado via padding marker (`0xFFFFFFFF`) — payload sempre
  contíguo, sem scratch buffer. Zero-copy peek via `TryPeek(out ReadOnlySpan<byte>, out int)`.
- `SpscByteQueuePipe`: base abstrata com consumer thread, flush cadence e `TryDrainToPrev`,
  espelhando `SpscQueuePipe<T>`.
- `NullBytePipe`: sink terminal no-op, singleton.

**Files touched:** `src/Relay/Buffers/SpscByteRingBuffer.cs`, `src/Relay/BytePipe.cs`,
`src/Relay/SpscByteQueuePipe.cs`, `src/Relay/NullBytePipe.cs`

---

### refactor: PipeConstraints relaxado para múltiplos positivos de 64B (`c7bcf3b`)

`PipeConstraints.AssertCacheLineAligned<T>()` antes exigia potência de 2; agora aceita qualquer
múltiplo positivo de 64 bytes (64, 128, 192, 256 …). Adicionados testes unitários cobrindo
todos os casos de borda. README e CLAUDE.md atualizados para refletir o invariante correto.

**Files touched:** `src/Relay/Internal/PipeConstraints.cs`,
`tests/Relay.Tests/PipeConstraintsTests.cs`, `CLAUDE.md`, `README.md`

---

### docs: hot-path audit reports e comparação BDN vs análise estática (`107ee28`)

- `docs/topology.md`: topologia completa do sistema — type hierarchy, assembly graph, enqueue
  hot path, chain topologies, fanout/filter routing rules, consumer thread, recovery drain,
  builder assembly, protocolo SPSC, memory layout, concrete pipes, threading model,
  performance reference e topologias recomendadas.
- `docs/reports/2026-04-23-hot-path-audit-relay.md`: auditoria hot-path v1 (27 dimensões).
- `docs/reports/2026-04-23-hot-path-audit-relay-v2.md`: auditoria revisada com gap H27
  (ausência de benchmarks no CI).
- `docs/reports/2026-04-23-bdn-vs-static-analysis.md`: resultados BDN medidos vs estimativas
  de análise estática.
- `docs/reports/2026-04-23-resource-cost-map-relay.md`: mapa de custo de recursos por path tier.

**Files touched:** `docs/topology.md`, `docs/reports/` (4 arquivos)

---

### fix: correções de threading e lifecycle em ring buffer e concrete pipes (`bcf72d2`)

- `SpscRingBuffer<T>`: adicionada batched-write API (`TryReserveTail`/`WriteSlot`/`CommitTail`)
  para publicação atômica de múltiplos slots com único mfence.
- `SpscQueuePipe<T>`: revisão do contract de `IsHealthy` (ring full não é falha permanente);
  separação dos gates `IsHealthy` e `Accept` na documentação.
- `FileStreamPipe<T>`: correção de condition race no path de recuperação.
- `MmfPipe<T>`: `TryRecoverBackend` explicitado como no-op (capacidade é permanente).
- `RamPipe<T>`: `DrainTo` corrigido para checar `IsHealthy` do target em cada item.
- Testes de regressão adicionados em `RecoveryDrainTests` e `SpscQueuePipeTests`.

**Files touched:** `src/Relay/Buffers/SpscRingBuffer.cs`, `src/Relay/SpscQueuePipe.cs`,
`src/Relay/Pipes/FileStreamPipe.cs`, `src/Relay/Pipes/MmfPipe.cs`,
`src/Relay/Pipes/RamPipe.cs`, `tests/Relay.Tests/RecoveryDrainTests.cs`,
`tests/Relay.Tests/SpscQueuePipeTests.cs`

---

### test: correção de DCE e InvocationCount nos benchmarks BDN (`c7c18e8`)

Benchmarks com `InvocationCount=1` e ausência de consumo do valor de retorno causavam dead-code
elimination pelo JIT, zerando as medições. Corrigido com sink de resultado e ajuste de
`IterationCount`/`WarmupCount` para workloads de alocação vs throughput.

**Files touched:** `benchmarks/Relay.Benchmarks/EnqueueBenchmarks.cs`,
`benchmarks/Relay.Benchmarks/FanOutBenchmarks.cs`,
`benchmarks/Relay.Benchmarks/FilterPipeBenchmarks.cs`,
`benchmarks/Relay.Benchmarks/RingBufferBenchmarks.cs`

---

### feat: suite de benchmarks BDN (`dd659a0`)

Suite BenchmarkDotNet cobrindo o hot path completo:

- `RingBufferBenchmarks`: `TryConsume_Empty` (baseline), `RoundTrip`, `TryPublish_Full`
  com sweep de capacidade (64 → 4KB L1, 1024 → 64KB L2, 65536 → 4MB L3 spill).
- `EnqueueBenchmarks`: `Depth1_Healthy`, `Depth2_Healthy`, `Depth2_P1Unhealthy`,
  `Depth3_P1P2Unhealthy` — custo real de cada hop na chain.
- `FanOutBenchmarks`: FanOut array-based vs CRTP `FanOut2Pipe` (devirtualização JIT).
- `FilterPipeBenchmarks`: predicate pass vs block, medindo custo do gate condicional.

**Files touched:** `Relay.sln`, `benchmarks/Relay.Benchmarks/` (projeto completo)

---

### chore: CLAUDE.md otimizado — remoção de invariantes redundantes (`6a4b96c`)

Seção de invariantes duplicados removida do CLAUDE.md; informações consolidadas nas seções
de performance e design invariants existentes.

---

### docs: README com exemplos e casos de uso (`3cd84e2`)

README completo: visão geral, quick start, topologias de chain (T1–T7), semântica de fallback,
concrete pipes, byte-pipe hierarchy, builder API e ciclo de vida.

---

### feat: commit inicial — biblioteca Relay (`67be819`)

Implementação inicial completa:

- `DispatchPipe<T>`: base abstrata com `Enqueue` hot path (`IsHealthy && Accept || Next?.Enqueue`),
  fallback chain e contrato de zero alocação.
- `SpscQueuePipe<T>`: base abstrata com SPSC ring lock-free (`SpscRingBuffer<T>`, 128B padded
  head/tail), consumer thread dedicado, flush cadence, recovery drain via `TryDrainToPrev`.
- Concrete pipes: `FileStreamPipe<T>` (POH write buffer, backoff 1s→60s),
  `TcpPipe<T>` (POH send buffer, backoff 1s→30s), `MmfPipe<T>` (capacity-only failure),
  `RamPipe<T>` (NativeMemory circular ring, drain-on-recovery).
- `FanOutPipe<T>` e `FanOut2Pipe<T,TC1,TC2>`: broadcast para N filhos; CRTP 2-child com
  devirtualização JIT (~6c vs array-based).
- `FilterPipe<T>`: gate condicional; items filtrados consumidos silenciosamente (não propagam
  ao fallback chain).
- `NullPipe<T>`: sink terminal singleton.
- `RelayBuilder` / `PipeChain<T,THead>`: fluent builder com wire automático de `Next` e `Prev`.
- `RelayMemory`: pre-fault + `VirtualLock` do ring buffer no `Start()`.
- `HfClock`: wrapper `Stopwatch.GetTimestamp()`.
- `PipeConstraints`: assert cache-line alignment em DEBUG.
- Suite de testes: `DispatchPipeChainTests`, `FanOutPipeTests`, `RecoveryDrainTests`,
  `SpscQueuePipeTests` — 25 arquivos, 1714 linhas.

**Files touched:** 25 arquivos — `src/Relay/` completo + `tests/Relay.Tests/` completo
