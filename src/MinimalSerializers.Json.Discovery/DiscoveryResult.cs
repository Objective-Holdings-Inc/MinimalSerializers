// Copyright (c) 2026 Objective Holdings Inc.
// SPDX-License-Identifier: LicenseRef-Objective-Holdings-SAL-1.0
// Source-available, not open source. Use is subject to LICENSE.md in the repository root.
using System.Collections.Immutable;

namespace MinimalSerializers.Json.Discovery;

public sealed class DiscoveryResult
{
    public DiscoveryResult(
        ImmutableArray<DiscoveredContext> contexts,
        ImmutableArray<DiscoveryDiagnostic> diagnostics
    )
    {
        Contexts = contexts;
        Diagnostics = diagnostics;
    }

    public ImmutableArray<DiscoveredContext> Contexts { get; }
    public ImmutableArray<DiscoveryDiagnostic> Diagnostics { get; }
}
