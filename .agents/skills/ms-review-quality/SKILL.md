---
name: ms-review-quality
description: Quality review of a MinimalSerializers change: correctness, discovery/emission tests, anti-slop, single-build invariants. Use for every PR before merge.
---

# Quality review

Review the diff against `AGENTS.md` and `.agents/agents.md`. Report findings with file:line, a
concrete failure scenario and the fix. Check, in order:

1. The change does what its description says and nothing more (no scope growth).
2. New behaviour has a test that fails without the change (Discovery unit and/or Package.Tests).
3. No hack: no swallowed exception, no weakened assertion, no disabled analyzer or test, no sleep
   or retry that hides a race, no calling STJ generator internals, no pure SG→SG attribute injection.
4. Anti-slop: no wrapper whose only job is to forward a call with the same signature; no
   speculative abstraction; the smallest change that matches the existing pattern.
5. Roots still emit before CoreCompile; package single-build stays green.
6. Serializable DTOs stay `[DataContract]` + `[DataMember]`; do not DataContract-mark MinimalResults
   `Result` wrappers by default.
7. Array/list roots remain on unless intentionally disabled and documented.
8. Public docs (`README.md` Limitations / MSBuild properties) match the behaviour.

Output: a ledger posted as one COMMENT review (never a GitHub review bot, never Copilot):
APPROVE, or the numbered findings. Round 1 is full; round 2 re-checks the fixes only; after
that only blockers hold the merge and the rest is filed as issues.
