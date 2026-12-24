using Microsoft.CodeAnalysis;
using static Microsoft.CodeAnalysis.IncrementalStepRunReason;

namespace DynamoDBGenerator.SourceGenerator.Tests.Generation;

public sealed class IncrementalTests
{
    private const string Host = "[DynamoDBMarshaller] public partial class Host { public Item Item { get; set; } }";
    private const string UnsupportedHost = "[DynamoDBMarshaller] public partial class Host { public object Value { get; set; } }";

    [Theory]
    [InlineData("public class Item { public int A { get; set; } int B() { return 1; } }", "public class Item { public int A { get; set; } int B() { return 2; } }", Label = "Method body")]
    [InlineData("public class Item { public int A { get; set; } int B() => 1; }", "public class Item { public int A { get; set; } int B() => 2; }", Label = "Expression body")]
    [InlineData("public class Item { public int A { get; set; } }", "/* Comment */ public class Item { public int A { get; set; } }", Label = "Comment")]
    public void RunGenerators_DeclarationsAreSame_KeepsOutput(string before, string after)
    {
        var host = GeneratorRun.Parse(Host);
        var compilation = GeneratorRun.Compile(host, GeneratorRun.Parse(after));

        var edited = GeneratorRun.Create().Run(GeneratorRun.Compile(host, GeneratorRun.Parse(before))).Run(compilation);

        Reasons(edited).Should().Equal(Cached);
        Output(edited).Should().Equal(Output(GeneratorRun.Create().Run(compilation)));
    }

    [Theory]
    [InlineData("public class Item { public int A => 1; }", "public class Item { public int A; }", Label = "Property to field")]
    [InlineData("public class Item { public int A { get; set; } }", "public class Item { public long A { get; set; } }", Label = "Property type")]
    [InlineData("public record Item(int A);", "public record Item(long A);", Label = "Record parameter type")]
    [InlineData("public class Item { public E A { get; set; } } public enum E { X }", "public class Item { public E A { get; set; } } public enum E : long { X }", Label = "Enum type")]
    [InlineData("public class Item : A; public class A { public int X { get; set; } } public class B { public int Y { get; set; } }", "public class Item : B; public class A { public int X { get; set; } } public class B { public int Y { get; set; } }", Label = "Base type")]
    [InlineData("public class Item { [DynamoDBProperty(\"a\")] public int A { get; set; } }", "public class Item { [DynamoDBProperty(\"b\")] public int A { get; set; } }", Label = "Attribute argument")]
    [InlineData("public class Item { [DynamoDBProperty(Name)] public int A { get; set; } const string Name = \"a\"; }", "public class Item { [DynamoDBProperty(Name)] public int A { get; set; } const string Name = \"b\"; }", Label = "Constant")]
    [InlineData("public class Item { int X; const string Name = \"a\"; [DynamoDBProperty(Name)] public int A { get; set; } }", "public class Item { int X; const string Name = \"b\"; [DynamoDBProperty(Name)] public int A { get; set; } }", Label = "Constant after a field")]
    [InlineData(
        "public class Item { public int A { get; } public int B { get; } [DynamoDBMarshallerConstructor] public Item(int a, int b) { A = a; B = b; } }",
        "public class Item { public int A { get; } public int B { get; } [DynamoDBMarshallerConstructor] public Item(int a, int b) { A = b; B = a; } }",
        Label = "Constructor assignments"
    )]
    [InlineData(
        "public class Item(int a = 1) { public int B { get; } = 1; public int C { get; set; } = a; }",
        "public class Item(int a = 1) { public int B { get; } = a; public int C { get; set; } = 1; }",
        Label = "Property initializers that use a primary constructor"
    )]
    [InlineData(
        "public class Item(int a = 1) { public readonly int B = 1; public int C = a; }",
        "public class Item(int a = 1) { public readonly int B = a; public int C = 1; }",
        Label = "Field initializers that use a primary constructor"
    )]
    [InlineData(
        "public partial record Item(int A); public partial record Item { public int A { get; set; } = 1; }",
        "public partial record Item(int A); public partial record Item { public int A { get; set; } = A; }",
        Label = "Property initializer in another part of a record"
    )]
    [InlineData(
        "public record Item(int A) { int b = A; int c; public int A { get => c; set => c = value; } }",
        "public record Item(int A) { int b = A; int c; public int A { get => b; set => b = value; } }",
        Label = "Field that a property of a record uses"
    )]
    [InlineData(
        "public partial class Item(int a = 1); public partial class Item { public int B { get; } = 1; public int C { get; set; } = a; }",
        "public partial class Item(int a = 1); public partial class Item { public int B { get; } = a; public int C { get; set; } = 1; }",
        Label = "Property initializers in another part of a class"
    )]
    [InlineData(
        "public class Item { public int A { get => 1; } public Item(int a = 1) { } }",
        "public class Item { public int A { get => field; } public Item(int a = 1) { } }",
        Label = "Property that gets a field"
    )]
    [InlineData(
        "public class Item { int field; public int A { get => this.field; } public Item(int a = 1) { } }",
        "public class Item { int field; public int A { get => field; } public Item(int a = 1) { } }",
        Label = "Property that gets a field with the name of another"
    )]
    [InlineData(
        "public partial class Item(int a = 1); public partial class Item { public readonly int B = 1; public int C = a; }",
        "public partial class Item(int a = 1); public partial class Item { public readonly int B = a; public int C = 1; }",
        Label = "Field initializers in another part of a class"
    )]
    [InlineData(
        "public record Item(int A) : Base(1); public record Base { public int A { get; set; } public Base(int a) => A = a; }",
        "public record Item(int A) : Base(A); public record Base { public int A { get; set; } public Base(int a) => A = a; }",
        Label = "Argument for the base type"
    )]
    [InlineData("#nullable enable\npublic class Item { public string A { get; set; } }", "#nullable disable\npublic class Item { public string A { get; set; } }", Label = "Changed nullable directive")]
    [InlineData("#nullable enable\npublic class Item { public string A { get; set; } }", "public class Item { public string A { get; set; } }", Label = "Removed nullable directive")]
    [InlineData("#if false\n#nullable enable\n#endif\npublic class Item { public string A { get; set; } }", "#if true\n#nullable enable\n#endif\npublic class Item { public string A { get; set; } }", Label = "Activated nullable directive")]
    [InlineData("public class Item { public int X = 1; public string A { get; set; } }", "public class Item { public int X =\n#nullable enable\n1; public string A { get; set; } }", Label = "Nullable directive added to an initializer")]
    [InlineData("public class Item { public int X =\n#nullable enable\n1; public string A { get; set; } public int Y = 1; }", "public class Item { public int X = 1; public string A { get; set; } public int Y =\n#nullable enable\n1; }", Label = "Nullable directive moved to another initializer")]
    public void RunGenerators_DeclarationsDiffer_UpdatesOutput(string before, string after)
    {
        var host = GeneratorRun.Parse(Host);

        AssertUpdated(GeneratorRun.Compile(host, GeneratorRun.Parse(before)), GeneratorRun.Compile(host, GeneratorRun.Parse(after)));
    }

