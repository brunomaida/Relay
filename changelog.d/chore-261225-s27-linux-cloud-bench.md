---
adr: none
slug: chore-261225-s27-linux-cloud-bench
type: chore
---

### Summary
- Bench history gains a second reference: two `linux-cloud` rounds (A1, A2) of `develop` 5a28711, 207 cases each.
- `docs/bench-methodology.md` v2 adds the non-gated `linux-cloud` tag; the Windows gate is unchanged.

### Perf
measured — reference only, no source change
- Report: `docs/reports/2026-12-26-s27-linux-cloud-bench.md`.
- 55 threaded cases differ in B/op from the Windows runs, in fixed steps that also occur within one host; no allocation per item, and no single-operation case differs.
