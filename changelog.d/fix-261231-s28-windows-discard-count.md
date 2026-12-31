---
adr: none
---

### fix/261231-s28-windows-discard-count — 2026-12-31

#### Fixed
- `Relay.Pipes` tests: `Disconnect_LeftoverItems_CountedAndNotSentToNextClient` failed on Windows, where a write that is blocked when the client leaves can end as a success, so its batch is not counted. The test now expects the full ring there.

#### Docs
- `PipeBroadcastSink<T>.DiscardedOnDisconnect`: the XML docs say that a write that succeeded is not counted, even if the client did not read it.

#### Perf
Perf: none — tests and docs only.
