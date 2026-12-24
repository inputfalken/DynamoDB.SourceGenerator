namespace DynamoDBGenerator.SourceGenerator.Tests.Generation;

public sealed class WarningTests
{
    [Theory]
    [InlineData("[Obsolete] public string Value { get; set; }")]
    [InlineData("[Obsolete(\"Use another\")] public string Value { get; set; }")]
    [InlineData("[Obsolete(\"Use another\", DiagnosticId = \"OLD1\")] public string Value { get; set; }")]
    [InlineData("public string Value { get; [Obsolete(\"Use another\", DiagnosticId = \"OLD1\")] set; }")]
    [InlineData("[System.Diagnostics.CodeAnalysis.Experimental(\"NEW1\")] public string Value { get; set; }")]
    [InlineData("public New Value { get; set; }", Label = "Experimental type")]
    [InlineData("public List<Old.Nested> Values { get; set; }", Label = "Type nested in an obsolete type")]
    [InlineData("public Dictionary<string, int> Values { get; set; }")]
    [InlineData("public Dictionary<string, Dictionary<string, string>> Values { get; set; }")]
    [InlineData("public IDictionary<string, int> Values { get; set; }")]
    [InlineData("public IReadOnlyDictionary<string, int> Values { get; set; }")]
    [InlineData("public System.Linq.ILookup<string, int> Values { get; set; }")]
    [InlineData("public KeyValuePair<string, string> Value { get; set; }")]
    [InlineData("\n#nullable enable\npublic Dictionary<string, int> Values { get; set; } = [];\n#nullable disable\n", Label = "Dictionary with nullable enabled")]
    public void RunGenerators_Member_CompilesWithoutWarnings(string member) =>
        GeneratorRun.Diagnose(
            $$"""
              #pragma warning disable OLD1, NEW1
              [DynamoDBMarshaller] public partial class Host { [DynamoDBHashKey] public string Id { get; set; } {{member}} }
              [Obsolete("Use another", DiagnosticId = "OLD1")] public class Old { public class Nested { public int Count { get; set; } } }
              [System.Diagnostics.CodeAnalysis.Experimental("NEW1")] public class New { public int Count { get; set; } }
              """
        ).Should().BeEmpty();

    [Theory]
    [InlineData("[DynamoDBMarshaller(EntityType = typeof(Entity)), Obsolete(\"Use another\", DiagnosticId = \"OLD1\")] public partial class Host; public class Entity;", Label = "Host")]
    [InlineData("[DynamoDBMarshaller(EntityType = typeof(Entity))] public partial class Host; [Obsolete(\"Use another\", DiagnosticId = \"OLD1\")] public class Entity;", Label = "Entity")]
    [InlineData("[DynamoDBMarshaller, DynamoDbMarshallerOptions(Converters = typeof(Converters))] public partial class Host; [Obsolete(\"Use another\", DiagnosticId = \"OLD1\")] public class Converters : AttributeValueConverters;", Label = "Converters")]
    public void RunGenerators_ObsoleteType_CompilesWithoutWarnings(string source) =>
        GeneratorRun.Diagnose($"#pragma warning disable OLD1\n{source}").Should().BeEmpty();

    [Fact]
    public void RunGenerators_DiagnosticIdIsNotIdentifier_LeavesIdOutOfPragma() =>
        GeneratorRun.Run(
            """
            [DynamoDBMarshaller]
            public partial class Host
            {
                [Obsolete("Use another", DiagnosticId = "OLD-3")] public string A { get; set; }
                [Obsolete("Use another", DiagnosticId = "OLD2")] public string B { get; set; }
            }
            """
        ).GeneratedTrees.Should().ContainSingle()
        .Which.ToString().Split('\n', StringSplitOptions.TrimEntries)
        .Should().ContainSingle(x => x.StartsWith("#pragma warning disable"))
        .Which.Should().Be("#pragma warning disable CS0108, CS0612, CS0618, CS1591, OLD2");
}
