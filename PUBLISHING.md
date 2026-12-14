# Publishing MinimalSerializers.Json

Package id: **`MinimalSerializers.Json`**  
Owner: **`Objective_Holdings`** (nuget.org organization; co-owned with the publishing profile used for Trusted Publishing)  
Primary path: **Trusted Publishing** via GitHub Actions OIDC (no long-lived NuGet API key in CI).  
Workflow file: **`.github/workflows/release.yml`**  
Workflow file name for nuget.org policy: **`release.yml`** (file name only).

Publish is **manual only** (`workflow_dispatch`). There is no tag/push auto-publish.

## Pre-flight (quality gates)

Before kicking the workflow, `main` should already be green locally / on CI:

```bash
dotnet test tests/MinimalSerializers.Json.Tests -c Release
dotnet test tests/MinimalSerializers.Json.Package.Tests -c Release
```

The release workflow re-runs the same gates and **refuses** if they fail. It also refuses if `v{version}` already exists on `origin`.

It also refuses (before it tags anything) while `LICENSE.md`, `CLA.md`, `CONTRIBUTING.md`, `README.md`, `RELEASE_NOTES.md`,
`THIRD-PARTY-NOTICES.md` or `Directory.Build.props` still contains a placeholder marker or "DRAFT, not yet in force": `scripts/check-license-ready.sh` does that check, `scripts/publish-nuget.sh`
calls it too, and `scripts/check-license-ready-selftest.sh` tests it.

## Recommended: Trusted Publishing (manual release workflow)

### 1) Configure nuget.org trusted policy

1. Sign in at [nuget.org](https://www.nuget.org/) as a member of the Objective Holdings nuget.org organization.
2. Username menu → **Trusted Publishing**  
   (direct: <https://www.nuget.org/account/trusted-publishing>).
3. **Add or update** a trusted publishing policy:

| Field | Value |
| --- | --- |
| **Package owner** | `Objective_Holdings` |
| **Repository Owner** | `Objective-Holdings-Inc` |
| **Repository** | `MinimalSerializers` |
| **Workflow File** | `release.yml` |
| **Environment** | *(leave empty — this workflow does not use a GitHub Environment)* |

> Enter **`release.yml` only** — do **not** include `.github/workflows/`.

If an old policy still points at the previous personal repository owner, delete or update it so OIDC matches the current GitHub owner.

### 2) Package ownership on nuget.org

`MinimalSerializers.Json` must list **`Objective_Holdings`** as an owner (manage owners on the package page). Keep a human publisher profile as co-owner for Trusted Publishing login (`NUGET_USER`) if the org cannot hold the OIDC policy alone.

### 3) Set nuget.org username on the GitHub repo

`NuGet/login` needs the **nuget.org profile username** that owns the Trusted Publishing policy (not email):

```bash
gh variable set NUGET_USER -R Objective-Holdings-Inc/MinimalSerializers --body "YOUR_NUGET_PROFILE_USERNAME"
```

Optional fallback (only while Trusted Publishing is being re-pointed after a GitHub org move):

```bash
gh secret set NUGET_API_KEY -R Objective-Holdings-Inc/MinimalSerializers
```

The workflow prefers OIDC; it uses `NUGET_API_KEY` only if OIDC login fails. Remove the secret once Trusted Publishing is green.

### 4) Kick a release

```bash
git checkout main && git pull

# example: ship 1.0.8
gh workflow run release.yml \
  -R Objective-Holdings-Inc/MinimalSerializers \
  -f version=1.0.8 \
  -f prerelease=false

gh run watch -R Objective-Holdings-Inc/MinimalSerializers
```

The `release` workflow will:

1. refuse while the license still has a placeholder or the draft marker (`scripts/check-license-ready.sh`), validate SemVer
   and refuse an existing `v*` tag
2. build + run unit and Package.Tests quality gates
3. pack `MinimalSerializers.Json`
4. create annotated tag `v{version}` and a **GitHub Release** (with nupkg/snupkg attached)
5. exchange a GitHub OIDC token for a **temporary** nuget.org API key (`NuGet/login@v1`)
6. `dotnet nuget push` (after the Release exists)

## Optional: local publish with API key (`.env`)

For emergency/local pushes only:

1. Create a classic API key at <https://www.nuget.org/account/apikeys>
2. `cp .env.example .env` and set `NUGET_API_KEY=...`
3. `./scripts/publish-nuget.sh`

## Verify publish

```bash
open "https://www.nuget.org/packages/MinimalSerializers.Json/"
curl -s https://api.nuget.org/v3-flatcontainer/minimalserializers.json/index.json
```

## Notes

- Trusted Publishing temporary keys last about **1 hour**; login runs immediately before push.
- `--skip-duplicate` makes re-runs of the push step safe if that version already exists on nuget.org.
- A failed NuGet push after a successful GitHub Release leaves the Release + tag in place; fix Trusted Publishing / ownership and re-run push carefully (or bump version). Do not delete a published nuget.org version.
- Symbols ship as `.snupkg` next to the `.nupkg`.
