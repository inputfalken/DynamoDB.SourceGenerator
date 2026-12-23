using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace DynamoDBGenerator.SourceGenerator.Tests;

public class WarningTests
{
    private static readonly PortableExecutableReference[] References = $"{AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")}"
        .Split(Path.PathSeparator)
        .Select(x => MetadataReference.CreateFromFile(x))
        .ToArray();

    [Theory]
    [InlineData("public string Name { get; set; }")]
    [InlineData("[Obsolete] public string Name { get; set; }")]
    [InlineData("[Obsolete(\"Use another\")] public string Name { get; set; }")]
    [InlineData("[Obsolete(\"Use another\", DiagnosticId = \"OLD1\")] public string Name { get; set; }")]
    [InlineData("public string Name { get; [Obsolete(\"Use another\", DiagnosticId = \"OLD1\")] set; }")]
    [InlineData("public List<Old.Nested> Values { get; set; } } [Obsolete(\"Use another\", DiagnosticId = \"OLD1\")] public class Old { public class Nested { public int Count { get; set; } }")]
    [InlineData("public Dictionary<string, int> Values { get; set; }")]
    [InlineData("public Dictionary<string, Dictionary<string, string>> Values { get; set; }")]
    [InlineData("public IDictionary<string, int> Values { get; set; }")]
    [InlineData("public IReadOnlyDictionary<string, int> Values { get; set; }")]
    [InlineData("public System.Linq.ILookup<string, int> Values { get; set; }")]
    [InlineData("public KeyValuePair<string, string> Value { get; set; }")]
    [InlineData("\n#nullable enable\npublic Dictionary<string, int> Values { get; set; } = [];\n#nullable disable\n")]
    public void RunGenerators_GeneratedCode_HasNoWarnings(string member)
    {
        var options = new CSharpParseOptions(documentationMode: DocumentationMode.Diagnose);
        var compilation = CSharpCompilation.Create(
            nameof(WarningTests),
            [
                CSharpSyntaxTree.ParseText(
                    $$"""
                      using System;
                      using System.Collections.Generic;
                      using Amazon.DynamoDBv2.DataModel;
                      using DynamoDBGenerator.Attributes;
                      #pragma warning disable CS1591, OLD1
                      [DynamoDBMarshaller] public partial class Host { [DynamoDBHashKey] public string Id { get; set; } {{member}} }
                      """,
                    options,
                    cancellationToken: TestContext.Current.CancellationToken
                )
            ],
            References,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
        );

        CSharpGeneratorDriver.Create(new DynamoDBDMarshaller())
            .WithUpdatedParseOptions(options)
            .RunGeneratorsAndUpdateCompilation(compilation, out var output, out _, TestContext.Current.CancellationToken);

        output.SyntaxTrees.Should().HaveCount(2);
        output.GetDiagnostics(TestContext.Current.CancellationToken).Where(x => x.Severity > DiagnosticSeverity.Hidden).Should().BeEmpty();
    }
}
