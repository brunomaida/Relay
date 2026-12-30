# Release Action — v1.2.1

**Date:** 2026-12-30
**Version:** 1.2.1
**Branch:** develop -> master
**Stack:** .NET (Relay.sln)
**Summary:** Fixes the queue sink shutdown: the drain to `Prev` always ends, the native ring is never freed under a live consumer (process crash in 1.2.0), and a fallback keeps its backlog when `Prev` cannot take it. The rest of the release is tests and documentation.

---

## Pre-merge Checklist

| # | Gate | Status | Notes |
|---|------|--------|-------|
| 2a | Correct branch | PASS | on `develop` |
| 2b | Working tree clean | PASS | clean at `3abba91`, before this preparation |
| 2c | Synced with remote | PASS | `develop` = `origin/develop` = `3abba91` before this preparation; the preparation commit is not pushed |
| 2d | No pending branches | PASS | no local ones; `origin/refactor/261229-s29-prim-adoption` (22 commits) excluded from 1.2.1 by the owner |
| 2e | Commit log reviewed | PASS | 100 commits since master |
| 2f | CI green on develop | PASS | [run 52754407836](https://github.com/brunomaida/Relay/actions/runs/52754407836), `3abba91` |
| 3a | Build succeeds (zero warnings) | PASS | `dotnet build Relay.sln -c Release -warnaserror`: 0 warnings, 0 errors |
| 3b | No banned patterns | PASS | the `DateTime.UtcNow` default in the `RotatingFileSink` constructor is the injected-clock fallback, marked `// [cold-path]` |
| 4 | Tests pass | PASS | 326 of 351 passed, 0 failed, 25 skipped (Linux container) |
| 4a | Security test coverage | N/A | no `security-surface:`; the owner confirmed there is no such surface |
| 4b | Web surface | N/A | no `web-surface:` |
| 5.0 | changelog.d fragments consolidated | PASS | 10 fragments; relative links corrected for the new locations |
| 5a | CHANGELOG versioned | PASS | `[1.2.1] - 2026-12-30`, empty `[Unreleased]` above |
| 5b | Project docs up-to-date | PASS | README, TOPOLOGY and CLAUDE.md updated with the shutdown fix |
| 5c | CLAUDE.md consistent | PASS | last modified 2026-12-30 |
| 5d | README.md current | PASS | all 5 solution projects listed |
| 5e | TOPOLOGY.md updated | PASS | last modified 2026-12-30 |
| 5e-bis | ADR freshness | WARN | only `docs/TOPOLOGY.md` changed since the last ADR entry (2026-09-24) |
| 5f | Benchmark report present | PASS | `docs/reports/2026-12-26-s27-linux-cloud-bench.md` |
| 5g | README API references valid | PASS | one hit, `UnixSocketSinkBenchmarks`, is a real type in `benchmarks/`, not in `src/` |
| 5h | Hot-path reports fresh | NEEDS ACTION → accepted | reports of 2026-07-02 are older than the `src/` changes; the owner accepted it: `Enqueue`, `Accept` and the ring buffers are unchanged since 1.2.0 |
| 5i | Bench history fresh | N/A | no `docs/perf/bench-history.csv` |
| 5j | README baseline drift | N/A | no CSV |
| 5k | Bench refs inventory | N/A | no CSV |
| 5l | README auto-update | N/A | 5j did not trigger |
| 5m | Declared docs freshness | WARN | no declared doc was stale at `3abba91`; `doc-scopes:` has no `docs/TOPOLOGY.md:` row |
| 5n | README quality audit | PASS | critical sections, diagrams and Performance section present |
| 5o | Doc-taxonomy completeness | PASS | all required files present; `CLAUDE.md` and `docs/TOPOLOGY.md` are over their size caps |
| 5p | Doc-index freshness | PASS | |
| 5q | External lib DLL freshness | N/A | no `libs-manifest.json` |
| 5r | Flow-graph sync check | N/A | no `flow-graph:` |
| 6 | Version tags set | PASS | `Directory.Build.props`: 1.2.1 in all three tags |
| 7 | No sensitive files | PASS | |

Extra check: NuGet package validation of `Relay` against 1.2.0 found no breaking change. `Relay.Sinks.Http` and `Relay.Sinks.Observability` were not checked against 1.2.0: no baseline package was available locally.

## Commits in this Release

- 3abba91 Merge branch 'fix/261230-s30-queue-sink-shutdown' into develop
- c458491 docs(S30): regenerate the implementation report from the current base
- 3c56a7a docs(S30): declare the doc budget growth
- d844a29 chore: regenerate docs index and roadmap data
- cc7883d docs(S30): close leaf S30
- c684156 fix(S30): keep the drain out of an HTTP sink whose endpoint still fails
- 8ec58d1 fix(S30): keep the backlog when the predecessor would drop it, and correct the drain docs
- 0568044 docs(S30): describe the shutdown-only drain and start every queue sink
- 46e6afd fix(S30): end the queue sink shutdown drain and keep the ring of a live consumer
- 02fc49d docs(S30): reserve the roadmap leaf for the queue sink shutdown fix
- 7348de0 Merge branch 'docs/261228-s28-relay-pipes-design' into develop
- c2a8316 docs(S28): apply the whole-branch review findings to the plan
- ca780f1 chore: regenerate docs index and roadmap data
- 1514fff docs: changelog fragment for docs-261228-s28-relay-pipes-design
- 6566cc5 docs(S28): mark the plan approved
- 3b16fc4 docs(S28): apply the third plan review round
- 0e20798 docs(S28): apply the second plan review round
- acef013 docs(S28): rework the plan after the adversarial review
- 39bd768 docs(S28): draft the Relay.Pipes implementation plan
- de0bbf6 docs(S28): apply the second review round
- e7473f4 docs(S28): rework the design against post-S5.1 Relay and the review findings
- 437ac79 docs(S28): draft the Relay.Pipes design
- 06fd430 docs(S28): reserve the Relay.Pipes leaf
- 526450e Merge branch 'docs/261226-linux-bench-doc-metadata' into develop
- fd9725a docs(S27): apply the review findings
- 428fbcf docs(S27): fix the HTML report links and the document metadata read by Atlas
- 13680cc chore: regenerate docs index and roadmap data
- 7fb2975 docs(S27): fix links, frontmatter and status of the linux-cloud documents
- a82ea67 Merge branch 'chore/261225-s27-linux-cloud-bench' into develop
- cbeb0b8 chore: regenerate docs index and roadmap data
- aa010be docs(S27): close leaf S27
- 3858fd3 docs(S27): record the owner's design spec waiver (S27 Task 2)
- d69cb61 chore: regenerate docs index and roadmap data
- d6c00fe docs(S27): align the plan and roadmap row with the sibling repositories (S27 Task 2)
- 2d88c46 chore: regenerate docs index and roadmap data
- 67aead7 docs(S27): apply the review findings (S27 Task 2)
- 8355201 chore: regenerate docs index and roadmap data
- de7fcfc docs(S27): commit the plan and request, align the fragment (S27 Task 2)
- e1a2662 docs(bench): record the process check between the A1 parts (S27)
- bd5dde7 docs(bench): state what the allocation data proves and give S27 its own phase
- 2a06552 docs(bench): correct the S27 report and the linux-cloud archive rule
- 1535bc2 chore: regenerate docs index and roadmap data
- ab7c13a docs(bench): report the linux-cloud reference (S27 Task 1)
- 8d2d0e4 test(bench): archive linux-cloud round A2
- ba67d20 test(bench): archive linux-cloud round A1
- 13a940c docs(bench): pin the linux-cloud knobs and host description
- 8ae4c57 docs(bench): add non-gated linux-cloud reference to the methodology
- 0c9c631 docs(roadmap): register S27 linux cloud benchmark leaf
- 5a28711 Merge pull request #28 from brunomaida/refactor/261218-path-tiers
- a376d9c chore: regenerate docs index and roadmap data
- 7b8c0ff docs: align the branch name with the repo naming rule
- 09f46ba chore: regenerate docs index and roadmap data
- 4575e43 docs(S26): close leaf S26
- 44b69eb chore: regenerate docs index and roadmap data
- a2e9c40 docs(S26): declare doc budget growth and narrow the cold-path rule
- 9e4bf8e chore(S26): declare path tiers for the banned-api hooks
- 922fc87 docs(S26): register the path tiers declaration leaf
- 0b2f44f Merge pull request #27 from brunomaida/feature/261125-swan-hot-route-proofs
- 65284f9 test(S24): link the SWAN hot routes to their flow tests (S5.5d Task 9)
- fc9a743 docs(S24): changelog and close the SWAN hot-route proofs leaf (S5.5d Task 8)
- 2e29010 test(S24): widen the drain-to-prev window to 100 000 frames for Linux CI (S5.5d Task 12)
- a12cf28 test(S24): state what the post-Stop drain waits prove (S5.5d Task 7)
- cab75e5 test(S24): drain flow tests (S5.5d Task 7)
- c9a2581 test(S24): TCP receiver flow test (S5.5d Task 6)
- f5004d6 test(S24): correct the drain-to-prev docs (S5.5d Task 5)
- 6f38a47 test(S24): PacketSink.TryEnqueue flow tests (S5.5d Task 5)
- 66cea8b test(S24): bounded waits after Stop in file and HTTP route tests (S5.5d Task 4)
- 5648df0 test(S24): PacketSink.Enqueue flow tests and the UDP receiver route (S5.5d Task 4)
- 1ec3f72 test(S24): widen the drain-to-prev window and read whole Unix socket frames (S5.5d Task 3)
- 588842b test(S24): pilot flow tests for SWAN route shapes (S5.5d Task 3)
- 43112a8 feat(S24): add the SWAN .swan/ v2 slice of Relay
- c8e5947 docs(S24): reserve the SWAN hot-route proofs leaf
- 86aea99 Merge pull request #25 from brunomaida/refactor/260924-24-roadmap-id-standard
- a6ba598 docs: regenerate _index hub
- c37d830 docs(roadmap): rebuild tracker
- c04468c fix(docs): remove bare roadmap-id tokens, revert derived bench history
- fb3c16f docs(roadmap): rebuild tracker
- 0b0da26 refactor(docs): standardize roadmap ids to S grammar (#24)
- c5f70c0 Merge pull request #23 from brunomaida/docs/260921-5-doc-sync
- 5dd6c26 chore(roadmap): rebuild tracker outputs
- 947b105 docs: address review findings
- 8777dbe chore(roadmap): rebuild tracker outputs
- 33338fa Merge remote-tracking branch 'origin/develop' into docs/260921-5-doc-sync
- 96aa3d6 Merge pull request #22 from brunomaida/chore/260924-roadmap-project-mode
- ff65d05 chore(roadmap): rebuild tracker outputs
- 700670b docs(changelog): declare no ADR for the tracker migration
- 3653130 chore(docs): regenerate docs index and add changelog fragment
- 08210d9 chore(roadmap): commit project-mode tracker outputs
- 1be4429 chore(roadmap): move tracker config into the repo (project mode)
- f18ee63 docs: fix unverified archive claim and CRLF regression in ADR log
- b57eaf7 docs(changelog): add retroactive ADR-migration fragment and doc-sync fragment
- 093e958 docs(roadmap): fix references to files that no longer exist or never existed
- b456ec4 docs(adr): add ADR-9 SHM wire protocol and ADR-10 Http/Observability assembly split (retroactive)
- 93a16bb docs(readme): document NativeBuffer, UnixSocketSink and SharedMemorySpscSink
- f61677e docs(topology): add UnixSocketSink and SharedMemorySpscSink to hierarchy and backend detail
- f5f26b5 docs(readme): drop AI-attribution commit suffix instruction
- 9f5823b Merge pull request #21 from brunomaida/docs/260917-0-adr-convention-migration
- 2aaf04d docs: rewrite architecture-decisions.md to new ADR convention
- f6710d3 docs: update release-notes.md for v1.2.0
- eb029de chore: back-merge v1.2.0 release

## Next Step

Every gate is PASS or N/A except: 5e-bis WARN (accepted, advisory), 5m WARN (accepted, advisory) and 5h NEEDS ACTION (blocking per the index; accepted by the owner on 2026-12-30).

1. Push the preparation commit to `develop` and wait for a green CI run.
2. Run `/release-2-merge-master`.
3. Run `/release-3-execute`.

## Post-release

- [ ] Verify the `Release` workflow and the published packages
- [ ] Bump the exact pins `[1.2.0]` in Reddy and Log2
