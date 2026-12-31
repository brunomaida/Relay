---
title: "Architecture Decisions — Relay"
type: adr
solution: relay
created: 2026-09-16
---

# Architecture Decisions — Relay

Chronological log of decisions with lasting consequences on Relay's public API or hot-path shape.

---

## ADR-1: Parallel type hierarchies for typed and byte payloads; no shared base

#2026-04-24 ADR-1: W: the `unmanaged` constraint on `DispatchSink<T>` is incompatible with `ReadOnlySpan<byte>` as a type argument — a unifying design would force every consumer of the typed tree to pay for `ref struct` semantics it doesn't need D: `DispatchSink<T>` (fixed-layout struct payloads) and `PacketSink` (variable-length byte payloads) are two independent class hierarchies sharing no common base and no code beyond parallel method names (`Enqueue`, `Accept`, `IsHealthy`, `Flush`, `Dispose`); `SerializeSink<T>` bridges the two zero-copy via `MemoryMarshal.AsBytes` where a caller needs both I: parallelism costs nothing at runtime and keeps each hierarchy's JIT/inlining shape simple

## ADR-2: MPSC ring buffers use CAS-reservation tail plus padded-counter layout

#2026-04-23 ADR-2: W: a shared cache line for head/tail bookkeeping causes cache-line bouncing under multi-producer CAS contention; checking `_head` directly on every publish costs a cross-core volatile read even when the ring has ample space D: `MpscRingBuffer<T>` and `MpscByteRingBuffer` use three separately-padded 128-byte-isolated counters (`_claimedTail`, `_headCache`, `_head`); producers CAS on `_claimedTail`, write the payload, then `Volatile.Write` publish; producers read a locally cached head on the fast path and only take the cross-core `Volatile.Read` when the ring appears full I: mirrors a pattern validated in Log2's typed MPSC slot; amortizes the cross-core read cost across many publishes between refreshes; since ADR-11 the typed ring is Prim `MpscRing<T>`, same layout

## ADR-3: `PropagateAfterAccept` is a `readonly` field, not a virtual property

#2026-04-26 ADR-3: W: a virtual property adds one vtable slot and one indirect call to the `Enqueue` hot path per invocation D: `DispatchSink<T>.PropagateAfterAccept` and `PacketSink.PropagateAfterAccept` are `readonly bool` fields set once in the constructor; `ForkSink<T>`/`ForkSink` pass `true` via the base constructor to opt into fork/audit propagation I: a `readonly` field read by a sealed type is a plain field load the JIT can constant-fold, collapsing the propagate branch entirely on the default-`false` path

## ADR-4: Hot-path structs must be a positive multiple of 64 bytes

#2026-04-24 ADR-4: W: unaligned struct sizes let adjacent ring slots share a cache line, causing false sharing between a producer write to one slot and a consumer read of the next D: any struct used as `T` in `DispatchSink<T>`/ring buffers must be a positive multiple of 64 bytes, enforced in DEBUG builds by `SinkConstraints.AssertCacheLineAligned<T>()` I: closes the same class of false-sharing bug at the payload level that the padded ring-buffer counters (ADR-2) close at the counter level, checked at DEBUG time so it costs nothing in Release; exception for `Relay.Pipes`: ADR-13

## ADR-5: `MemorySink`'s native-memory ring is the explicit last resort, not a default, with a safety-net finalizer

#2026-05-03 ADR-5: W: a managed array ring at last-resort size is large enough to be promoted to Gen2/LOH and pins GC scan time proportional to its size on every collection if not POH-allocated; native memory sidesteps GC entirely D: `MemorySink<T>` and its `PacketSink` counterpart allocate an unmanaged circular ring via `NativeMemory.AllocZeroed`, excluded from GC scanning, documented as the terminal fallback in a chain (`DrainTo(target)`, no automatic recovery, no eviction); ownership is explicit — `Dispose()` frees the buffer, and a finalizer frees the buffer as a safety net if a caller omits `Dispose()`, calling `GC.SuppressFinalize(this)` on the normal path so the finalizer never runs in correct usage I: the accepted tradeoff (manual lifetime management) is closed on its main risk — leak on `Dispose` omission — without reintroducing GC-scanned memory

