# Agent process config

These files configure **how** skills such as `to-spec`, `to-tickets`, `triage`, `wayfinder`,
`domain-modeling`, and `grill-with-docs` publish and read work in this repository.

The short pointer block skills expect is in `AGENTS.md` under **## Agent skills**.

## Files

| File | Purpose |
| --- | --- |
| `issue-tracker.md` | Specs and tickets live as GitHub issues |
| `domain.md` | Glossary / ADR layout for `/grill-with-docs` |
| `triage-labels.md` | Canonical triage label vocabulary |

## Conventions

- `/grill-me` and `/grill-with-docs` only interview. They do not publish.
- After grilling, `/to-spec` publishes the GitHub issue; `/to-tickets` creates tickets.
- PR review: `ms-review-quality` and `ms-review-security` (internal; never assign `@copilot`).
- Merges to `main` are **squash only** (repo setting). Prefer `gh pr merge --squash`.
