using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace DynamoDBGenerator.SourceGenerator.Tests;

public class ReferencedRecordTests
{
    private static readonly PortableExecutableReference[] References = $"{AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")}"
        .Split(Path.PathSeparator)
        .Select(x => MetadataReference.CreateFromFile(x))
        .ToArray();

    [Theory]
    [InlineData("public record Contract(string Id, int @class);")]
    [InlineData("public record Contract(string Id, int Total) { public Contract(string id) : this(id, 0) { } }")]
    [InlineData("public record Base(string Id); public record Contract(string Id, int Total) : Base(Id);")]
    [InlineData("public record Contract { public required string Id { get; init; } public Contract() { } public Contract(string Id) { this.Id = Id; } }")]
    [InlineData("public record Contract { public required string Id { get; init; } public int Total { get; } public Contract() { } public Contract(string Id, int Total) { this.Id = Id; this.Total = Total; } }")]
    [InlineData("public class Contract { public string Url { get; set; } = null!; public Contract() { } public Contract(int Url) { } }")]
    public void RunGenerators_TypeFromOtherAssembly_Compiles(string contract)
    {
        using var stream = new MemoryStream();
        Compile("Contracts", contract, References).Emit(stream, cancellationToken: TestContext.Current.CancellationToken).Success.Should().BeTrue();
        var compilation = Compile(
            "App",
            "[DynamoDBGenerator.Attributes.DynamoDBMarshaller(EntityType = typeof(Contract))] public partial class Host;",
            [.. References, MetadataReference.CreateFromImage(stream.ToArray())]
        );

        CSharpGeneratorDriver.Create(new DynamoDBDMarshaller())
            .RunGeneratorsAndUpdateCompilation(compilation, out var output, out var diagnostics, TestContext.Current.CancellationToken);

        diagnostics.Should().BeEmpty();
        output.GetDiagnostics(TestContext.Current.CancellationToken).Should().BeEmpty();
    }

    [Theory]
    [InlineData("public record Contract { public string? Url { get; set; } public Contract() { } public Contract(string? Url) { this.Url = Url ?? \"none\"; } }")]
    [InlineData("public record Contract { public string? Url { get; set; } public bool HasUrl => Url is not null; public Contract() { } public Contract(string? Url) { this.Url = Url ?? \"none\"; } }")]
    [InlineData("public record Contract { public string? Url { get; set; } public Contract(string? Url = null) { this.Url = Url ?? \"none\"; } }")]
    public void RunGenerators_RecordFromOtherAssemblyWithSettableMembers_DoesNotUseConstructorWithParameters(string contract)
    {
        using var stream = new MemoryStream();
        Compile("Contracts", contract, References)
            .Emit(stream, cancellationToken: TestContext.Current.CancellationToken).Success.Should().BeTrue();
        var compilation = Compile(
            "App",
            "[DynamoDBGenerator.Attributes.DynamoDBMarshaller(EntityType = typeof(Contract))] public partial class Host;",
            [.. References, MetadataReference.CreateFromImage(stream.ToArray())]
        );

        var code = CSharpGeneratorDriver.Create(new DynamoDBDMarshaller())
            .RunGenerators(compilation, TestContext.Current.CancellationToken)
            .GetRunResult().GeneratedTrees.Should().ContainSingle().Subject.ToString();

        code.Should().Contain("Url = _").And.NotContain("Url : _");
    }

    [Theory]
    [InlineData("public record Contract(string Id) { public int Total { get; init; } public Contract(string Id, int Total) : this(Id) { } }", "Total = _")]
    [InlineData("public record Contract { public string Id { get; init; } public int Total { get; init; } public Contract(string Id) { this.Id = Id; } public Contract(string Id, int Total) : this(Id) { } }", "Total = _")]
    [InlineData("public record Contract(string Id, int Total) { public Contract(string Id) : this(Id.Trim(), 0) { } }", "Total : _")]
    [InlineData("public record Contract(string Id) { public int Total { get; } public Contract(string Id, int Total) : this(Id) { this.Total = Total; } }", "Total : _")]
    public void RunGenerators_RecordFromOtherAssemblyWithSeveralConstructors_UsesPrimaryUnlessReadOnlyMemberNeedsAnother(string contract, string expected)
    {
        using var stream = new MemoryStream();
        Compile("Contracts", contract, References).Emit(stream, cancellationToken: TestContext.Current.CancellationToken).Success.Should().BeTrue();
        var compilation = Compile(
            "App",
            "[DynamoDBGenerator.Attributes.DynamoDBMarshaller(EntityType = typeof(Contract))] public partial class Host;",
            [.. References, MetadataReference.CreateFromImage(stream.ToArray())]
        );

        var code = CSharpGeneratorDriver.Create(new DynamoDBDMarshaller())
            .RunGeneratorsAndUpdateCompilation(compilation, out var output, out _, TestContext.Current.CancellationToken)
            .GetRunResult().GeneratedTrees.Should().ContainSingle().Subject.ToString();

        output.GetDiagnostics(TestContext.Current.CancellationToken).Should().BeEmpty();
        code.Should().Contain(expected).And.NotContain(expected is "Total = _" ? "Total : _" : "Total = _");
    }

    private static CSharpCompilation Compile(string name, string source, IEnumerable<MetadataReference> references) => CSharpCompilation.Create(
        name,
        [CSharpSyntaxTree.ParseText(source)],
        references,
        new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary, nullableContextOptions: NullableContextOptions.Enable)
    );
}
