using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace DynamoDBGenerator.SourceGenerator.Tests;

public class IncrementalTests
{
    private const string Host = "[DynamoDBMarshaller] public partial class Host { public Item Item { get; set; } }";
    private const string UnsupportedHost = "[DynamoDBMarshaller] public partial class Host { public Item Item { get; set; } public object Value { get; set; } }";

    private static readonly PortableExecutableReference[] References = $"{AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")}"
        .Split(Path.PathSeparator)
        .Select(x => MetadataReference.CreateFromFile(x))
        .ToArray();

    [Theory]
    [InlineData("public class Item { public int A { get; set; } int B() { return 1; } }", "public class Item { public int A { get; set; } int B() { return 2; } }")]
    [InlineData("public class Item { public int A { get; set; } int B() => 1; }", "public class Item { public int A { get; set; } int B() => 2; }")]
    [InlineData("public class Item { public int A { get; set; } }", "/* Comment */ public class Item { public int A { get; set; } }")]
    public void RunGenerators_DeclarationsAreSame_DoesNotRunAgain(string before, string after)
    {
        var (edited, isSkipped) = Edit(Host, before, after);

        isSkipped.Should().BeTrue();
        Output(edited).Should().Equal(Output(Run(Host, after)));
    }

    [Theory]
    [InlineData("public class Item { public int A => 1; }", "public class Item { public int A; }")]
    [InlineData("public class Item { public int A { get; set; } }", "public class Item { public long A { get; set; } }")]
    [InlineData("public class Item { [DynamoDBProperty(\"a\")] public int A { get; set; } }", "public class Item { [DynamoDBProperty(\"b\")] public int A { get; set; } }")]
    [InlineData("public class Item { [DynamoDBProperty(Name)] public int A { get; set; } const string Name = \"a\"; }", "public class Item { [DynamoDBProperty(Name)] public int A { get; set; } const string Name = \"b\"; }")]
    [InlineData("public class Item { int X; const string Name = \"a\"; [DynamoDBProperty(Name)] public int A { get; set; } }", "public class Item { int X; const string Name = \"b\"; [DynamoDBProperty(Name)] public int A { get; set; } }")]
    [InlineData("#if false\n#nullable enable\n#endif\npublic class Item { public string A { get; set; } }", "#if true\n#nullable enable\n#endif\npublic class Item { public string A { get; set; } }")]
    [InlineData("public class Item { public E A { get; set; } } public enum E { X }", "public class Item { public E A { get; set; } } public enum E : long { X }")]
    [InlineData("public class Item : A; public class A { public int X { get; set; } } public class B { public int Y { get; set; } }", "public class Item : B; public class A { public int X { get; set; } } public class B { public int Y { get; set; } }")]
    [InlineData("#nullable enable\npublic class Item { public string A { get; set; } }", "#nullable disable\npublic class Item { public string A { get; set; } }")]
    [InlineData("#nullable enable\npublic class Item { public string A { get; set; } }", "public class Item { public string A { get; set; } }")]
    [InlineData("public class Item { public int X = 1; public string A { get; set; } }", "public class Item { public int X =\n#nullable enable\n1; public string A { get; set; } }")]
    [InlineData("public class Item { public int X =\n#nullable enable\n1; public string A { get; set; } public int Y = 1; }", "public class Item { public int X = 1; public string A { get; set; } public int Y =\n#nullable enable\n1; }")]
    [InlineData("public record Item(int A);", "public record Item(long A);")]
    [InlineData(
        "public class Item { public int A { get; } public int B { get; } [DynamoDBMarshallerConstructor] public Item(int a, int b) { A = a; B = b; } }",
        "public class Item { public int A { get; } public int B { get; } [DynamoDBMarshallerConstructor] public Item(int a, int b) { A = b; B = a; } }"
    )]
    [InlineData("public class Item(int a = 1) { public int B { get; } = 1; public int C { get; set; } = a; }", "public class Item(int a = 1) { public int B { get; } = a; public int C { get; set; } = 1; }")]
    public void RunGenerators_DeclarationsDiffer_RunsAgain(string before, string after)
    {
        var (edited, isSkipped) = Edit(Host, before, after);

        isSkipped.Should().BeFalse();
        Output(edited).Should().Equal(Output(Run(Host, after)));
        Output(edited).Should().NotEqual(Output(Run(Host, before)));
    }

    [Fact]
    public void RunGenerators_FileIsAdded_RunsAgain()
    {
        var (host, item, added) = (Parse(Host), Parse("public partial class Item { public int A { get; set; } }"), Parse("public partial class Item { public int B { get; set; } }"));
        var driver = Create().RunGenerators(Compile(host, item), TestContext.Current.CancellationToken);

        var edited = driver.RunGenerators(Compile(host, item, added), TestContext.Current.CancellationToken);

        Output(edited).Should().Equal(Output(Create().RunGenerators(Compile(host, item, added), TestContext.Current.CancellationToken)));
        Output(edited).Should().NotEqual(Output(driver));
    }

    [Theory]
    [InlineData("public class Item { int A() { return 1; } }", "public class Item { int A() { return 2; } }")]
    [InlineData("public partial class Host { int A() { return 1; } } public class Item;", "public partial class Host { int A() { return 2; } } public class Item;")]
    public void RunGenerators_OtherFileOfUnsupportedTypeIsEdited_KeepsError(string before, string after)
    {
        var (edited, isSkipped) = Edit(UnsupportedHost, before, after);

        isSkipped.Should().BeTrue();
        edited.GetRunResult().Diagnostics.Should().ContainSingle().Which.GetMessage().Should().Contain("'object' is not supported");
    }

    private static (GeneratorDriver Driver, bool IsSkipped) Edit(string host, string before, string after)
    {
        var hostTree = Parse(host);
        var driver = Create().RunGenerators(Compile(hostTree, Parse(before)), TestContext.Current.CancellationToken);
        var edited = driver.RunGenerators(Compile(hostTree, Parse(after)), TestContext.Current.CancellationToken);

        return (
            edited,
            edited.GetRunResult().Results.Single().TrackedOutputSteps
                .SelectMany(x => x.Value)
                .SelectMany(x => x.Outputs)
                .All(x => x.Reason is IncrementalStepRunReason.Cached)
        );
    }

    private static GeneratorDriver Run(string host, string item) =>
        Create().RunGenerators(Compile(Parse(host), Parse(item)), TestContext.Current.CancellationToken);

    private static IEnumerable<string> Output(GeneratorDriver driver) => driver.GetRunResult().GeneratedTrees.Select(x => x.ToString());

    private static CSharpGeneratorDriver Create() => CSharpGeneratorDriver.Create(
        [new DynamoDBDMarshaller().AsSourceGenerator()],
        driverOptions: new GeneratorDriverOptions(IncrementalGeneratorOutputKind.None, trackIncrementalGeneratorSteps: true)
    );

    private static CSharpCompilation Compile(params SyntaxTree[] trees) =>
        CSharpCompilation.Create(nameof(IncrementalTests), trees, References, new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary));

    private static SyntaxTree Parse(string source) => CSharpSyntaxTree.ParseText(
        $"""
         using Amazon.DynamoDBv2.DataModel;
         using DynamoDBGenerator.Attributes;
         {source}
         """
    );
}
