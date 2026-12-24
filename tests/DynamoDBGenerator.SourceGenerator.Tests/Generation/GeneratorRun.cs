using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace DynamoDBGenerator.SourceGenerator.Tests.Generation;

internal static class GeneratorRun
{
    private static readonly CSharpParseOptions ParseOptions = new(documentationMode: DocumentationMode.Diagnose);

    private static readonly ImmutableArray<MetadataReference> References =
    [
        .. $"{AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")}"
            .Split(Path.PathSeparator)
            .Select(x => MetadataReference.CreateFromFile(x))
    ];

    public static SyntaxTree Parse(string source) => CSharpSyntaxTree.ParseText(
        $"""
         #pragma warning disable CS1591
         using System;
         using System.Collections.Generic;
         using Amazon.DynamoDBv2.DataModel;
         using DynamoDBGenerator.Attributes;
         using DynamoDBGenerator.Converters;
         using DynamoDBGenerator.Options;
         {source}
         """,
        ParseOptions,
        cancellationToken: TestContext.Current.CancellationToken
    );

    public static CSharpCompilation Compile(params SyntaxTree[] trees) =>
        CSharpCompilation.Create("App", trees, References, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

    public static GeneratorDriver Create() => CSharpGeneratorDriver.Create(
        [new DynamoDBDMarshaller().AsSourceGenerator()],
        parseOptions: ParseOptions,
        driverOptions: new GeneratorDriverOptions(IncrementalGeneratorOutputKind.None, trackIncrementalGeneratorSteps: true)
    );

    public static GeneratorDriver Run(this GeneratorDriver driver, Compilation compilation) =>
        driver.RunGenerators(compilation, TestContext.Current.CancellationToken);

    public static GeneratorDriverRunResult Run(string source) => Create().Run(Compile(Parse(source))).GetRunResult();

    public static IEnumerable<string> Diagnose(string source) => Emit(Compile(Parse(source))).Diagnostics;

    public static (ImmutableArray<string> Diagnostics, byte[] Assembly) Emit(Compilation compilation)
    {
        Create().RunGeneratorsAndUpdateCompilation(compilation, out var output, out var diagnostics, TestContext.Current.CancellationToken);
        using var stream = new MemoryStream();
        var result = output.Emit(stream, cancellationToken: TestContext.Current.CancellationToken);

        return (
            [.. diagnostics.Concat(result.Diagnostics).Where(x => x.Severity > DiagnosticSeverity.Hidden).Select(x => x.ToString())],
            stream.ToArray()
        );
    }
}
