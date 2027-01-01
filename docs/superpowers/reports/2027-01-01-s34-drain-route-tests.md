# Implementation Report — s34-drain-route-tests

- **Branch:** `test/270101-0-s34-drain-route-tests`
- **Range:** `origin/devel..HEAD`
- **Período:** 2027-01-01 12:52 → 2027-01-01 15:02
- **Status:** `final`
- **Gerado em:** 2027-01-01 15:24

## Resumo

Leaf S34: one gated flow test for each of the eight shutdown-drain hot routes (`d72ad005`, `f91df968`, `66972ff1`, `c1b2b8eb`, `9853a82e`, `4b709028`, `efcd117b`, `5c8643c0`), in `ShutdownDrain*RouteTests.cs`. `HeldBacklog` holds the consumer on one write until `Stop` flipped `_running`, so the drained remainder never depends on timing.

## Mudanças

### Added (5)

- `changelog.d/test-270101-0-s34-drain-route-tests.md` (+24/-0, test)
- `tests/Relay.Tests/SwanRoutes/HeldBacklog.cs` (+135/-0, test)
- `tests/Relay.Tests/SwanRoutes/ShutdownDrainCascadeRouteTests.cs` (+185/-0, test)
- `tests/Relay.Tests/SwanRoutes/ShutdownDrainToPrevRouteTests.cs` (+135/-0, test)
- `tests/Relay.Tests/SwanRoutes/ShutdownDrainUnixSocketRouteTests.cs` (+78/-0, test)

### Changed (12)

- `.swan/edges.jsonl` (+123/-20, other)
- `.swan/nodes.jsonl` (+83/-21, other)
- `.swan/ports.found.json` (+75/-3, config)
- `.swan/routes.json` (+806/-206, config)
- `.swan/scan-report.json` (+53/-29, config)
- `.swan/swan.json` (+2/-2, config)
- `.swan/swan.links.json` (+40/-0, config)
- `.swan/tests.json` (+224/-0, test)
- `docs/roadmap.config.json` (+2/-1, doc)
- `docs/roadmap.data.json` (+36/-5, doc)
- `docs/roadmap.md` (+1/-0, doc)
- `tests/Relay.Tests/SwanRoutes/PacketSinkTryEnqueueDrainRouteTests.cs` (+11/-12, test)

### Changelog fragment

**test/270101-0-s34-drain-route-tests — 2027-01-01:**
- Leaf S34: one gated flow test for each of the eight shutdown-drain hot routes (`d72ad005`, `f91df968`, `66972ff1`, `c1b2b8eb`, `9853a82e`, `4b709028`, `efcd117b`, `5c8643c0`), in `ShutdownDrain*RouteTests.cs`. `HeldBacklog` holds the consumer on one write until `Stop` flipped `_running`, so the drained remainder never depends on timing.
- The comments of `PacketSinkTryEnqueueDrainRouteTests` say that its tests cover drain behaviour and prove no SWAN route.
- `.swan/` rescanned at `80dfc49a409c2445d0d673e76d80792e03bb8255` with SWAN `07916fb594db71af34b232a842f9f24f211b4ed7`. 32 new routes against `develop`, all entered by a test method: none is a hot-route candidate. SWAN pins the commit that holds this `.swan/`, so this branch is merged with `--no-ff` and never rebased.

## Arquivos tocados

### test (7)

- [`.swan/tests.json`](../../../.swan/tests.json) — M (+224/-0)
- [`changelog.d/test-270101-0-s34-drain-route-tests.md`](../../../changelog.d/test-270101-0-s34-drain-route-tests.md) — A (+24/-0)
- [`tests/Relay.Tests/SwanRoutes/HeldBacklog.cs`](../../../tests/Relay.Tests/SwanRoutes/HeldBacklog.cs) — A (+135/-0)
- [`tests/Relay.Tests/SwanRoutes/PacketSinkTryEnqueueDrainRouteTests.cs`](../../../tests/Relay.Tests/SwanRoutes/PacketSinkTryEnqueueDrainRouteTests.cs) — M (+11/-12)
- [`tests/Relay.Tests/SwanRoutes/ShutdownDrainCascadeRouteTests.cs`](../../../tests/Relay.Tests/SwanRoutes/ShutdownDrainCascadeRouteTests.cs) — A (+185/-0)
- [`tests/Relay.Tests/SwanRoutes/ShutdownDrainToPrevRouteTests.cs`](../../../tests/Relay.Tests/SwanRoutes/ShutdownDrainToPrevRouteTests.cs) — A (+135/-0)
- [`tests/Relay.Tests/SwanRoutes/ShutdownDrainUnixSocketRouteTests.cs`](../../../tests/Relay.Tests/SwanRoutes/ShutdownDrainUnixSocketRouteTests.cs) — A (+78/-0)

