using BenchmarkDotNet.Attributes;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Generation;

public class GeneratorBenchmarks
{
    private const string Order = """
        using System;
        using System.Collections.Generic;
        using DynamoDBGenerator.Attributes;

        [DynamoDBMarshaller]
        public partial record Order(string Id, DateTime Created, decimal Total, Address Address, List<Line> Lines, Dictionary<string, string> Tags);
        public record Address(string Street, string? City);
        """;

    private static readonly SyntaxTree OrderTree = Parse(Order);
    private static readonly SyntaxTree LineTree = Parse("public class Line { public int Quantity { get; set; } public int Double() => Quantity * 2; }");

    private static readonly CSharpCompilation Compilation = CSharpCompilation.Create(
        nameof(GeneratorBenchmarks),
        [OrderTree, LineTree],
        $"{AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")}".Split(Path.PathSeparator).Select(x => MetadataReference.CreateFromFile(x)),
        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable)
    );

    private static readonly SyntaxTree EditedMethod = Parse("public class Line { public int Quantity { get; set; } public int Double() => Quantity + Quantity; }");
    private static readonly SyntaxTree EditedProperty = Parse("public class Line { public long Quantity { get; set; } public int Double() => 2; }");

    private readonly GeneratorDriver _driver = CreateDriver().RunGenerators(Compilation);

    [Benchmark]
    public GeneratorDriver Generate_FirstRun() => CreateDriver().RunGenerators(Compilation.Clone());

    [Benchmark]
    public GeneratorDriver Generate_AfterPropertyEdit() => _driver.RunGenerators(Compilation.ReplaceSyntaxTree(LineTree, EditedProperty));

    [Benchmark]
    public GeneratorDriver Generate_AfterMethodEdit() => _driver.RunGenerators(Compilation.ReplaceSyntaxTree(LineTree, EditedMethod));

    private static CSharpGeneratorDriver CreateDriver() => CSharpGeneratorDriver.Create(new DynamoDBDMarshaller());

    private static SyntaxTree Parse(string source) => CSharpSyntaxTree.ParseText(source);
}
