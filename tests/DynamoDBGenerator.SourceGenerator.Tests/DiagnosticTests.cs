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