### doc (3)

- [`docs/roadmap.config.json`](../../roadmap.config.json) — M (+2/-1)
- [`docs/roadmap.data.json`](../../roadmap.data.json) — M (+36/-5)
- [`docs/roadmap.md`](../../roadmap.md) — M (+1/-0)

### config (5)

- [`.swan/ports.found.json`](../../../.swan/ports.found.json) — M (+75/-3)
- [`.swan/routes.json`](../../../.swan/routes.json) — M (+806/-206)
- [`.swan/scan-report.json`](../../../.swan/scan-report.json) — M (+53/-29)
- [`.swan/swan.json`](../../../.swan/swan.json) — M (+2/-2)
- [`.swan/swan.links.json`](../../../.swan/swan.links.json) — M (+40/-0)

### other (2)

- [`.swan/edges.jsonl`](../../../.swan/edges.jsonl) — M (+123/-20)
- [`.swan/nodes.jsonl`](../../../.swan/nodes.jsonl) — M (+83/-21)

## Testes

- **Atributos `[Fact]`/`[Theory]` em arquivos de teste tocados:** 11

**Arquivos:**
- [`tests/Relay.Tests/SwanRoutes/HeldBacklog.cs`](../../../tests/Relay.Tests/SwanRoutes/HeldBacklog.cs)
- [`tests/Relay.Tests/SwanRoutes/PacketSinkTryEnqueueDrainRouteTests.cs`](../../../tests/Relay.Tests/SwanRoutes/PacketSinkTryEnqueueDrainRouteTests.cs)
- [`tests/Relay.Tests/SwanRoutes/ShutdownDrainCascadeRouteTests.cs`](../../../tests/Relay.Tests/SwanRoutes/ShutdownDrainCascadeRouteTests.cs)
- [`tests/Relay.Tests/SwanRoutes/ShutdownDrainToPrevRouteTests.cs`](../../../tests/Relay.Tests/SwanRoutes/ShutdownDrainToPrevRouteTests.cs)
- [`tests/Relay.Tests/SwanRoutes/ShutdownDrainUnixSocketRouteTests.cs`](../../../tests/Relay.Tests/SwanRoutes/ShutdownDrainUnixSocketRouteTests.cs)

## Commits ↔ changelog

