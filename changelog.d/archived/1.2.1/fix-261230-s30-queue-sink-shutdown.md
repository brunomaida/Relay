---
adr: none
budget: CLAUDE.md +286 shutdown drain contract replaces the wrong recovery text; docs/TOPOLOGY.md +867 TryDrainIn answers per sink type and shutdown order
---

### fix/261230-s30-queue-sink-shutdown — 2026-12-30

#### Fixed
- Queue sinks (typed and packet, SPSC and MPSC): the shutdown drain to `Prev` could run forever when `Prev` was full or a `ForkSink`, because refused items came back through `Prev.Next`. `Stop` then timed out, and in the typed sinks `Dispose` freed the native ring under the live consumer: an uncatchable `AccessViolationException`. Present in the published 1.2.0. The drain now ends at the first refusal or at the `Stop` deadline.
- Typed queue sinks: `Dispose` keeps the native ring while the consumer thread is alive; a later `Dispose` frees it.
- The backlog of a fallback was lost when `Prev` had already stopped, or was a `MultiSink`, `Multi2Sink`, `MemorySink` or `HttpBatchSink`/`SeqSink` whose last request failed. The fallback now writes those items to its own backend.
- An exception from the final `FlushBackend` or `DisposeBackend` ended the process. It now goes to `ConsumerException`, and `DisposeBackend` always runs.

#### Changed
- At shutdown a fallback no longer moves its backlog into a `ForkSink`, `MultiSink`, `Multi2Sink`, `Multi2PacketSink`, `MemorySink` or `SharedMemorySpscSink` predecessor.

#### Docs
- `README.md`, `docs/TOPOLOGY.md`: the `Prev` drain runs at shutdown only, never on recovery; every queue sink needs its own `Start()`; producers stop first, then the sinks from last to first. Examples 1, 2, 3, 4 and 6 fixed; `DrainTo` limits stated.

#### Perf
- N/A: `Enqueue` and `Accept` are unchanged; the change is on the shutdown path of the consumer thread only.
