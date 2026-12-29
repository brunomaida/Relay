---
adr: updated
budget: docs/TOPOLOGY.md +60 names the Prim types that replace the deleted internal ones
---

### refactor/261229-s29-prim-adoption — 2026-12-29

#### Changed
- Relay now depends on `Prim`, pinned as `[0.2.1]`: the typed rings, clock, thread affinity and aligned native buffer come from it, and the internal copies are gone ([ADR-11](../docs/architecture-decisions.md)). No public API change. Consumers that also reference Prim must pin the same version.
- A queue sink used after `Dispose` now throws `NullReferenceException`. Before, it read or wrote freed native memory.
- Hosted CI no longer gates or publishes: `build.yml` cannot restore Prim until a remote feed exists, and `release.yml` only packs.

#### Added
- `BatchConsumeBenchmarks`: publish plus drain of 1, 4 and 32 items.
- [Design](../docs/superpowers/specs/2026-12-29-s29-prim-adoption-design.md) and [plan](../docs/superpowers/plans/2026-12-29-s29-prim-adoption.md) for S29.
