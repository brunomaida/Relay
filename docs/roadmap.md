---
title: "Roadmap — Relay"
type: report
solution: Relay
status: draft
created: 2026-06-18
---

# Roadmap — Relay

Zero-allocation .NET dispatch/sink relay library. Retrospective phase tracker
mined from git history + `docs/` + `CHANGELOG.md`. Release bands (1.0.0 → 1.0.4,
Unreleased) are derived from `CHANGELOG.md`; phase grouping is thematic.

| id | level | parent | title | reason | spec | plan | report | issue | status |
|----|----|----|----|----|----|----|----|----|----|
| S1  | 1 | — | Typed dispatch hierarchy + SPSC ring + concrete sinks | DispatchSink<T> hot path, lock-free SPSC ring, FileStream/Tcp/Mmf/Memory backends | docs/superpowers/specs/2026-04-24-relay-phase1-design.md | docs/superpowers/plans/2026-04-24-relay-phase1.md | docs/reports/2026-04-23-hot-path-audit-relay.md | | done |
| S2  | 1 | — | Composition sinks + fluent builder | Fork/Multi/Multi2/Filter/Null + RelayBuilder chain wiring (Next/Prev) | | | docs/reports/2026-04-23-bdn-vs-static-analysis.md | | done |
| S3  | 1 | — | Packet (byte) sink hierarchy | Parallel PacketSink tree over SpscByteRingBuffer for variable-length payloads | | | docs/reports/2026-04-23-bdn-byte-vs-typed.md | | done |
| S4  | 1 | — | SPSC ring hot-path optimization | Remote-index caching, bounds-check elimination, flush-deadline throttling | | | docs/reports/2026-04-23-resource-cost-map-relay.md | | done |
| S5  | 1 | — | BenchmarkDotNet suite | Full hot-path BDN coverage: ring buffers, enqueue depth, multi, filter | | | docs/reports/2026-04-24-bdn-typed-mpsc-propagate.md | | done |
| S6  | 1 | — | Naming canonicalization | Tee→Fork, FanOut→Multi, RamSink→MemorySink + [Obsolete] compat shims | | | | | done |
| S7  | 1 | — | Cost-map BDN coverage | 8-phase master plan: packet symmetry, MPSC byte, backends, Multi2, contention | | docs/superpowers/plans/2026-04-29-master-cost-map-coverage.md | docs/reports/2026-04-29-resource-cost-map-relay.md | | done |
| S8  | 1 | — | RotatingFileSink day-boundary cache | Cache next UTC-midnight in HfClock ticks; remove DateTime.UtcNow.Date from consumer hot path | | docs/superpowers/plans/2026-04-29-rotatingfilesink-day-boundary-cache.md | docs/reports/2026-04-30-hot-path-audit-relay.md | | done |
| S9  | 1 | — | BatchSink — POH scratch accumulator | Batching base over SpscQueueSink; OversizedDropCount; OnFlush(full batch) | | | docs/reports/2026-04-26-hot-path-audit-relay.md | | done |
| S10 | 1 | — | HttpBatchSink + Relay.Sinks.Http | HTTP POST batch sink with circuit breaker + observability counters | | | | | done |
| S11 | 1 | — | SeqSink + Relay.Sinks.Observability | CLEF-over-HTTP sink to Seq /api/events/raw | | | | | done |
| S12 | 1 | — | CI/CD + NuGet packaging | Release workflow, GitHub Packages + NuGet publishing, symbols | | | | | done |
| S13 | 1 | — | Thread priority/affinity + RotatingFileSink fileNameFormat | Consumer-thread priority/CPU pinning; custom filename patterns; Func<DateTime> injection | | | | | done |
| S14 | 1 | — | Robustness fixes (v1.0.2) | SHM publish ordering, TcpSink health guard, partial-send loops, oversized-payload guard | | | docs/reports/2026-07-02-hot-path-audit-relay.md | | done |
| S15 | 1 | — | External-AI audit triage | Gemini 3.1 audit → triage + decision execution (§2.2/2.3/2.4/3.3) | docs/text-specs/2026-05-24-ExternalAI-Audit.md | docs/superpowers/plans/2026-05-24-analisando-docs-text-specs-2026-05-24-ex-resilient-cat.md | | | done |
| S16 | 1 | — | PacketReceiver hierarchy + PacketCallback | UDP/TCP/SharedMemory-SPSC/NamedPipe receivers; zero-alloc span callback; From factories | | | docs/reports/2026-05-26-hot-path-audit-receivers.md | | done |
| S17 | 1 | — | Receiver audit fixes (F0/F0b/F1/F3) | Frame-length validation, SHM_MAGIC check, doc correctness, drop pinned header | | | docs/reports/2026-05-26-resource-cost-map-receivers.md | | done |
| S18 | 1 | — | Circular ring topology test suite | Pure/Backend/Saturation/Receiver ring tests; 30s stress + 5s warmup | | docs/superpowers/plans/2026-05-27-quero-criar-um-teste-idempotent-thompson.md | docs/reports/2026-05-27-hot-path-audit-circular-ring-tests.md | | done |
| S19 | 1 | — | Throughput perf tests + warmup | Steady-state throughput benchmarks; JIT warmup in MPSC harness | | docs/superpowers/plans/2026-05-27-quero-criar-um-teste-idempotent-thompson-2.md | | | done |
| S20 | 1 | — | Doc taxonomy | YAML frontmatter, _index hub, relative cross-links, TOPOLOGY naming canon | | | changelog.d/archived/1.0.5/260611-doc-taxonomy.md | | done |
| S21 | 1 | — | Bench methodology + bench-history | bench-methodology doc; bench-history bootstrap via backfill; micro baselines | | | | | done |
| S22 | 1 | — | Resource cost map + robustness/perf fixes | Cost-map refresh; FileStreamSink crash guard, RDTSC throttle, MpscByteRingBuffer recursion fix | | docs/superpowers/plans/2026-06-11-merry-weaving-sprout.md | docs/reports/2026-07-02-resource-cost-map-relay.md | | done |
| S24 | 1 | — | SWAN Hot-Route Flow Tests | SWAN S5.5d: flow tests for 41 of the 48 frozen SWAN hot routes of Relay (34 new under `tests/Relay.Tests/SwanRoutes/`, 7 existing tests linked); 7 owner-signed H3 exclusions (5 type-level hops, 2 unreachable exits); the `.swan/` slice and its links; S23 is held by another local branch | | | changelog.d/feature-261125-swan-hot-route-proofs.md | | done |
| S25 | 1 | — | TcpSink refused-connect socket leak | `TcpSink.TryConnect` (`TcpSink.cs:186-190`) does not dispose its socket when `Connect` is refused, so the handle lives until finalization; found by the SWAN S5.5d review | | | | | registered |
| S26 | 1 | — | Path tiers declaration for the banned-api hooks | `.claude` S5.2b: `path-tiers.json` declares `src/` hot; cold lines there carry `// [cold-path]`. New group P9: no existing phase covers harness declarations | | | [](../changelog.d/archived/1.2.1/refactor-261218-path-tiers.md) | | done |
| S27 | 1 | — | Linux Cloud Benchmark Reference | Second bench reference beside the Windows runs: non-gated `linux-cloud` BDN run pair on a Linux cloud VM, with a noise and exclusion report. New group P10: P6 already shipped in 1.2.0 | | docs/superpowers/plans/2026-12-25-s27-linux-cloud-bench.md | changelog.d/archived/1.2.1/chore-261225-s27-linux-cloud-bench.md | | done |
| S28 | 1 | — | Relay.Pipes broadcast sink and reconnecting reader | Libs S3.1 (Libs spec § 5.3.4): new add-on assembly with `PipeBroadcastSink<T>` and `ReconnectingPipeReader<T>`; consumer Wave. Approved for implementation on 2026-12-30, after S29. Pending on the owner's machine: official baselines, tag, feed publish, and Windows validation (buffer size, all slots busy, cancellation, `Disconnect()` and stream reuse, a client that leaves during accept, a name held by another process, a reader under another account); hosted CI runs the pipe tests on Windows but not those cases. New group P11: first named-pipe fan-out | docs/superpowers/specs/2026-12-28-s28-relay-pipes-design.md | docs/superpowers/plans/2026-12-28-s28-relay-pipes.md | | | in-progress |
| S29 | 1 | — | Relay adopts Prim: typed rings, clock, affinity, native buffers | Libs S5.1 (Libs spec § 8, O7): internal copies are deleted for Prim `[0.2.2]`; byte rings and the lazy `MemorySink<T>` allocation stay. Unblocks S28. The owner approved the merge on 2026-12-30 without the quiet-host A/B, which moved to S31. Prim is public since 2026-12-30, so others can restore Relay. New group P12: first production dependency | docs/superpowers/specs/2026-12-29-s29-prim-adoption-design.md | docs/superpowers/plans/2026-12-29-s29-prim-adoption.md | [](../changelog.d/refactor-261229-s29-prim-adoption.md) | | done |
| S30 | 1 | — | Queue sink shutdown correctness | Shutdown drain to `Prev` never ends when `Prev` is full or a fork: `Stop` times out and `Dispose` frees the ring under a live consumer (uncatchable `AccessViolationException`, shipped in 1.2.0). Same branch: backlog lost into a stopped `Prev`, process exit when the final flush throws, drain and start docs. Found by the 2026-12-30 library review; S29 is held by the Prim adoption branch | | | [](../changelog.d/archived/1.2.1/fix-261230-s30-queue-sink-shutdown.md) | | done |
| S31 | 1 | — | Quiet-host validation of the Prim adoption | Postponed from S29 by the owner on 2026-12-30; needs the owner's machine. Prim S4.2 (ring parity) on 0.2.2, then the A/B of Relay on Prim against v1.2.1, `BatchConsumeBenchmarks` included; commands in the S29 plan. A FAIL needs a fix in a new version. Also pending there: official baselines, then the Relay release (tag, feed publish) on the owner's go. New group P13: future phase | docs/superpowers/specs/2026-12-29-s29-prim-adoption-design.md | docs/superpowers/plans/2026-12-29-s29-prim-adoption.md | | | registered |
| S32 | 1 | — | Wiring refresh: SWAN scan and Metron registration | Accepted `.swan/` scan of the current `develop` by the SWAN S10.17 recipe and gate (GA), option B: seeded from the scan of `65284f9` with the owner-confirmed relinks (SWAN S10.17 spec; amendment of SWAN ADR D24 pending); `metron.exclusions.json` and a first `metron inventory` count | | | [](../changelog.d/chore-261231-s32-wiring-refresh.md) | | done |
| S33 | 1 | — | SWAN hot-route links without the three excluded routes | SWAN S10.17 Part B: S30 removed the step `TryDrainToPrev → PacketSink.Enqueue` of routes `1ca71dc5`, `648cbaf0` and `9dd18763`, and the owner approved their exclusion as `unprovable` (2026-12-31). Their rows leave `.swan/swan.links.json`, with a rescan; SWAN pins the commit of that scan in its frozen hot-route list | | | | | in-progress |
