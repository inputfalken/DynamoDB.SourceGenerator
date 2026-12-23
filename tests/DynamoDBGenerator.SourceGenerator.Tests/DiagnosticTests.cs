using System.Globalization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace DynamoDBGenerator.SourceGenerator.Tests;

public class DiagnosticTests
{
    private static readonly PortableExecutableReference[] References = $"{AppContext.GetData("TRUSTED_PLATFORM_ASSEMBLIES")}"
        .Split(Path.PathSeparator)
        .Select(x => MetadataReference.CreateFromFile(x))
        .ToArray();

    [Theory]
    [InlineData(
        "[DynamoDBMarshaller] public partial class Host { public HashSet<Guid> Ids { get; set; } = []; }",
        "'Host': 'System.Collections.Generic.HashSet<System.Guid>' is not supported, only sets of strings or numbers are"
    )]
    [InlineData(
        "[DynamoDBMarshaller] public partial class Host { public Dictionary<int, string> Names { get; set; } = []; }",
        "'Host': 'System.Collections.Generic.Dictionary<int, string>' is not supported, only string keys are"
    )]
    [InlineData(
        "[DynamoDBMarshaller] public partial class Host { [DynamoDBProperty(typeof(Converter))] public int Count { get; set; } }",
        "'Host': 'Amazon.DynamoDBv2.DataModel.DynamoDBPropertyAttribute(typeof(Converter))' is not supported, only a name is"
    )]
    [InlineData(
        "[DynamoDBMarshaller] public partial class Host { [DynamoDBHashKey] public string Id { get; set; } [DynamoDBGlobalSecondaryIndexHashKey] public string Email { get; set; } }",
        "'Host': The index attribute on 'Email' has no index name"
    )]
    [InlineData(
        "[DynamoDBMarshaller, DynamoDbMarshallerOptions(Converters = typeof(Converters))] public partial class Host; public class Converters : AttributeValueConverters { public IValueTypeConverter<DateTime> UnixTime { get; } }",
        "'Host': 'System.DateTime' has several converters: UnixTime, DateTimeConverter"
    )]
    [InlineData(
        "[DynamoDBMarshaller] internal partial class Host;",
        "'Host': Only public types that are neither nested nor generic are supported"
    )]
    [InlineData(
        "[DynamoDBMarshaller] public partial class Host<T>;",
        "'Host<T>': Only public types that are neither nested nor generic are supported"
    )]
    [InlineData(
        "public class Outer { [DynamoDBMarshaller] public partial class Host; }",
        "'Outer.Host': Only public types that are neither nested nor generic are supported"
    )]
    [InlineData(
        "[DynamoDBMarshaller] public partial class Host { public object Value { get; set; } }",
        "'Host': 'object' is not supported, add a custom converter for it"
    )]
    [InlineData(
        "[DynamoDBMarshaller] public partial class Host { public dynamic Value { get; set; } }",
        "'Host': 'dynamic' is not supported, add a custom converter for it"
    )]
    [InlineData(
        "[DynamoDBMarshaller] public partial class Host { public Version Value { get; set; } }",
        "'Host': 'System.Version' is not supported, add a custom converter for it"
    )]
    [InlineData(
        "[DynamoDBMarshaller] public partial class Host { public System.Text.Json.JsonElement Value { get; set; } }",
        "'Host': 'System.Text.Json.JsonElement' is not supported, add a custom converter for it"
    )]
    [InlineData(
        "[DynamoDBMarshaller] public partial class Host { public Names Value { get; set; } } public class Names : List<string>;",
        "'Host': 'Names' is not supported, add a custom converter for it"
    )]
    [InlineData(
        "[DynamoDBMarshaller] public partial class Host { public Letters Value { get; set; } } public class Letters : IEnumerable<char> { public int Count => 0; public IEnumerator<char> GetEnumerator() => null; System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => null; }",
        "'Host': 'Letters' is not supported, add a custom converter for it"
    )]
    [InlineData(
        "[DynamoDBMarshaller] public partial class Host { [DynamoDBProperty(StoreAsEpoch = true)] public DateTime Expires { get; set; } }",
        "'Host': 'StoreAsEpoch' on 'Expires' is not supported, remove it and add a custom converter"
    )]
    [InlineData(
        "[DynamoDBMarshaller] public partial class Host { [DynamoDBHashKey(\"PK\"), DynamoDBProperty(true)] public DateTime Created { get; set; } }",
        "'Host': 'StoreAsEpoch' on 'Created' is not supported, remove it and add a custom converter"
    )]
    [InlineData(
        "[DynamoDBMarshaller] public partial class Host { [DynamoDBHashKey(\"PK\", StoreAsEpochLong = true)] public DateTime Expires { get; set; } }",
        "'Host': 'StoreAsEpochLong' on 'Expires' is not supported, remove it and add a custom converter"
    )]
    [InlineData(
        "[DynamoDBMarshaller] public partial class Host { [DynamoDBProperty(Converter = typeof(Converter))] public int Count { get; set; } }",
        "'Host': 'Converter' on 'Count' is not supported, remove it and add a custom converter"
    )]
    [InlineData(
        "[DynamoDBMarshaller] public partial class Host { [DynamoDBAutoGeneratedTimestamp(typeof(Converter))] public DateTime? Changed { get; set; } }",
        "'Host': 'Converter' on 'Changed' is not supported, remove it and add a custom converter"
    )]
    [InlineData(
        "[DynamoDBMarshaller] public partial class Host { public Queue<int> Jobs { get; set; } }",
        "'Host': 'System.Collections.Generic.Queue<int>' is not supported, add a custom converter for it"
    )]
    [InlineData(
        "[DynamoDBMarshaller] public partial class Host { public System.Collections.Immutable.ImmutableArray<string> Tags { get; set; } }",
        "'Host': 'System.Collections.Immutable.ImmutableArray<string>' is not supported, add a custom converter for it"
    )]
    [InlineData(
        "[DynamoDBMarshaller] public partial class Host { public System.Collections.Immutable.ImmutableHashSet<string> Tags { get; set; } }",
        "'Host': 'System.Collections.Immutable.ImmutableHashSet<string>' is not supported, add a custom converter for it"
    )]
    [InlineData(
        "[DynamoDBMarshaller] public partial class Host { public Page<int> Page { get; set; } } public class Page<T> : List<T>;",
        "'Host': 'Page<int>' is not supported, add a custom converter for it"
    )]
    [InlineData(
        "[DynamoDBMarshaller] public partial class Host { public int[,] Grid { get; set; } }",
        "'Host': 'int[*,*]' is not supported, use a jagged array instead"
    )]
    [InlineData(
        "[DynamoDBMarshaller(ArgumentType = typeof(int[,]))] public partial class Host;",
        "'Host': 'int[*,*]' is not supported, use a jagged array instead"
    )]
    [InlineData(
        "[DynamoDBMarshaller] public partial record Host([property: DynamoDBIgnore] string Name);",
        "'Host': 'Host' has no constructor that can be called with the values that are read"
    )]
    public void RunGenerators_UnsupportedType_ReportsReason(string source, string message)
    {
        var diagnostic = RunGenerators(source).Diagnostics.Should().ContainSingle().Subject;

        diagnostic.Severity.Should().Be(DiagnosticSeverity.Error);
        diagnostic.GetMessage().Should().Be($"Could not generate a marshaller for {message}");
        diagnostic.Location.SourceTree
            .Should()
            .BeAssignableTo<SyntaxTree>()
            .Which
            .GetText(TestContext.Current.CancellationToken)
            .ToString(diagnostic.Location.SourceSpan)
            .Should()
            .Be("Host");
    }

