---
adr: none
---

### test/270101-0-s34-drain-route-tests — 2027-01-01

#### Added
- Leaf S34: one gated flow test for each of the eight shutdown-drain hot routes (`d72ad005`, `f91df968`, `66972ff1`, `c1b2b8eb`, `9853a82e`, `4b709028`, `efcd117b`, `5c8643c0`), in `ShutdownDrain*RouteTests.cs`. `HeldBacklog` holds the consumer on one write until `Stop` flipped `_running`, so the drained remainder never depends on timing. `d72ad005` is skipped off Linux and macOS.

#### Changed
- The comments of `PacketSinkTryEnqueueDrainRouteTests` say that its tests cover drain behaviour and prove no SWAN route.
- `.swan/` rescanned at `2121290a319905e6a4c170356f05e95ee003d5b1` with SWAN `07916fb594db71af34b232a842f9f24f211b4ed7`. 32 new routes, all entered by a test method: none is a hot-route candidate. SWAN pins the commit that holds this `.swan/`, so this branch is merged with `--no-ff` and never rebased.

| GA row | Result |
|---|---|
| 1 restore | PASS: exit 0, no package packed, no lock re-evaluated |
| 2 areas | PASS: 6 of 6 `semantic` |
| 3 old ids | PASS: 624 old ids, none gone; 12 `unresolved`, each with its reason |
| 4 protected routes | PASS, no new owner line: 46 linked, 44 active, 2 ambiguous (`8006079c`, `cc2fb93e`, accepted in S32) |
| 5 validate | PASS: exit 0, `gap` 2468, `warn` 10 |
| 6 steady state | PASS: 0 files written in round 3; first round 644 active, 10 ambiguous, 32 new, 0 retired, 12 unresolved, 656 total |

#### Perf
Perf: none — tests, analysis data and docs only, no file in `src/` changed.
