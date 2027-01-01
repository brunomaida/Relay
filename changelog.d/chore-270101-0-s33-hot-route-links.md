---
adr: none
---

### chore/270101-0-s33-hot-route-links — 2027-01-01

#### Removed
- Leaf S33: the three rows of `.swan/swan.links.json` whose routes the owner excluded on 2026-12-31 (`…packetpredicate.invoke.1ca71dc5`, `…filestream.write.648cbaf0`, `…filestream.write.9dd18763`). S30 replaced the step `TryDrainToPrev → PacketSink.Enqueue` with `TryDrainIn`, so their tests no longer prove them. The tests stay, unlinked.

#### Changed
- `.swan/` rescanned at `3c7602857d77d36b621c2a392874516b9199af73` with SWAN `892ed6a95bf382bf45ca37dbba07d9d7b12eaf25`, from the accepted `.swan/` of S32, by the SWAN S10.17 recipe. `tests.json` loses the same three rows and the `rank` of `rp34` and `648cbaf0` swaps, because the rank counts linked tests. No route, node or edge changes. SWAN pins the commit that holds this `.swan/` in its frozen hot-route list, so this branch is merged with `--no-ff` and never rebased.

| GA row | Result |
|---|---|
| 1 restore | PASS: exit 0, no package packed, no lock re-evaluated |
| 2 areas | PASS: 6 of 6 `semantic` |
| 3 old ids | PASS: 624 old ids, none gone; 12 `unresolved`, each with its reason in `.swan/scan-report.json` |
| 4 protected routes | PASS, no new owner line: 38 linked, 36 active, 2 ambiguous (`8006079c`, `cc2fb93e`, accepted in S32) |
| 5 validate | PASS: exit 0, `gap` 2361, `warn` 10 |
| 6 steady state | PASS: 0 files written in round 3; first round 612 active, 10 ambiguous, 0 new, 0 retired, 12 unresolved, 624 total |

#### Perf
Perf: none — analysis data and docs only, no source file changed.