    [Theory(Timeout = 30_000)]
    [InlineData("public class Node<T> { public Node<List<T>> Next { get; set; } }")]
    [InlineData("public class Node<T> { public List<Node<T[]>> Next { get; set; } }")]
    [InlineData("public class Node<T> { public Node<T>.Inner Next { get; set; } public class Inner { public Node<Inner> Next { get; set; } } }")]
    public async Task RunGenerators_ExpandingGenericType_ReportsReason(string node)
    {
        var result = await Task.Run(() => RunGenerators($"[DynamoDBMarshaller] public partial class Host {{ public Node<int> Node {{ get; set; }} }} {node}"), TestContext.Current.CancellationToken);

        result.Diagnostics.Should().ContainSingle().Which.GetMessage()
            .Should()
            .Contain("Node<")
            .And.EndWith("is nested too deeply, only 10 levels of generic types are supported");
    }

    [Theory]
    [InlineData("public {0} Value {{ get; set; }}")]
    [InlineData("public List<{0}> Value {{ get; set; }}")]
    public void RunGenerators_LongTuple_ReportsReason(string member)
    {
        var name = new string('N', 100);
        var tuple = $"({string.Join(", ", Enumerable.Range(1, 12).Select(x => $"{name} Value{x}"))})";

        RunGenerators($"[DynamoDBMarshaller] public partial class Host {{ {string.Format(CultureInfo.InvariantCulture, member, tuple)} }} public class {name};")
            .Diagnostics.Should().ContainSingle().Which.GetMessage()
            .Should()
            .EndWith("is too long, use a record or a shorter tuple instead");
    }

    [Fact(Timeout = 30_000)]
    public async Task RunGenerators_WideExpandingType_ReportsReason()
    {
        const string source = "[DynamoDBMarshaller] public partial class Host { public Node<int> Node { get; set; } } public class Node<T> { public Node<(T, T, T, T, T)> Next { get; set; } }";

        var result = await Task.Run(() => RunGenerators(source), TestContext.Current.CancellationToken);

        result.Diagnostics.Should().ContainSingle().Which.GetMessage().Should().EndWith("is too long, use a record or a shorter tuple instead");
    }

