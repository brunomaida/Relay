---
title: "S27 Linux Cloud Benchmark Reference: Implementation Plan"
type: plan
solution: Relay
status: implemented
created: 2026-12-26
---

# S27 Linux Cloud Benchmark Reference: Implementation Plan

Measure the benchmarks and tests of this repository on a Linux cloud VM and archive the result beside the Windows runs, with a report.

## Context

This is the Relay part of the cross-repository plan the owner approved on 2026-12-25. It was written into the repository on 2026-12-26, after the measurement, because the canonical copy had been left out. Request: [text spec](../../text-specs/2026-12-25-s27-linux-cloud-bench.md). Result: [report](../../reports/2026-12-26-s27-linux-cloud-bench.md). No separate design spec: the owner waived it on 2026-12-26, so this plan is the only design record.

- The bench history held Windows runs only (i7-12700).
- The cloud VM has 4 vCPU without SMT. Two suites at the same time would share cores and caches, so everything on one VM runs in series.
- CPU, OS and measured commit differ from the Windows runs. Linux is a reference for allocation and trend, not for absolute time.

Reuses: `bench-history-cli.py`, the canonical commands in [the methodology](../../bench-methodology.md).
ADRs: none.
Out of scope: Windows-only tests, regressions already open in the history, source changes.

## Design: Architecture & Flows

One VM measures; only data and docs reach the branch.

```
throwaway clone at 5a28711 ─▶ build ─▶ tests ─▶ rounds in series
                                                      │
                                                      ▼
   push ◀── docs, roadmap ◀── report ◀── archive, tag linux-cloud
```

| Risk | Handling |
|---|---|
| The Linux result replaces the Windows headline | `--no-readme`; the Windows result files are not touched |
| Linux runs enter the gate | tag `linux-cloud` with `gated: false` |
| Different hosts share one `env_key` (the CPU name is masked) | the report records `lscpu` and the CPU steal |

## Critical Files

- `docs/bench-methodology.md`: section "Linux cloud reference" and the `linux-cloud` tag.
- `docs/reports/2026-12-26-s27-linux-cloud-bench.md`: the report.
- `docs/roadmap.md`, `docs/roadmap.config.json`: leaf S27.

### Task 1: Measure, archive and report

**Files:** the critical files above, plus the archived result files.

- 1.1 Measured commit: `5a28711` (`develop`). Suite: BenchmarkDotNet, two rounds of the same binary (A1, A2).
- 1.2 Tests: commit gate and `Category=Perf`. No Endurance, Stress or Chaos.
- 1.3 Contention suites are indicative only on 4 vCPU.
- 1.4 Excluded on Linux: `SharedMemorySpscReceiverBenchmark` and `SharedMemorySinkBenchmarks`: named memory maps are Windows-only.
- 1.5 Verify: existing Windows result files are byte-identical, and the gate gives the same result as before.

### Task 2: Directive audit and review

**Files:** every file the branch changes.

- 2.1 Compare names, frontmatter, links, changelog fragment and roadmap row with the global conventions, and correct them.
- 2.2 Review the whole branch and fix the findings.
- 2.3 Verify: `precheck.py` shows no blocking check.

## Model Routing

| Step | Role | Tier | Model | Rationale |
|---|---|---|---|---|
| 1 | gen | Standard | Workhorse | judgment on failures and exclusions |
| 2.1 | gen | Standard | Workhorse | convention check and docs |
| 2.2 Pre-merge review | review | Architectural | Architect | verifier ≥ generator |
| 2.2 Fixes | gen | Standard | Workhorse | text corrections from the findings |
| 2.3 | gen | Standard | Workhorse | one command, run inline |

Executor: none — the bench commands ran inline in the measuring session, on a VM that had to stay idle.

> [!DECISION] gh-issue-gate
> Issue-worthy: **No**: a measurement without a code change.

> [!DECISION] phase-intake
> Decided 2026-12-25: new leaf `S27`, not a fork of an existing row. Branch: `chore/261225-s27-linux-cloud-bench`.

> [!DECISION] execution
> Method: Native, in the measuring session; the pre-merge review runs as a subagent.
> Decided 2026-12-25: one cloud session per repository, push of this branch only. No PR and no merge without the owner's answer.
