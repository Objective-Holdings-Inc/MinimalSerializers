#!/usr/bin/env bash
# Copyright (c) 2026 Objective Holdings Inc.
# SPDX-License-Identifier: LicenseRef-Objective-Holdings-SAL-1.0
# Source-available, not open source. Use is subject to LICENSE.md in the repository root.
# Fails (exit 1) when LICENSE.md, CLA.md, CONTRIBUTING.md, README.md, RELEASE_NOTES.md, THIRD-PARTY-NOTICES.md or the
# package metadata (Directory.Build.props) still contains a placeholder marker ("PLACEHOLDER") or the draft marker ("DRAFT, not yet in force"), or is missing.
# Called by release.yml and by scripts/publish-nuget.sh before anything is tagged or published; it reads
# files only and changes nothing.
#   usage: check-license-ready.sh [ROOT]   (ROOT defaults to the repository root)
set -euo pipefail

root="${1:-$(cd "$(dirname "${BASH_SOURCE[0]}")/.." && pwd)}"
pattern='PLACEHOLDER|DRAFT, not yet in force'

files=(LICENSE.md CLA.md CONTRIBUTING.md README.md RELEASE_NOTES.md THIRD-PARTY-NOTICES.md Directory.Build.props)

failed=0
for file in "${files[@]}"; do
  if [[ ! -f "$root/$file" ]]; then
    echo "::error file=$file::$file is missing"
    failed=1
    continue
  fi
  status=0
  hits="$(grep -nE "$pattern" "$root/$file")" || status=$?
  case "$status" in
    0)
      while IFS= read -r line; do
        echo "::error file=$file,line=${line%%:*}::placeholder or draft marker: ${line#*:}"
      done <<< "$hits"
      failed=1
      ;;
    1) ;; # no marker in this file
    *)
      echo "::error file=$file::cannot read $file (grep exit $status)"
      failed=1
      ;;
  esac
done

if (( failed )); then
  echo "The license is not ready to ship: fill in every placeholder and remove the draft marker first." >&2
  exit 1
fi
echo "license files carry no placeholder and no draft marker (${#files[@]} files checked)"
