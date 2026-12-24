using System.Runtime.Loader;
using Amazon.DynamoDBv2.Model;
using Microsoft.CodeAnalysis;

namespace DynamoDBGenerator.SourceGenerator.Tests.Generation;

public sealed class ReferencedTypeTests
{
    public static IEnumerable<TheoryDataRow<string, Dictionary<string, AttributeValue>>> Contracts =>
    [
        new("public record Contract(string Id, int @class);", new() { ["Id"] = new() { S = "a" }, ["class"] = new() { N = "5" } })
        {
            Label = "Parameter with a keyword name"
        },
        new("[method: DynamoDBMarshallerConstructor] public record Contract(string Id, int Total);", new() { ["Id"] = new() { S = "a" }, ["Total"] = new() { N = "5" } })
        {
            Label = "Marked primary constructor"
        },
        new("public record Contract(string Id, int Total) { [DynamoDBMarshallerConstructor] public Contract(string Id) : this(Id, 3) { } public int Total { get; } = Total; }", new() { ["Id"] = new() { S = "a" }, ["Total"] = new() { N = "5" } })
        {
            Label = "Marked constructor that leaves out a read-only member"
        },
        new("public record Contract(string Id, int Total) { public Contract(string id) : this(id, 0) { } }", new() { ["Id"] = new() { S = "a" }, ["Total"] = new() { N = "5" } })
        {
            Label = "Constructor that calls another"
        },
        new("public record Base(string Id); public record Contract(string Id, int Total) : Base(Id);", new() { ["Id"] = new() { S = "a" }, ["Total"] = new() { N = "5" } })
        {
            Label = "Derived record"
        },
        new("public record Contract { public required string Id { get; init; } public Contract() { } public Contract(string Id) { this.Id = Id; } }", new() { ["Id"] = new() { S = "a" } })
        {
            Label = "Required member"
        },
        new("public record Contract { public required string Id { get; init; } public int Total { get; } public Contract() { } public Contract(string Id, int Total) { this.Id = Id; this.Total = Total; } }", new() { ["Id"] = new() { S = "a" }, ["Total"] = new() { N = "5" } })
        {
            Label = "Read-only member that only the longest constructor sets"
        },
        new("public class Contract { public string Url { get; set; } = null!; public Contract() { } public Contract(int Url) { } }", new() { ["Url"] = new() { S = "a" } })
        {
            Label = "Class with an unrelated parameter that has the name of a member"
        },
        new("public record Contract(string Id) { public long Total { get; } = 5; public Contract(string Id, int Total) : this(Id) { this.Total = Total; } }", new() { ["Id"] = new() { S = "a" }, ["Total"] = new() { N = "5" } })
        {
            Label = "Constructor with a parameter of another type than its member"
        },
        new("public record Contract(string Id) { public int Total { get; init; } public Contract(string Id, int Total) : this(Id) { } }", new() { ["Id"] = new() { S = "a" }, ["Total"] = new() { N = "5" } })
        {
            Label = "Constructor that does not store a settable member"
        },
        new("public record Contract { public string Id { get; init; } public int Total { get; init; } public Contract(string Id) { this.Id = Id; } public Contract(string Id, int Total) : this(Id) { } }", new() { ["Id"] = new() { S = "a" }, ["Total"] = new() { N = "5" } })
        {
            Label = "Longer of two constructors does not store a settable member"
        },
        new("public record Contract(string Id, int Total) { public Contract(string Id) : this(Id.Trim(), 0) { } }", new() { ["Id"] = new() { S = " a " }, ["Total"] = new() { N = "5" } })
        {
            Label = "Shorter constructor that changes the value"
        },
        new("public record Contract(string Id) { public int Total { get; } public Contract(string Id, int Total) : this(Id) { this.Total = Total; } }", new() { ["Id"] = new() { S = "a" }, ["Total"] = new() { N = "5" } })
        {
            Label = "Read-only member that the primary constructor does not set"
        }
    ];

    [Theory]
    [MemberData(nameof(Contracts))]
    public void Unmarshall_TypeFromOtherAssembly_ReadsAllMembers(string contract, Dictionary<string, AttributeValue> attributes) =>
        CompileCopy(contract)(attributes).Should().BeEquivalentTo(attributes);

    [Fact]
    public void RunGenerators_ConstructorInReferencedProjectCallsAnother_Compiles() =>
        DiagnoseProjectReference("public class Contract { public int Value { get; set; } public Contract(string text = null) : this(text, 1) { } public Contract(string text, int number) { } }")
            .Should().BeEmpty();

    [Fact]
    public void RunGenerators_ConstructorInReferencedProjectIsInternal_ReportsMissingConstructor() =>
        DiagnoseProjectReference("public class Contract { public int Value { get; set; } internal Contract() { } }")
            .Should().ContainSingle().Which.Should().Contain("'Contract' has no constructor that takes the values that are read");