    [Fact]
    public void RunGenerators_FileIsAdded_UpdatesOutput()
    {
        var before = GeneratorRun.Compile(GeneratorRun.Parse(Host), GeneratorRun.Parse("public partial class Item { public int A { get; set; } }"));

        AssertUpdated(before, before.AddSyntaxTrees(GeneratorRun.Parse("public partial class Item { public int B { get; set; } }")));
    }

    [Fact]
    public void RunGenerators_NullableIsEnabledInOptions_UpdatesOutput()
    {
        var before = GeneratorRun.Compile(GeneratorRun.Parse("[DynamoDBMarshaller] public partial class Host { public string A { get; set; } }"));

        AssertUpdated(before, before.WithOptions(before.Options.WithNullableContextOptions(NullableContextOptions.Enable)));
    }

    [Fact]
    public void RunGenerators_ReferencedTypeDiffers_UpdatesOutput()
    {
        var app = GeneratorRun.Compile(GeneratorRun.Parse(Host));

        AssertUpdated(
            app.AddReferences(GeneratorRun.Compile(GeneratorRun.Parse("public class Item { public int A { get; set; } }")).WithAssemblyName("Items").ToMetadataReference()),
            app.AddReferences(GeneratorRun.Compile(GeneratorRun.Parse("public class Item { public int B { get; set; } }")).WithAssemblyName("Items").ToMetadataReference())
        );
    }

    [Theory]
    [InlineData("public class Item { int A() { return 1; } }", "public class Item { int A() { return 2; } }", Label = "Another type")]
    [InlineData("public partial class Host { int A() { return 1; } }", "public partial class Host { int A() { return 2; } }", Label = "Another part of the type")]
    public void RunGenerators_OtherFileOfUnsupportedTypeIsEdited_KeepsError(string before, string after)
    {
        var host = GeneratorRun.Parse(UnsupportedHost);

        var edited = GeneratorRun.Create()
            .Run(GeneratorRun.Compile(GeneratorRun.Parse(before), host))
            .Run(GeneratorRun.Compile(GeneratorRun.Parse(after), host));

        Reasons(edited).Should().Equal(Cached);
        edited.GetRunResult().Diagnostics.Should().ContainSingle().Which.Location.SourceTree.Should().BeSameAs(host);
    }

    [Fact]
    public void RunGenerators_FileOfUnsupportedTypeIsEdited_MovesErrorToNewFile()
    {
        var host = GeneratorRun.Parse($"/* Comment */ {UnsupportedHost}");

        var edited = GeneratorRun.Create()
            .Run(GeneratorRun.Compile(GeneratorRun.Parse(UnsupportedHost)))
            .Run(GeneratorRun.Compile(host));

        edited.GetRunResult().Diagnostics.Should().ContainSingle().Which.Location.SourceTree.Should().BeSameAs(host);
    }

    private static void AssertUpdated(Compilation before, Compilation after)
    {
        var driver = GeneratorRun.Create().Run(before);
        var edited = driver.Run(after);

        Reasons(edited).Should().Equal(Modified);
        Output(edited).Should().Equal(Output(GeneratorRun.Create().Run(after))).And.NotEqual(Output(driver));
    }

    private static IEnumerable<IncrementalStepRunReason> Reasons(GeneratorDriver driver) => driver.GetRunResult().Results.Single()
        .TrackedOutputSteps.SelectMany(x => x.Value).SelectMany(x => x.Outputs).Select(x => x.Reason);

    private static IEnumerable<string> Output(GeneratorDriver driver) => driver.GetRunResult().GeneratedTrees.Select(x => x.ToString());
}
