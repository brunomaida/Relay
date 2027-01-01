# Implementation Report — s32-wiring-refresh

- **Branch:** `chore/261231-s32-wiring-refresh`
- **Range:** `origin/devel..HEAD`
- **Período:** 2026-12-31 20:59 → 2027-01-01 01:54
- **Status:** `final`
- **Gerado em:** 2027-01-01 01:54

## Resumo

Closes leaf S32: accepted `.swan/` scan of commit `467c2b5547c62414ef9bd5afa93610e7d6524c50` (leaf branch, source of `develop` `37fe523` unchanged), made in a cloud VM by option B of the SWAN S10.17 spec, with SWAN `892ed6a95bf382bf45ca37dbba07d9d7b12eaf25`. Seed: the scan of `65284f9` with the owner-confirmed `.swan/relinks.json` (`GA PASS`, 41 of 41 listed routes active).

## Mudanças

### Added (6)

- `.swan/ports.found.json` (+3952/-0, config)
- `.swan/relinks.json` (+6/-0, config)
- `.swan/scan-report.json` (+1462/-0, config)
- `.swan/tests.json` (+892/-0, test)
- `changelog.d/chore-261231-s32-wiring-refresh.md` (+26/-0, doc)
- `metron.exclusions.json` (+1/-0, config)

### Changed (9)

- `.swan/aliases.json` (+141/-141, config)
- `.swan/deps.json` (+35/-0, config)
- `.swan/edges.jsonl` (+2721/-44, other)
- `.swan/nodes.jsonl` (+3020/-58, other)
- `.swan/routes.json` (+12477/-48, config)
- `.swan/swan.json` (+126/-1, config)
- `docs/roadmap.config.json` (+7/-0, doc)
- `docs/roadmap.data.json` (+44/-1, doc)
- `docs/roadmap.md` (+1/-0, doc)

### Changelog fragment

**chore/261231-s32-wiring-refresh — 2026-12-31:**
- Closes leaf S32: accepted `.swan/` scan of commit `467c2b5547c62414ef9bd5afa93610e7d6524c50` (leaf branch, source of `develop` `37fe523` unchanged), made in a cloud VM by option B of the SWAN S10.17 spec, with SWAN `892ed6a95bf382bf45ca37dbba07d9d7b12eaf25`. Seed: the scan of `65284f9` with the owner-confirmed `.swan/relinks.json` (`GA PASS`, 41 of 41 listed routes active).
- `metron.exclusions.json` registers the repo in Metron with an empty list. `metron inventory` (Metron `3b1a686`) exits 0: 2151 members, 2266 edges, 0 routes.
- `8006079c`: proof by reading the code; the linked test is Windows only and did not run.
- `cc2fb93e`: the linked test passes on Linux and covers each hop of the direct path.
- `1ca71dc5`, `648cbaf0`, `9dd18763`: excluded, S30 removed a step of each route. Their rows are still in `swan.links.json`. SWAN S10.17 Part B removes them in a Relay commit, with a rescan, before the refreeze pins that commit.

## Arquivos tocados

### test (1)

- [`.swan/tests.json`](../../../.swan/tests.json) — A (+892/-0)

### doc (4)

- [`changelog.d/chore-261231-s32-wiring-refresh.md`](../../../changelog.d/chore-261231-s32-wiring-refresh.md) — A (+26/-0)
- [`docs/roadmap.config.json`](../../roadmap.config.json) — M (+7/-0)
- [`docs/roadmap.data.json`](../../roadmap.data.json) — M (+44/-1)
- [`docs/roadmap.md`](../../roadmap.md) — M (+1/-0)

### config (8)

- [`.swan/aliases.json`](../../../.swan/aliases.json) — M (+141/-141)
- [`.swan/deps.json`](../../../.swan/deps.json) — M (+35/-0)
- [`.swan/ports.found.json`](../../../.swan/ports.found.json) — A (+3952/-0)
- [`.swan/relinks.json`](../../../.swan/relinks.json) — A (+6/-0)
- [`.swan/routes.json`](../../../.swan/routes.json) — M (+12477/-48)
- [`.swan/scan-report.json`](../../../.swan/scan-report.json) — A (+1462/-0)
- [`.swan/swan.json`](../../../.swan/swan.json) — M (+126/-1)
- [`metron.exclusions.json`](../../../metron.exclusions.json) — A (+1/-0)

