---
adr: updated
budget: CLAUDE.md +385 Relay.Pipes warm scope, sink row and size-rule exception; docs/TOPOLOGY.md +699 Relay.Pipes assembly, tier and dependency rows, stop-order exception
---

### feature/261230-s28-relay-pipes — 2026-12-31

#### Added
- `Relay.Pipes`, a new add-on package: `PipeBroadcastSink<T>` sends every item to up to N named-pipe clients, each with its own ring and thread, and `ReconnectingPipeReader<T>` reads them and connects again after a server restart. Delivery is live only: nothing is kept for an absent client.
- Each connection starts with an 8-byte handshake (`RLP`, version, record size). Pipes that send raw structs only are not compatible: change both ends in the same release.
- Any `unmanaged` payload size is accepted in this assembly only ([ADR-13](../docs/architecture-decisions.md)).
- `PipeBroadcastSinkBenchmarks`: `Enqueue` with 0, 1 and 4 clients.
- [Design](../docs/superpowers/specs/2026-12-28-s28-relay-pipes-design.md) and [plan](../docs/superpowers/plans/2026-12-28-s28-relay-pipes.md) for S28.

#### Changed
- The hot path tier lists the three existing projects instead of `src/`; `src/Relay.Pipes/` is warm.

#### Perf
Perf: none — `src/Relay` is unchanged; no official baseline of the new sink exists yet (S28, pending on a quiet host).