    [Theory]
    [InlineData("public class Contract { public int Value { internal get; set; } }", "Contract", "", Label = "Getter")]
    [InlineData("public class Contract : AttributeValueConverters { internal Contract() { } }", "Host", "", Label = "Constructor of the converters")]
    [InlineData("public class Contract : AttributeValueConverters { internal IReferenceTypeConverter<Version> Converter { get; } }", "Host", "public Version Value { get; set; }", Label = "Converter")]
    public void RunGenerators_InternalsAreVisible_UsesThem(string contract, string entity, string hostMember)
    {
        const string friend = "[assembly: System.Runtime.CompilerServices.InternalsVisibleTo(\"App\")]";
        var contracts = Emit(GeneratorRun.Compile(GeneratorRun.Parse($"{friend} {contract}")).WithAssemblyName("Contracts"));
        var app = GeneratorRun
            .Compile(GeneratorRun.Parse(
                $$"""
                  [DynamoDBMarshaller(EntityType = typeof({{entity}}), AccessName = "Marshaller")]
                  [DynamoDbMarshallerOptions(Converters = typeof({{(entity is "Host" ? "Contract" : "AttributeValueConverters")}}))]
                  public partial class Host { {{hostMember}} public static object Get() => Marshaller.PrimaryKeyMarshaller; }
                  """
            ))
            .AddReferences(MetadataReference.CreateFromImage(contracts));

        GeneratorRun.Emit(app).Diagnostics.Should().BeEmpty();
    }

    [Theory]
    [InlineData("public class Contract { public int Total { get; } public Contract(int total = 1) { Total = total; } }", Label = "Class")]
    [InlineData("public record Contract { public int Total { get; } public Contract(int total = 1) { Total = total; } }", Label = "Record")]
    public void RunGenerators_OptionalParameterFromOtherAssemblyReplacesValue_ReportsMissingConstructor(string contract)
    {
        var contracts = Emit(GeneratorRun.Compile(GeneratorRun.Parse(contract)).WithAssemblyName("Contracts"));
        var app = GeneratorRun
            .Compile(GeneratorRun.Parse("[DynamoDBMarshaller(EntityType = typeof(Contract))] public partial class Host;"))
            .AddReferences(MetadataReference.CreateFromImage(contracts));

        GeneratorRun.Emit(app).Diagnostics.Should().ContainSingle().Which.Should().Contain("'Contract' has no constructor that takes the values that are read");
    }

    [Theory]
    [InlineData("public record Contract { public string? Url { get; set; } public Contract() { } public Contract(string? Url) { this.Url = Url ?? \"none\"; } }")]
    [InlineData("public record Contract { public string? Url { get; set; } public Contract(string? Url = null) { this.Url = Url ?? \"none\"; } }", Label = "Optional parameter")]
    public void Unmarshall_ConstructorFromOtherAssemblyReplacesNull_KeepsNull(string contract) =>
        CompileCopy(contract)([]).Should().BeEmpty();

    [Fact]
    public void Unmarshall_ConstructorFromOtherAssemblyReplacesNullAndMemberIsComputed_KeepsNull() =>
        CompileCopy("public record Contract { public string? Url { get; set; } public bool HasUrl => Url is not null; public Contract() { } public Contract(string? Url) { this.Url = Url ?? \"none\"; } }")([])
            .Should().BeEquivalentTo(new Dictionary<string, AttributeValue> { ["HasUrl"] = new() { BOOL = false } });

    private static IEnumerable<string> DiagnoseProjectReference(string contract) =>
        GeneratorRun.Emit(
            GeneratorRun
                .Compile(GeneratorRun.Parse("[DynamoDBMarshaller(EntityType = typeof(Contract))] public partial class Host;"))
                .AddReferences(GeneratorRun.Compile(GeneratorRun.Parse(contract)).WithAssemblyName("Contracts").ToMetadataReference())
        ).Diagnostics;

    private static Func<Dictionary<string, AttributeValue>, Dictionary<string, AttributeValue>> CompileCopy(string contract)
    {
        var contracts = Emit(GeneratorRun.Compile(GeneratorRun.Parse($"#nullable enable\n{contract}")).WithAssemblyName("Contracts"));
        var app = Emit(
            GeneratorRun.Compile(
                GeneratorRun.Parse(
                    """
                    using Amazon.DynamoDBv2.Model;
                    #nullable enable
                    [DynamoDBMarshaller(EntityType = typeof(Contract))]
                    public partial class Host
                    {
                        public static Dictionary<string, AttributeValue> Copy(Dictionary<string, AttributeValue> attributes) =>
                            ContractMarshaller.Marshall(ContractMarshaller.Unmarshall(attributes));
                    }
                    """
                )
            ).AddReferences(MetadataReference.CreateFromImage(contracts))
        );

        var context = new AssemblyLoadContext(nameof(ReferencedTypeTests), isCollectible: true);
        context.LoadFromStream(new MemoryStream(contracts));

        return context.LoadFromStream(new MemoryStream(app))
            .ExportedTypes.Single(x => x.Name is "Host")
            .GetMethods().Single(x => x.Name is "Copy")
            .CreateDelegate<Func<Dictionary<string, AttributeValue>, Dictionary<string, AttributeValue>>>();
    }

    private static byte[] Emit(Compilation compilation)
    {
        var (diagnostics, assembly) = GeneratorRun.Emit(compilation);
        diagnostics.Should().BeEmpty();

        return assembly;
    }
}
