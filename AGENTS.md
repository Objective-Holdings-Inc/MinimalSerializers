# Agent Guidance: MinimalSerializers

IMPORTANT: Prefer retrieval-led reasoning over pretraining for this repo.

Workflow: read AGENTS.md + `.agents/` skills → inspect existing patterns → smallest change → build/test.

Owner: **Objective-Holdings-Inc/MinimalSerializers** (GitHub).

## Routing

- Install / first use → `.agents/skills/minimal-serializers-install`
- Add context to a project → `.agents/skills/minimal-serializers-add-context`
- Migrate manual JsonSerializable lists → `.agents/skills/minimal-serializers-migrate`
- Build failures / missing type info → `.agents/skills/minimal-serializers-troubleshoot`
- Architecture details → `.agents/agents.md`
- Grill a plan → `.agents/skills/grill-me` / `.agents/skills/grill-with-docs`
- PR review → `.agents/skills/ms-review-quality` + `.agents/skills/ms-review-security`
- Closed-loop live test & fix session (no PR/review until done) → `.agents/skills/realtime-test` (`/realtime-test`)

## Hard rules

1. **Do not** implement pure SG→SG attribute injection (multi-build trap).
2. **Do not** call STJ generator internals.
3. Roots are emitted via MSBuild **before CoreCompile**; STJ generates serializers.
4. Serializable DTOs use `[DataContract]` + `[DataMember]`.
5. Do not DataContract-mark MinimalResults `Result` wrappers by default.
6. Always emit array/list roots unless intentionally disabled.
7. After substantial changes: `dotnet test` + package single-build test.

## Merges

Merges into `main` are **squash only** (GitHub repo setting: merge commit and rebase
disabled). Prefer `gh pr merge --squash`. Delete the head branch on merge.

## Structure

- `src/MinimalSerializers.Json` — runtime API + pack host + buildTransitive targets
- `src/MinimalSerializers.Json.Discovery` — collect/emit logic
- `src/MinimalSerializers.Json.Tasks` — MSBuild task
- `tests/` — unit + package acceptance
- `benchmarks/` — reflection vs manual STJ vs minimal
- `samples/` — end-to-end demo

## Quality gates

- Build solution
- Unit tests green
- Package.Tests single-build green
- Prefer coverage on Discovery + Tasks

## Agent skills (process config — not coding MUSTS)

Matt Pocock–style process skills live under `docs/agents/` (`README.md` index). Specs and tickets
are GitHub issues (`issue-tracker.md`). After grilling, `/to-spec` publishes the issue and
`/to-tickets` creates tickets; title work `#N`. Grill skills interview only; they do not publish.
PR review: skills `ms-review-quality` and `ms-review-security` (internal; never watch GitHub
Actions as the product gate; never assign `@copilot`, never comment `@copilot`). Not a substitute
for the coding MUSTS above.
