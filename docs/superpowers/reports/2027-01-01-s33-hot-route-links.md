# Implementation Report — s33-hot-route-links

- **Branch:** `chore/270101-0-s33-hot-route-links`
- **Range:** `origin/devel..HEAD`
- **Período:** 2027-01-01 11:44 → 2027-01-01 11:48
- **Status:** `final`
- **Gerado em:** 2027-01-01 12:45

## Resumo

Leaf S33: the three rows of `.swan/swan.links.json` whose routes the owner excluded on 2026-12-31 (`…packetpredicate.invoke.1ca71dc5`, `…filestream.write.648cbaf0`, `…filestream.write.9dd18763`). S30 replaced the step `TryDrainToPrev → PacketSink.Enqueue` with `TryDrainIn`, so their tests no longer prove them. The tests stay, unlinked.

## Mudanças

### Added (1)

- `changelog.d/chore-270101-0-s33-hot-route-links.md` (+23/-0, doc)

### Changed (7)

- `.swan/routes.json` (+2/-2, config)
- `.swan/swan.json` (+2/-2, config)
- `.swan/swan.links.json` (+0/-15, config)
- `.swan/tests.json` (+0/-76, test)
- `docs/roadmap.config.json` (+2/-1, doc)
- `docs/roadmap.data.json` (+27/-7, doc)
- `docs/roadmap.md` (+1/-0, doc)

### Changelog fragment

**chore/270101-0-s33-hot-route-links — 2027-01-01:**
- Leaf S33: the three rows of `.swan/swan.links.json` whose routes the owner excluded on 2026-12-31 (`…packetpredicate.invoke.1ca71dc5`, `…filestream.write.648cbaf0`, `…filestream.write.9dd18763`). S30 replaced the step `TryDrainToPrev → PacketSink.Enqueue` with `TryDrainIn`, so their tests no longer prove them. The tests stay, unlinked.
- `.swan/` rescanned at `3c7602857d77d36b621c2a392874516b9199af73` with SWAN `892ed6a95bf382bf45ca37dbba07d9d7b12eaf25`, from the accepted `.swan/` of S32, by the SWAN S10.17 recipe. `tests.json` loses the same three rows and the `rank` of `rp34` and `648cbaf0` swaps, because the rank counts linked tests. No route, node or edge changes. SWAN pins the commit that holds this `.swan/` in its frozen hot-route list, so this branch is merged with `--no-ff` and never rebased.

## Arquivos tocados

### test (1)

- [`.swan/tests.json`](../../../.swan/tests.json) — M (+0/-76)

### doc (4)

- [`changelog.d/chore-270101-0-s33-hot-route-links.md`](../../../changelog.d/chore-270101-0-s33-hot-route-links.md) — A (+23/-0)
- [`docs/roadmap.config.json`](../../roadmap.config.json) — M (+2/-1)
- [`docs/roadmap.data.json`](../../roadmap.data.json) — M (+27/-7)
- [`docs/roadmap.md`](../../roadmap.md) — M (+1/-0)

### config (3)

- [`.swan/routes.json`](../../../.swan/routes.json) — M (+2/-2)
- [`.swan/swan.json`](../../../.swan/swan.json) — M (+2/-2)
- [`.swan/swan.links.json`](../../../.swan/swan.links.json) — M (+0/-15)

## Testes

_Sem testes adicionados ou modificados no range._

## Commits ↔ changelog

- **chore/270101-0-s33-hot-route-links — 2027-01-01:** Leaf S33: the three rows of `.swan/swan.links.json` whose routes the owner excluded on 2026-12-31 (`…packetpredicate.invoke.1ca71dc5`, `…filestream.write.648cbaf0`, `…filestream.write.9dd18763`). S30 replaced the step `TryDrainToPrev → PacketSink.Enqueue` with `TryDrainIn`, so their tests no longer prove them. The tests stay, unlinked.
  - [`84c3c8d`](https://github.com/brunomaida/Relay/commit/84c3c8d9795a66a6f8ae21bb7d852ce104943101) docs(S33): register the hot-route links leaf (S10.17 Task 2)
  - [`3c76028`](https://github.com/brunomaida/Relay/commit/3c7602857d77d36b621c2a392874516b9199af73) chore(S33): remove the test links of the three excluded hot routes (S10.17 Task 2)
  - [`452087e`](https://github.com/brunomaida/Relay/commit/452087e9992d3f2661feaaa02f803c7199f97afb) feat(S33): rescan .swan at 3c76028 (S10.17 Task 2)
  - [`121ac52`](https://github.com/brunomaida/Relay/commit/121ac52462b66d2cc62fb8f78f8655eb8910fe70) docs(S33): add the changelog fragment (S10.17 Task 2)
- **chore/270101-0-s33-hot-route-links — 2027-01-01:** `.swan/` rescanned at `3c7602857d77d36b621c2a392874516b9199af73` with SWAN `892ed6a95bf382bf45ca37dbba07d9d7b12eaf25`, from the accepted `.swan/` of S32, by the SWAN S10.17 recipe. `tests.json` loses the same three rows and the `rank` of `rp34` and `648cbaf0` swaps, because the rank counts linked tests. No route, node or edge changes. SWAN pins the commit that holds this `.swan/` in its frozen hot-route list, so this branch is merged with `--no-ff` and never rebased.
  - [`84c3c8d`](https://github.com/brunomaida/Relay/commit/84c3c8d9795a66a6f8ae21bb7d852ce104943101) docs(S33): register the hot-route links leaf (S10.17 Task 2)
  - [`3c76028`](https://github.com/brunomaida/Relay/commit/3c7602857d77d36b621c2a392874516b9199af73) chore(S33): remove the test links of the three excluded hot routes (S10.17 Task 2)
  - [`452087e`](https://github.com/brunomaida/Relay/commit/452087e9992d3f2661feaaa02f803c7199f97afb) feat(S33): rescan .swan at 3c76028 (S10.17 Task 2)
  - [`121ac52`](https://github.com/brunomaida/Relay/commit/121ac52462b66d2cc62fb8f78f8655eb8910fe70) docs(S33): add the changelog fragment (S10.17 Task 2)

### Todos os commits

- [`84c3c8d`](https://github.com/brunomaida/Relay/commit/84c3c8d9795a66a6f8ae21bb7d852ce104943101) docs(S33): register the hot-route links leaf (S10.17 Task 2)
- [`3c76028`](https://github.com/brunomaida/Relay/commit/3c7602857d77d36b621c2a392874516b9199af73) chore(S33): remove the test links of the three excluded hot routes (S10.17 Task 2)
- [`452087e`](https://github.com/brunomaida/Relay/commit/452087e9992d3f2661feaaa02f803c7199f97afb) feat(S33): rescan .swan at 3c76028 (S10.17 Task 2)
- [`121ac52`](https://github.com/brunomaida/Relay/commit/121ac52462b66d2cc62fb8f78f8655eb8910fe70) docs(S33): add the changelog fragment (S10.17 Task 2)

## Custo (tokens + tempo)

_Sem sessões Claude detectadas no range._