## ADR-6: `Multi2Sink` CRTP variant is kept for API ergonomics despite no measured perf gain

#2026-04-24 ADR-6: W: BDN at N=2 shows `Multi2Sink` (3.31 ns) is measurably slower than the array-based `MultiSink` (3.18 ns), because JIT guarded devirtualization already devirtualizes `MultiSink`'s calls to sealed children at the call site D: `Multi2Sink<T,TC1,TC2>` is retained for compile-time type binding (a caller that wants `TC1`/`TC2` as static types, not `DispatchSink<T>[]`), not for speed; documentation states the BDN numbers explicitly and directs callers to prefer `Multi2Sink` only when compile-time binding is required I: API ergonomics is treated as a legitimate reason to keep a type independent of its benchmark result; no doc/measurement mismatch is shipped

## ADR-7: One entry point for native allocation, with no relational alignment/byteCount validation

#2026-08-20 ADR-7: W: a sibling project (Wave) leaked in production by calling `NativeMemory.AllocZeroed` `(elementCount, elementSize)` with `(byteCount, alignment)`: 406 MB instead of ~38 MB; Relay had no such bug and no guard against one D: every `NativeMemory.*` call in `src\Relay` goes through one internal helper with single-purpose members; a source-scan gate test enforces it. Since ADR-11, aligned allocation is Prim `NativeBuffer` and the helper is `LazyNativeBuffer` (`AllocZeroed`, `Free`). `[ThreadStatic]` outstanding-byte counters are asserted back to baseline after `Dispose` and after a same-thread finalizer call; that proves free-path routing, not reconciliation under a real GC finalizer, which runs on another thread X: validating `byteCount` against `alignment`: a small ring legitimately allocates 4 bytes aligned to 64, which `AlignedAlloc` pads I: no `(nuint, nuint)` calloc shape is left in Relay to misuse

## ADR-8: `MemorySink` (packet) zeroes its buffer at construction as an accepted exception to ADR-7

#2026-08-20 ADR-8: W: `NativeBuffer` intentionally exposes exactly one aligned-allocation member, and that member always zeroes; adding a non-zeroing variant solely to preserve `MemorySink.Packet.cs`'s prior uninitialized-buffer behavior would add an unrequested extra API shape to a helper whose value proposition is one unambiguous member per allocation family D: `MemorySink` (the `PacketSink` variant, default capacity 4MiB) now allocates via `NativeBuffer.AllocZeroedAligned`, which zeroes the block immediately after allocation, instead of the previous non-zeroing `NativeMemory.AlignedAlloc` call — a real, observable behavior change, not a no-op refactor I: `MemorySink` (packet) is a terminal last-resort fallback (ADR-5) whose first writes happen during a failure event on some other sink, so zeroing 4MiB at construction pre-faults those pages off the failure path; construction is treated as one-time initialization, not steady-state hot path (`Enqueue`/`Accept`/`TryPublish`/`TryConsume`), so it is accepted as an explicit, documented exception to the repo's hot-path-only tier declaration rather than silent drift

## ADR-9: `SharedMemorySpscSink` uses the Log2 `SharedMemorySink` MMF wire protocol byte-for-byte and is single-producer

#2026-04-25 ADR-9: W: rationale not recorded beyond the source comments; the sink is documented as interoperating with a Log2 (sibling project) `SharedMemorySink` consumer D: `SharedMemorySpscSink` (introduced as `SharedMemoryByteSink`, commit `a0ac292`, renamed in `9457b8b`) writes a named `MemoryMappedFile` ring with a 128-byte header (magic `0x4C473200` = "LG2\0", data capacity, `WriteIndex` on CL0, `ReadIndex` on CL1) followed by 4-byte big-endian length-prefixed frames, with `WriteIndex` advancing modularly exactly as Log2 does; header init is conditional on being the first creator, matching Log2's `CreateOrOpen` pattern; the sink is documented single-producer (one thread, one process) — the earlier `Interlocked.CompareExchange` claim-before-write was removed because it falsely implied MPSC tolerance (fix `15face0`: payload copy, then `Thread.MemoryBarrier`, then `Volatile.Write` of `WriteIdx`); the old `SharedMemorySink` name survives as an `[Obsolete]` shim (`src/Relay/Sinks/_Compat/SharedMemorySink.cs`, commit `cb598bb`, CHANGELOG plans removal in 2.0) and `SharedMemorySpscReceiver<TState>` validates the same magic on construction I: sources `src/Relay/Sinks/SharedMemorySpscSink.cs` (XML remarks), `docs/TOPOLOGY.md` (SharedMemorySpscSink block), `CHANGELOG.md`; the cost stated in the source is ~10–30 extra cycles per frame for the publish barrier (a Codex estimate, not a measurement recorded here); alternatives considered are not recorded

