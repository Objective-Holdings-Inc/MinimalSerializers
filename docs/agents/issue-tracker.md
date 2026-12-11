# Issue tracker: GitHub

Issues and specs for this repo live as **GitHub issues** on
`Objective-Holdings-Inc/MinimalSerializers`. Use `gh` (and GitHub MCP when it
authenticates). Infer the repo from `git remote`; `gh` does this inside a clone.
Do not write specs, tickets, or work orders under `.scratch/`.

## Specs

The GitHub issue **is** the spec. A PR that implements work must name
that issue (`Closes #N` / `Spec: #N` in the body). Reviewers in `ms-review-quality` /
`ms-review-security` read `gh issue view <N>` and nothing from the implementation chat.

Existing work already on GitHub: use that issue. Do not duplicate it.

`/grill-me` and `/grill-with-docs` only interview. They do not publish.
After shared understanding: `/to-spec` publishes the spec as a GitHub
issue; `/to-tickets` creates child tickets. Title later work `#N`.

## Conventions

- **Create an issue:** `gh issue create --title "..." --body "..."`. Use
  a heredoc for multi-line bodies.
- **Read an issue:** `gh issue view <number> --comments`
- **List issues:** `gh issue list --state open`
- **Comment:** `gh issue comment <number> --body "..."`
- **Apply / remove labels:** `gh issue edit <number> --add-label "..."`
  / `--remove-label "..."`
- **Close:** `gh issue close <number> --comment "..."`

## Pull requests as a triage surface

**PRs as a request surface: no.**

GitHub shares one number space across issues and PRs. A bare `#42` may
be either: `gh pr view 42` then fall back to `gh issue view 42`.

## When a skill says "publish to the issue tracker"

Create a GitHub issue whose body is the spec (or ticket).

## When a skill says "fetch the relevant ticket"

`gh issue view <number> --comments`.

## Wayfinding operations

Used by `/wayfinder`. The **map** is a single issue with **child**
issues as tickets.

- **Labels (once):** `gh label create wayfinder:map --color 0E8A16` and
  `wayfinder:research`, `wayfinder:prototype`, `wayfinder:grilling`,
  `wayfinder:task` (any unused color). Create missing labels before the
  first `/wayfinder` run.
- **Map:** one issue labelled `wayfinder:map`. `gh issue create --label wayfinder:map`.
- **Child ticket:** GitHub sub-issue (`gh api` on the sub-issues
  endpoint). Where sub-issues aren't enabled, a task-list line in the
  map plus `Part of #<map>` at the top of the child. Labels
  `wayfinder:<type>` (`research` / `prototype` / `grilling` / `task`).
- **Blocking:** native issue dependencies when available; otherwise
  `Blocked by: #<n>` in the child body.
- **Frontier:** open children of the map with no open blocker and no
  assignee; map order wins.
- **Claim:** `gh issue edit <n> --add-assignee @me`.
- **Resolve:** comment the answer, close the child, append a pointer to
  the map's Decisions-so-far.
