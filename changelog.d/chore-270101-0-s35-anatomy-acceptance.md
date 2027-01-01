---
adr: none
---

### chore/270101-0-s35-anatomy-acceptance — 2027-01-01

#### Added
- Leaf S35: `.claude/config/anatomy-validation.json` records the GA acceptance of the `.swan/` scan of S34. From the merge on, the validation gate of claude-config S5.16 judges each macro close, release and own library update of this repo against this record.
- The record holds the two routes that the owner approved as `ambiguous` on 2026-12-31 (`8006079c`, `cc2fb93e`). The linked test of `8006079c` is Windows only, so the first judged event on Linux asks for one `test` line; a Windows run also counts only with isolated coverage, merged with the Linux results and stamped at the scanned commit, and a route that its coverage does not show still needs an owner line.

#### Perf
Perf: none — validation record and docs only, no source file changed.
