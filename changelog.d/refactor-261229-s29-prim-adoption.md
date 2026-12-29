---
adr: updated
---

### refactor/261229-s29-prim-adoption — 2026-12-29

#### Changed
- Relay now depends on `Prim`, pinned as `[0.2.1]`: the typed rings, clock, thread affinity and aligned native buffer come from it, and the internal copies are gone ([ADR-11](../docs/architecture-decisions.md)). No public API change. `Relay.Sinks.Http` and `Relay.Sinks.Observability` now list Prim too. Consumers that also reference Prim must pin the same version.
- **Upgrade `Relay`, `Relay.Sinks.Http` and `Relay.Sinks.Observability` together.** The 1.2.0 satellites call an internal clock that is gone: on the new `Relay`, their consumer thread stops with `TypeLoadException` at the first flush. NuGet does not report the mismatch.
- A typed queue sink used after `Dispose` now throws `NullReferenceException`, except a full SPSC ring, which still refuses the item. Before, it read or wrote freed native memory.
- Dispose fallbacks before the head. A fallback that drains to a disposed predecessor stops with `NullReferenceException` and loses its backlog; before, it wrote to freed memory.
- Hosted CI restores Prim from GitHub Packages through `NuGet.ci.config` and also runs on Windows. It no longer gates or publishes: `release.yml` only packs.

#### Added
- `BatchConsumeBenchmarks`: publish plus drain of 1, 4 and 32 items.
- [Design](../docs/superpowers/specs/2026-12-29-s29-prim-adoption-design.md) and [plan](../docs/superpowers/plans/2026-12-29-s29-prim-adoption.md) for S29.