### other (2)

- [`.swan/edges.jsonl`](../../../.swan/edges.jsonl) — M (+2721/-44)
- [`.swan/nodes.jsonl`](../../../.swan/nodes.jsonl) — M (+3020/-58)

## Testes

_Sem testes adicionados ou modificados no range._

## Commits ↔ changelog

- **chore/261231-s32-wiring-refresh — 2026-12-31:** Closes leaf S32: accepted `.swan/` scan of commit `467c2b5547c62414ef9bd5afa93610e7d6524c50` (leaf branch, source of `develop` `37fe523` unchanged), made in a cloud VM by option B of the SWAN S10.17 spec, with SWAN `892ed6a95bf382bf45ca37dbba07d9d7b12eaf25`. Seed: the scan of `65284f9` with the owner-confirmed `.swan/relinks.json` (`GA PASS`, 41 of 41 listed routes active).
  - [`657ddd2`](https://github.com/brunomaida/relay/commit/657ddd2938284f89505735cb561488eeab4c7c27) docs(S32): register the wiring refresh leaf
  - [`467c2b5`](https://github.com/brunomaida/relay/commit/467c2b5547c62414ef9bd5afa93610e7d6524c50) chore(S32): seed .swan from the scan of 65284f9
  - [`f375847`](https://github.com/brunomaida/relay/commit/f375847408d07394be28c31763eb101132dbd79a) chore(S32): register the repo in Metron
  - [`6c2d0c4`](https://github.com/brunomaida/relay/commit/6c2d0c40b87b88d82149eb55380f0940d44700a9) feat(S32): rescan .swan at 467c2b5
  - [`dfa8136`](https://github.com/brunomaida/relay/commit/dfa81364559652b67683fbfdacf3fd67dd7878ae) docs(S32): add the changelog fragment
  - [`297488b`](https://github.com/brunomaida/relay/commit/297488bc40ad3c6c04b344af2827df8e5bae0769) chore(S32): regenerate roadmap data
  - [`0c1893a`](https://github.com/brunomaida/relay/commit/0c1893a8a7ee3f5ec38f9ac798e466df79835765) docs(S32): correct the relinks reference and the fragment after review
- **chore/261231-s32-wiring-refresh — 2026-12-31:** `metron.exclusions.json` registers the repo in Metron with an empty list. `metron inventory` (Metron `3b1a686`) exits 0: 2151 members, 2266 edges, 0 routes.
  - [`f375847`](https://github.com/brunomaida/relay/commit/f375847408d07394be28c31763eb101132dbd79a) chore(S32): register the repo in Metron
- **chore/261231-s32-wiring-refresh — 2026-12-31:** `8006079c`: proof by reading the code; the linked test is Windows only and did not run.
  - [`657ddd2`](https://github.com/brunomaida/relay/commit/657ddd2938284f89505735cb561488eeab4c7c27) docs(S32): register the wiring refresh leaf
  - [`467c2b5`](https://github.com/brunomaida/relay/commit/467c2b5547c62414ef9bd5afa93610e7d6524c50) chore(S32): seed .swan from the scan of 65284f9
  - [`f375847`](https://github.com/brunomaida/relay/commit/f375847408d07394be28c31763eb101132dbd79a) chore(S32): register the repo in Metron
  - [`6c2d0c4`](https://github.com/brunomaida/relay/commit/6c2d0c40b87b88d82149eb55380f0940d44700a9) feat(S32): rescan .swan at 467c2b5
  - [`dfa8136`](https://github.com/brunomaida/relay/commit/dfa81364559652b67683fbfdacf3fd67dd7878ae) docs(S32): add the changelog fragment
  - [`297488b`](https://github.com/brunomaida/relay/commit/297488bc40ad3c6c04b344af2827df8e5bae0769) chore(S32): regenerate roadmap data
  - [`0c1893a`](https://github.com/brunomaida/relay/commit/0c1893a8a7ee3f5ec38f9ac798e466df79835765) docs(S32): correct the relinks reference and the fragment after review
  - [`cec106b`](https://github.com/brunomaida/relay/commit/cec106ba38aec1f71bf72b5755a77f23053c4a8a) chore: regenerate docs index and roadmap data
- **chore/261231-s32-wiring-refresh — 2026-12-31:** `cc2fb93e`: the linked test passes on Linux and covers each hop of the direct path.
  - [`657ddd2`](https://github.com/brunomaida/relay/commit/657ddd2938284f89505735cb561488eeab4c7c27) docs(S32): register the wiring refresh leaf
  - [`467c2b5`](https://github.com/brunomaida/relay/commit/467c2b5547c62414ef9bd5afa93610e7d6524c50) chore(S32): seed .swan from the scan of 65284f9
  - [`f375847`](https://github.com/brunomaida/relay/commit/f375847408d07394be28c31763eb101132dbd79a) chore(S32): register the repo in Metron
  - [`6c2d0c4`](https://github.com/brunomaida/relay/commit/6c2d0c40b87b88d82149eb55380f0940d44700a9) feat(S32): rescan .swan at 467c2b5
  - [`dfa8136`](https://github.com/brunomaida/relay/commit/dfa81364559652b67683fbfdacf3fd67dd7878ae) docs(S32): add the changelog fragment
  - [`297488b`](https://github.com/brunomaida/relay/commit/297488bc40ad3c6c04b344af2827df8e5bae0769) chore(S32): regenerate roadmap data
  - [`0c1893a`](https://github.com/brunomaida/relay/commit/0c1893a8a7ee3f5ec38f9ac798e466df79835765) docs(S32): correct the relinks reference and the fragment after review
  - [`cec106b`](https://github.com/brunomaida/relay/commit/cec106ba38aec1f71bf72b5755a77f23053c4a8a) chore: regenerate docs index and roadmap data
- **chore/261231-s32-wiring-refresh — 2026-12-31:** `1ca71dc5`, `648cbaf0`, `9dd18763`: excluded, S30 removed a step of each route. Their rows are still in `swan.links.json`. SWAN S10.17 Part B removes them in a Relay commit, with a rescan, before the refreeze pins that commit.
  - [`467c2b5`](https://github.com/brunomaida/relay/commit/467c2b5547c62414ef9bd5afa93610e7d6524c50) chore(S32): seed .swan from the scan of 65284f9
  - [`6c2d0c4`](https://github.com/brunomaida/relay/commit/6c2d0c40b87b88d82149eb55380f0940d44700a9) feat(S32): rescan .swan at 467c2b5

### Todos os commits

- [`657ddd2`](https://github.com/brunomaida/relay/commit/657ddd2938284f89505735cb561488eeab4c7c27) docs(S32): register the wiring refresh leaf
- [`467c2b5`](https://github.com/brunomaida/relay/commit/467c2b5547c62414ef9bd5afa93610e7d6524c50) chore(S32): seed .swan from the scan of 65284f9
- [`f375847`](https://github.com/brunomaida/relay/commit/f375847408d07394be28c31763eb101132dbd79a) chore(S32): register the repo in Metron
- [`6c2d0c4`](https://github.com/brunomaida/relay/commit/6c2d0c40b87b88d82149eb55380f0940d44700a9) feat(S32): rescan .swan at 467c2b5
- [`dfa8136`](https://github.com/brunomaida/relay/commit/dfa81364559652b67683fbfdacf3fd67dd7878ae) docs(S32): add the changelog fragment
- [`297488b`](https://github.com/brunomaida/relay/commit/297488bc40ad3c6c04b344af2827df8e5bae0769) chore(S32): regenerate roadmap data
- [`0c1893a`](https://github.com/brunomaida/relay/commit/0c1893a8a7ee3f5ec38f9ac798e466df79835765) docs(S32): correct the relinks reference and the fragment after review
- [`cec106b`](https://github.com/brunomaida/relay/commit/cec106ba38aec1f71bf72b5755a77f23053c4a8a) chore: regenerate docs index and roadmap data

## Custo (tokens + tempo)

_Sem sessões Claude detectadas no range._
