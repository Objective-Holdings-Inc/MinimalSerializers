---
name: ms-review-security
description: Security review for MinimalSerializers — supply chain, pack layout, task assembly loading, and secrets. Runs on a different model from the quality review.
---

# Security review

Run on the strongest available model, and always for changes to: MSBuild task loading paths,
packaged `tasks/` layout, NuGet publish / Trusted Publishing, any network or credential handling,
and generated source that could embed secrets.

Check: task assemblies load only from the package or documented repo paths; no path traversal via
project inputs; no secrets in generated `*.MinimalJson.g.cs`, stamps, logs, or test fixtures;
publish workflows never print API keys; package contents match the documented pack layout; a
malicious or unexpected reference assembly cannot escalate into arbitrary code execution beyond
normal MSBuild task trust. A finding names the input that triggers it. A vulnerability is fixed
in the same change, never deferred.