- **test/270101-0-s34-drain-route-tests — 2027-01-01:** Leaf S34: one gated flow test for each of the eight shutdown-drain hot routes (`d72ad005`, `f91df968`, `66972ff1`, `c1b2b8eb`, `9853a82e`, `4b709028`, `efcd117b`, `5c8643c0`), in `ShutdownDrain*RouteTests.cs`. `HeldBacklog` holds the consumer on one write until `Stop` flipped `_running`, so the drained remainder never depends on timing.
  - [`e8529a0`](https://github.com/brunomaida/Relay/commit/e8529a0d433b757c882c4f7f71581e422c8f67f5) docs(S34): register the drain-route tests leaf (S10.17 Task 2)
  - [`4b99d33`](https://github.com/brunomaida/Relay/commit/4b99d33e5807e100748c039ca359c4d0972bd339) test(S34): prove the eight shutdown-drain routes with gated flow tests (S10.17 Task 2)
  - [`2121290`](https://github.com/brunomaida/Relay/commit/2121290a319905e6a4c170356f05e95ee003d5b1) chore(S34): link the eight drain-route tests (S10.17 Task 2)
  - [`45b02e7`](https://github.com/brunomaida/Relay/commit/45b02e7292d14f2976ec56f412940f6f2a50d126) feat(S34): rescan .swan at 2121290 (S10.17 Task 2)
  - [`6649053`](https://github.com/brunomaida/Relay/commit/66490536f4e72a23a63ef0a7e43ddb49e0ffb5cf) docs(S34): add the changelog fragment (S10.17 Task 2)
  - [`80dfc49`](https://github.com/brunomaida/Relay/commit/80dfc49a409c2445d0d673e76d80792e03bb8255) test(S34): run the Unix-socket drain test on every platform (S10.17 Task 2)
  - [`09312c1`](https://github.com/brunomaida/Relay/commit/09312c1857125b04bfeeea06715250d0051aaf97) chore(S34): rescan .swan/ at the Unix-socket test change (S10.17 Task 2)
  - [`f906a4c`](https://github.com/brunomaida/Relay/commit/f906a4cbd640eceb81175d8082daf7c57f624aca) docs(S34): update the changelog fragment after the rescan (S10.17 Task 2)
- **test/270101-0-s34-drain-route-tests — 2027-01-01:** The comments of `PacketSinkTryEnqueueDrainRouteTests` say that its tests cover drain behaviour and prove no SWAN route.
  - [`e8529a0`](https://github.com/brunomaida/Relay/commit/e8529a0d433b757c882c4f7f71581e422c8f67f5) docs(S34): register the drain-route tests leaf (S10.17 Task 2)
  - [`4b99d33`](https://github.com/brunomaida/Relay/commit/4b99d33e5807e100748c039ca359c4d0972bd339) test(S34): prove the eight shutdown-drain routes with gated flow tests (S10.17 Task 2)
  - [`2121290`](https://github.com/brunomaida/Relay/commit/2121290a319905e6a4c170356f05e95ee003d5b1) chore(S34): link the eight drain-route tests (S10.17 Task 2)
  - [`45b02e7`](https://github.com/brunomaida/Relay/commit/45b02e7292d14f2976ec56f412940f6f2a50d126) feat(S34): rescan .swan at 2121290 (S10.17 Task 2)
  - [`80dfc49`](https://github.com/brunomaida/Relay/commit/80dfc49a409c2445d0d673e76d80792e03bb8255) test(S34): run the Unix-socket drain test on every platform (S10.17 Task 2)
  - [`09312c1`](https://github.com/brunomaida/Relay/commit/09312c1857125b04bfeeea06715250d0051aaf97) chore(S34): rescan .swan/ at the Unix-socket test change (S10.17 Task 2)
- **test/270101-0-s34-drain-route-tests — 2027-01-01:** `.swan/` rescanned at `80dfc49a409c2445d0d673e76d80792e03bb8255` with SWAN `07916fb594db71af34b232a842f9f24f211b4ed7`. 32 new routes against `develop`, all entered by a test method: none is a hot-route candidate. SWAN pins the commit that holds this `.swan/`, so this branch is merged with `--no-ff` and never rebased.
  - [`e8529a0`](https://github.com/brunomaida/Relay/commit/e8529a0d433b757c882c4f7f71581e422c8f67f5) docs(S34): register the drain-route tests leaf (S10.17 Task 2)
  - [`4b99d33`](https://github.com/brunomaida/Relay/commit/4b99d33e5807e100748c039ca359c4d0972bd339) test(S34): prove the eight shutdown-drain routes with gated flow tests (S10.17 Task 2)
  - [`2121290`](https://github.com/brunomaida/Relay/commit/2121290a319905e6a4c170356f05e95ee003d5b1) chore(S34): link the eight drain-route tests (S10.17 Task 2)
  - [`45b02e7`](https://github.com/brunomaida/Relay/commit/45b02e7292d14f2976ec56f412940f6f2a50d126) feat(S34): rescan .swan at 2121290 (S10.17 Task 2)
  - [`80dfc49`](https://github.com/brunomaida/Relay/commit/80dfc49a409c2445d0d673e76d80792e03bb8255) test(S34): run the Unix-socket drain test on every platform (S10.17 Task 2)
  - [`09312c1`](https://github.com/brunomaida/Relay/commit/09312c1857125b04bfeeea06715250d0051aaf97) chore(S34): rescan .swan/ at the Unix-socket test change (S10.17 Task 2)

### Todos os commits

- [`e8529a0`](https://github.com/brunomaida/Relay/commit/e8529a0d433b757c882c4f7f71581e422c8f67f5) docs(S34): register the drain-route tests leaf (S10.17 Task 2)
- [`4b99d33`](https://github.com/brunomaida/Relay/commit/4b99d33e5807e100748c039ca359c4d0972bd339) test(S34): prove the eight shutdown-drain routes with gated flow tests (S10.17 Task 2)
- [`2121290`](https://github.com/brunomaida/Relay/commit/2121290a319905e6a4c170356f05e95ee003d5b1) chore(S34): link the eight drain-route tests (S10.17 Task 2)
- [`45b02e7`](https://github.com/brunomaida/Relay/commit/45b02e7292d14f2976ec56f412940f6f2a50d126) feat(S34): rescan .swan at 2121290 (S10.17 Task 2)
- [`6649053`](https://github.com/brunomaida/Relay/commit/66490536f4e72a23a63ef0a7e43ddb49e0ffb5cf) docs(S34): add the changelog fragment (S10.17 Task 2)
- [`80dfc49`](https://github.com/brunomaida/Relay/commit/80dfc49a409c2445d0d673e76d80792e03bb8255) test(S34): run the Unix-socket drain test on every platform (S10.17 Task 2)
- [`09312c1`](https://github.com/brunomaida/Relay/commit/09312c1857125b04bfeeea06715250d0051aaf97) chore(S34): rescan .swan/ at the Unix-socket test change (S10.17 Task 2)
- [`f906a4c`](https://github.com/brunomaida/Relay/commit/f906a4cbd640eceb81175d8082daf7c57f624aca) docs(S34): update the changelog fragment after the rescan (S10.17 Task 2)

## Custo (tokens + tempo)

_Sem sessões Claude detectadas no range._
