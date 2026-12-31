---
adr: none
---

### fix/261231-s28-windows-discard-count — 2026-12-31

#### Fixed
- `Relay.Pipes` tests: `Disconnect_LeftoverItems_CountedAndNotSentToNextClient` failed on Windows, where a write blocked by a client that leaves ends as a success and its batch is not counted. The test now expects the full ring there.

#### Docs
- `PipeBroadcastSink<T>.DiscardedOnDisconnect`: the XML docs say that items already taken by the operating system are not counted.

#### Perf
Perf: none — tests and docs only.
