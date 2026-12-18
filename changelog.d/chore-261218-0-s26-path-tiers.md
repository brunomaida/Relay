---
adr: none
---
### Docs
- Declared Relay's performance tiers for the banned-api hooks (S26): `.claude/config/path-tiers.json` marks `src/` as hot; seven lines outside the `Enqueue → Accept` path (four consumer idle `Thread.Sleep`, the default `_utcNow` clock and two LINQ calls in `RotatingFileSink`) carry `// [cold-path]`. `CLAUDE.md` § Tier and `docs/TOPOLOGY.md` § Assembly Roles state the same scope.

### Perf
- N/A: the `.cs` changes are comments only.
