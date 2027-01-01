---
adr: none
---

### chore/261231-s32-wiring-refresh — 2026-12-31

#### Added
- Closes leaf S32: accepted `.swan/` scan of commit `467c2b5547c62414ef9bd5afa93610e7d6524c50` (leaf branch, source of `develop` `37fe523` unchanged), made in a cloud VM by option B of the SWAN S10.17 spec, with SWAN `892ed6a95bf382bf45ca37dbba07d9d7b12eaf25`. Seed: the scan of `65284f9` with the owner-confirmed `.swan/relinks.json` (`GA PASS`, 41 of 41 listed routes active).
- `metron.exclusions.json` registers the repo in Metron with an empty list. `metron inventory` (Metron `3b1a686`) exits 0: 2151 members, 2266 edges, 0 routes.

| GA row | Result |
|---|---|
| 1 restore | PASS: exit 0, no package packed, no lock re-evaluated |
| 2 areas | PASS: 6 of 6 `semantic`, `src/Relay.Pipes` included |
| 3 old ids | PASS: 454 old ids kept; 12 `unresolved`, each with its reason in `.swan/scan-report.json` |
| 4 protected routes | PASS with 5 owner lines: 41 listed and linked, 36 active, 5 ambiguous |
| 5 validate | PASS: exit 0, `gap` 2361, `warn` 10 |
| 6 steady state | PASS: 0 files written in round 3; first round 612 active, 10 ambiguous, 170 new, 0 retired, 12 unresolved, 624 total |

Owner lines of row 4 (owner, 2026-12-31), all `active` to `ambiguous`, ids by their last 8 digits:
- `8006079c`: proof by reading the code; the linked test is Windows only and did not run.
- `cc2fb93e`: the linked test passes on Linux and covers each hop of the direct path.
- `1ca71dc5`, `648cbaf0`, `9dd18763`: excluded, S30 removed a step of each route. Their rows are still in `swan.links.json`. SWAN S10.17 Part B removes them in a Relay commit, with a rescan, before the refreeze pins that commit.

#### Perf
Perf: none — analysis data and docs only, no source file changed.