## ADR-10: Http and Observability sinks live in separate assemblies referencing `Relay`, not in `Relay` itself

#2026-04-26 ADR-10: W: rationale not recorded; the scaffold commit `f1887a9` ("phase3.0 scaffold Relay.Sinks.Http + Relay.Sinks.Observability projects") carries no message body D: `Relay.Sinks.Http` (`HttpBatchSink`, built on `BatchSink`) and `Relay.Sinks.Observability` (`SeqSink`, built on `HttpBatchSink`) are separate NuGet-packaged projects, each with its own `PackageId`; `Relay.Sinks.Http` references `Relay`, `Relay.Sinks.Observability` references `Relay` and `Relay.Sinks.Http`; `BatchSink` itself stays in `Relay` I: the two satellite assemblies add only inbox `System.Net.Http` (since ADR-11 all three reference `Prim`), which keeps the core assembly free of HTTP-stack usage; whether that was the original motivation is not recorded; alternatives considered are not recorded

## ADR-11: Production dependency on Prim

#2026-12-29 ADR-11: W: internal clock/ring/affinity/native-buffer copies diverged across the framework repos D: reference Prim `[0.2.2]` (BCL-only) and delete the internal copies; byte rings stay; `MemorySink<T>` keeps `calloc` through the internal `LazyNativeBuffer`, because Prim clears every page and the 512 MB default would become resident; quiet-host BDN parity against v1.2.1 runs after the merge (S31, owner 2026-12-30) X: shared source package (N anchors, N types); eager allocation in `MemorySink<T>` R: Prim regresses a hot path beyond the gate; consumers must pin the same exact Prim I: "zero production dependencies" becomes "Prim only"; a typed queue sink used after `Dispose` faults with `NullReferenceException` instead of touching freed memory (idle threads only; a full ring still returns false); `Relay` and its satellites upgrade together, because 1.2.x satellites call the deleted internal clock; owner OK recorded in Libs spec O7

## ADR-12: Framework packages come from GitHub Packages only

#2026-12-30 ADR-12: W: a feed folder on one machine cannot serve cloud sessions or hosted CI D: Libs ADR D3: `NuGet.config` maps own ids only to `github-brunomaida`; credential `%GITHUB_PACKAGES_TOKEN%` (`read:packages`), which the workflows fill with the workflow token; lock files are committed and CI restores with `--locked-mode`; this replaces the global `libs/*.dll` rule for these packages X: a second source for own ids (an unreachable one can fail the restore); a CI-only config file R: the feed moves I: a cold restore needs GitHub online and a token, which GitHub asks even for public packages; Prim is public, so a token of any account works

## ADR-13: `Relay.Pipes` accepts payloads that are not a multiple of 64 bytes

#2026-12-31 ADR-13: W: Wave's `QuoteSnapshot` has 40 bytes; padding it to 64 adds 60% to every pipe write, to avoid some false sharing on a warm path D: `PipeBroadcastSink<T>` and `ReconnectingPipeReader<T>` take any `unmanaged` `T`, an exception to ADR-4 for this assembly only; the XML docs recommend a multiple of 64 at high rates X: pad the payload; a wire struct apart from the ring struct (one more copy per item) R: a measured cost of false sharing on this path I: a `T` of another size cannot use a typed queue sink as `Next`, whose constructor rejects it
