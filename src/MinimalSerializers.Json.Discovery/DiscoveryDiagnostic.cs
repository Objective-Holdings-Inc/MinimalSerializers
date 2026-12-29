// Copyright (c) 2026 Objective Holdings Inc.
// SPDX-License-Identifier: LicenseRef-Objective-Holdings-SAL-1.0
// Source-available, not open source. Use is subject to LICENSE.md in the repository root.
namespace MinimalSerializers.Json.Discovery;

public enum DiscoveryDiagnosticSeverity
{
    Info,
    Warning,
    Error,
}

public sealed class DiscoveryDiagnostic
{
    public DiscoveryDiagnostic(
        string id,
        DiscoveryDiagnosticSeverity severity,
        string message,
        string? path = null,
        int? line = null
    )
    {
        Id = id;
        Severity = severity;
        Message = message;
        Path = path;
        Line = line;
    }

    public string Id { get; }
    public DiscoveryDiagnosticSeverity Severity { get; }
    public string Message { get; }
    public string? Path { get; }
    public int? Line { get; }

    public override string ToString() => $"{Id}: {Message}";
}
