// Copyright (c) 2026 Objective Holdings Inc.
// SPDX-License-Identifier: LicenseRef-Objective-Holdings-SAL-1.0
// Source-available, not open source. Use is subject to LICENSE.md in the repository root.
using System.Collections.Immutable;
using System.Reflection;
using System.Runtime.Serialization;
using System.Text.Json.Serialization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using MinimalSerializers.Json;

namespace MinimalSerializers.Json.Tests.Infrastructure;

internal static class CompilationHelper
{
    public static CSharpCompilation Create(params string[] sources) =>
        Create("Tests", Array.Empty<MetadataReference>(), sources);

    public static CSharpCompilation Create(
        string assemblyName,
        IEnumerable<MetadataReference> additionalReferences,
        params string[] sources
    )
    {
        var parseOptions = CSharpParseOptions.Default.WithLanguageVersion(LanguageVersion.Preview);
        var trees = sources
            .Select((s, i) => CSharpSyntaxTree.ParseText(s, parseOptions, path: $"Source{i}.cs"))
            .ToList();

        var refs = new List<MetadataReference>
        {
            MetadataReference.CreateFromFile(typeof(object).Assembly.Location),
            MetadataReference.CreateFromFile(typeof(Enumerable).Assembly.Location),
            MetadataReference.CreateFromFile(typeof(DataContractAttribute).Assembly.Location),
            MetadataReference.CreateFromFile(typeof(JsonSerializerContext).Assembly.Location),
            MetadataReference.CreateFromFile(
                typeof(MinimalJsonSerializerContextAttribute).Assembly.Location
            ),
            MetadataReference.CreateFromFile(typeof(Attribute).Assembly.Location),
        };

        refs.AddRange(additionalReferences);

        // netcore shared framework refs
        var tpa = (string?)AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES");
        if (!string.IsNullOrEmpty(tpa))
        {
            foreach (var path in tpa.Split(Path.PathSeparator))
            {
                var name = Path.GetFileName(path);
                if (
                    name is "System.Runtime.dll"
                        or "netstandard.dll"
                        or "System.Collections.dll"
                        or "System.Private.CoreLib.dll"
                        or "System.Memory.dll"
                )
                {
                    refs.Add(MetadataReference.CreateFromFile(path));
                }
            }
        }

        return CSharpCompilation.Create(
            assemblyName,
            trees,
            refs.DistinctBy(r => r.Display).ToArray(),
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
        );
    }

    public static MetadataReference EmitToMetadataReference(CSharpCompilation compilation)
    {
        using var peStream = new MemoryStream();
        var emit = compilation.Emit(peStream);
        if (!emit.Success)
        {
            var errors = string.Join(
                Environment.NewLine,
                emit.Diagnostics.Where(d => d.Severity == DiagnosticSeverity.Error)
            );
            throw new InvalidOperationException(
                $"Failed to emit '{compilation.AssemblyName}':{Environment.NewLine}{errors}"
            );
        }

        peStream.Position = 0;
        return MetadataReference.CreateFromStream(peStream, filePath: $"{compilation.AssemblyName}.dll");
    }
}