    [Theory]
    [InlineData(59, 0)]
    [InlineData(60, 1)]
    public void RunGenerators_LongTupleArgument_ReportsReasonAboveLimit(int count, int expected)
    {
        var tuple = string.Join(", ", Enumerable.Range(1, count).Select(x => $"int A{x}"));

        RunGenerators($"[DynamoDBMarshaller(ArgumentType = typeof(({tuple})))] public partial class Host;").Diagnostics.Should().HaveCount(expected);
    }

    [Fact]
    public void RunGenerators_WarningsAreDisabled_ReportsError()
    {
        RunGenerators(
            """
            #pragma warning disable
            [DynamoDBMarshaller] internal partial class Host;
            """
        ).Diagnostics.Should().ContainSingle().Which.IsSuppressed.Should().BeFalse();
    }

    [Fact]
    public void RunGenerators_OneTypeIsNotSupported_GeneratesOthers()
    {
        RunGenerators(
            """
            [DynamoDBMarshaller] internal partial class Unsupported;
            [DynamoDBMarshaller] public partial class Supported;
            """
        ).GeneratedTrees.Should().ContainSingle().Which.FilePath.Should().EndWith("Supported.g.cs");
    }

    [Theory]
    [InlineData("[DynamoDBMarshaller, DynamoDbMarshallerOptions(Converters = typeof(Converters))] public partial class Host { public Version Value { get; set; } } public class Converters : AttributeValueConverters { public IReferenceTypeConverter<Version> Version { get; } }")]
    [InlineData("[DynamoDBMarshaller] public partial class Host { public Empty Empty { get; set; } public ReadOnly ReadOnly { get; set; } } public class Empty; public class ReadOnly { public int Count { get; } }")]
    [InlineData("[DynamoDBMarshaller] public partial class Host { public System.Numerics.Vector3 Position { get; set; } public KeyValuePair<string, int> Pair { get; set; } }")]
    [InlineData("namespace System.Orders { [DynamoDBMarshaller] public partial class Host { public Item Item { get; set; } } public class Item { public int Count { get; set; } } }")]
    [InlineData("[DynamoDBMarshaller] public partial record Host(List<int> Items) : IEnumerable<int> { public IEnumerator<int> GetEnumerator() => null; System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => null; }")]
    [InlineData("[DynamoDBMarshaller] public partial class Host : IEnumerable<int> { public List<int> Items { get; } [DynamoDBMarshallerConstructor] public Host(List<int> items) { Items = items; } public IEnumerator<int> GetEnumerator() => null; System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => null; }")]
    [InlineData("[DynamoDBMarshaller(ArgumentType = typeof((Queue<int> Jobs, System.Collections.Immutable.ImmutableArray<string> Tags)))] public partial class Host;")]
    [InlineData("[DynamoDBMarshaller(ArgumentType = typeof(Tuple<string, int>))] public partial class Host;")]
    [InlineData("[DynamoDBMarshaller] public partial class Host { [DynamoDBProperty(StoreAsEpoch = false, Converter = null)] public DateTime Created { get; set; } }")]
    [InlineData("[DynamoDBMarshaller] public partial class Host { public List<List<List<List<List<List<List<List<List<List<List<int>>>>>>>>>>> Value { get; set; } }")]
    [InlineData("[DynamoDBMarshaller] public partial class Host { public A1.A2.A3.A4.A5.A6.A7.A8.A9.A10.A11 Value { get; set; } } public class A1 { public class A2 { public class A3 { public class A4 { public class A5 { public class A6 { public class A7 { public class A8 { public class A9 { public class A10 { public class A11 { public int Value { get; set; } } } } } } } } } } } }")]
    [InlineData("[DynamoDBMarshaller] public partial class Host { public Values<int> Value { get; set; } } public class Values<T> : IReadOnlyList<T> { public static implicit operator Values<T>(T[] items) => null; public T this[int index] => default; public int Count => 0; public IEnumerator<T> GetEnumerator() => null; System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => null; }")]
    [InlineData("[DynamoDBMarshaller] public partial record Host(int Id, [property: DynamoDBIgnore] string Name = null, params int[] @class);")]
    public void RunGenerators_SupportedType_ReportsNothing(string source)
    {
        RunGenerators(source).Diagnostics.Should().BeEmpty();
    }

    private static GeneratorDriverRunResult RunGenerators(string source)
    {
        var syntaxTree = CSharpSyntaxTree.ParseText(
            $"""
             using System;
             using System.Collections.Generic;
             using Amazon.DynamoDBv2.DataModel;
             using DynamoDBGenerator.Attributes;
             using DynamoDBGenerator.Converters;
             using DynamoDBGenerator.Options;
             {source}
             public class Converter;
             """
        );
        var compilation = CSharpCompilation.Create(
            nameof(DiagnosticTests),
            [syntaxTree],
            References,
            new CSharpCompilationOptions(OutputKind.DynamicallyLinkedLibrary)
        );

        return CSharpGeneratorDriver.Create(new DynamoDBDMarshaller()).RunGenerators(compilation).GetRunResult();
    }
}
