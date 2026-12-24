using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Extensions;
using DynamoDBGenerator.Options;
using DynamoDBGenerator.SourceGenerator.Tests.Objects;
using DynamoDBGenerator.SourceGenerator.Tests.Support;

namespace DynamoDBGenerator.SourceGenerator.Tests.Names;

public sealed class GeneratedNameTests
{
    private static readonly GeneratedIdentifiers GeneratedIdentifiersElement = new()
    {
        Options = "a",
        This = "b",
        Event = "c",
        Class = "d",
        Entity = "e",
        DataMember = "f",
        AttributeValues = "g",
        ___AttributeValueMarshaller___ = "h",
        ___AttributeValueUnmarshaller___ = "i",
        ExceptionHelper = "j",
        MarshallHelper = "k"
    };

    private static readonly TrackerNames TrackerNamesElement = new()
    {
        TrackerNamesNames = "a",
        TrackerNamesValues = "b",
        Child = new() { NestedNames = "c", NestedValues = "d" }
    };

    public static IEnumerable<TheoryDataRow<StoredCase>> Objects =>
    [
        ObjectRows.Stored(
            GeneratedIdentifiers.GeneratedIdentifiersMarshaller,
            GeneratedIdentifiersElement,
            new()
            {
                ["Options"] = new() { S = "a" },
                ["This"] = new() { S = "b" },
                ["Event"] = new() { S = "c" },
                ["Class"] = new() { S = "d" },
                ["Entity"] = new() { S = "e" },
                ["DataMember"] = new() { S = "f" },
                ["AttributeValues"] = new() { S = "g" },
                ["___AttributeValueMarshaller___"] = new() { S = "h" },
                ["___AttributeValueUnmarshaller___"] = new() { S = "i" },
                ["ExceptionHelper"] = new() { S = "j" },
                ["MarshallHelper"] = new() { S = "k" }
            }
        ),
        ObjectRows.Stored(
            TrackerNames.TrackerNamesMarshaller,
            TrackerNamesElement,
            new()
            {
                ["TrackerNamesNames"] = new() { S = "a" },
                ["TrackerNamesValues"] = new() { S = "b" },
                ["Child"] = new() { M = new() { ["NestedNames"] = new() { S = "c" }, ["NestedValues"] = new() { S = "d" } } }
            }
        ),
        ObjectRows.Stored(
            DeclaredMarshallerOptions.DeclaredMarshallerOptionsMarshaller(new(new("dependency"))),
            new() { MarshallerOptions = "a" },
            new() { ["MarshallerOptions"] = new() { S = "a" } }
        ),
        ObjectRows.Stored(
            InheritedMarshallerOptions.InheritedMarshallerOptionsMarshaller,
            new() { MarshallerOptions = "a" },
            new() { ["MarshallerOptions"] = new() { S = "a" } }
        ),
        ObjectRows.Stored(
            TakenFallbackName.TakenFallbackNameMarshaller,
            new() { MarshallerOptions = "a", GeneratedMarshallerOptions = "b" },
            new() { ["MarshallerOptions"] = new() { S = "a" }, ["GeneratedMarshallerOptions"] = new() { S = "b" } }
        ),
        ObjectRows.Stored(
            AttributeValueMarshaller.AttributeValueMarshallerMarshaller,
            new() { Child = new() { Name = "a" } },
            new() { ["Child"] = new() { M = new() { ["Name"] = new() { S = "a" } } } }
        )
    ];

    [Theory]
    [MemberData(nameof(Objects))]
    public void Marshall_NamesUsedByGeneratedCode_WritesMembers(StoredCase stored) =>
        stored.Marshall().Should().BeEquivalentTo(stored.Attributes);

    [Theory]
    [MemberData(nameof(Objects))]
    public void Unmarshall_NamesUsedByGeneratedCode_ReadsMembers(StoredCase stored) =>
        stored.Unmarshall().Should().BeEquivalentTo(stored.Value);

    [Fact]
    public void ToAttributeExpression_MembersNamedLikeGeneratedIdentifiers_UsesTheirNamesAndValues()
    {
        var result = GeneratedIdentifiers.GeneratedIdentifiersMarshaller.ToAttributeExpression(
            GeneratedIdentifiersElement,
            (x, y) => $"{x.Options} = {y.Options} AND {x.This} = {y.This} AND {x.Event} = {y.Event} AND {x.Class} = {y.Class}",
            (x, y) => $"{x.Entity} = {y.Entity} AND {x.DataMember} = {y.DataMember} AND {x.AttributeValues} = {y.AttributeValues}",
            (x, y) => $"{x.___AttributeValueMarshaller___} = {y.___AttributeValueMarshaller___} AND {x.___AttributeValueUnmarshaller___} = {y.___AttributeValueUnmarshaller___}",
            (x, y) => $"{x.ExceptionHelper} = {y.ExceptionHelper} AND {x.MarshallHelper} = {y.MarshallHelper}"
        );

        result.Expressions.Should().Equal(
            "#Options = :p1 AND #This = :p2 AND #Event = :p3 AND #Class = :p4",
            "#Entity = :p5 AND #DataMember = :p6 AND #AttributeValues = :p7",
            "#___AttributeValueMarshaller___ = :p8 AND #___AttributeValueUnmarshaller___ = :p9",
            "#ExceptionHelper = :p10 AND #MarshallHelper = :p11"
        );
        result.Names.Should().BeEquivalentTo(new Dictionary<string, string>
        {
            ["#Options"] = "Options",
            ["#This"] = "This",
            ["#Event"] = "Event",
            ["#Class"] = "Class",
            ["#Entity"] = "Entity",
            ["#DataMember"] = "DataMember",
            ["#AttributeValues"] = "AttributeValues",
            ["#___AttributeValueMarshaller___"] = "___AttributeValueMarshaller___",
            ["#___AttributeValueUnmarshaller___"] = "___AttributeValueUnmarshaller___",
            ["#ExceptionHelper"] = "ExceptionHelper",
            ["#MarshallHelper"] = "MarshallHelper"
        });
        result.Values.Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
        {
            [":p1"] = new() { S = "a" },
            [":p2"] = new() { S = "b" },
            [":p3"] = new() { S = "c" },
            [":p4"] = new() { S = "d" },
            [":p5"] = new() { S = "e" },
            [":p6"] = new() { S = "f" },
            [":p7"] = new() { S = "g" },
            [":p8"] = new() { S = "h" },
            [":p9"] = new() { S = "i" },
            [":p10"] = new() { S = "j" },
            [":p11"] = new() { S = "k" }
        });
    }

    [Fact]
    public void ToAttributeExpression_MembersNamedLikeTrackers_UsesTheirNamesAndValues()
    {
        var result = TrackerNames.TrackerNamesMarshaller.ToAttributeExpression(
            TrackerNamesElement,
            (x, y) => $"{x.TrackerNamesNames} = {y.TrackerNamesNames} AND {x.TrackerNamesValues} = {y.TrackerNamesValues}",
            (x, y) => $"{x.Child.NestedNames} = {y.Child.NestedNames} AND {x.Child.NestedValues} = {y.Child.NestedValues}"
        );

        result.Expressions.Should().Equal(
            "#TrackerNamesNames = :p1 AND #TrackerNamesValues = :p2",
            "#Child.#NestedNames = :p3 AND #Child.#NestedValues = :p4"
        );
        result.Values.Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
        {
            [":p1"] = new() { S = "a" },
            [":p2"] = new() { S = "b" },
            [":p3"] = new() { S = "c" },
            [":p4"] = new() { S = "d" }
        });
    }

    [Theory]
    [InlineData(typeof(IgnoredMarshallerOptions), "IgnoredMarshallerOptionsNames")]
    [InlineData(typeof(MarshallerHost), "HostedNames")]
    public void GeneratedTypes_InheritedMemberIsNotMarshalled_KeepNames(Type type, string trackerName) =>
        type.GetNestedTypes().Select(x => x.Name).Should().Contain(["MarshallerOptions", trackerName]);
}

[DynamoDBMarshaller]
public sealed partial class GeneratedIdentifiers
{
    public string? Options { get; set; }
    public string? This { get; set; }
    public string? Event { get; set; }
    public string? Class { get; set; }
    public string? Entity { get; set; }
    public string? DataMember { get; set; }
    public string? AttributeValues { get; set; }
    public string? ___AttributeValueMarshaller___ { get; set; }
    public string? ___AttributeValueUnmarshaller___ { get; set; }
    public string ExceptionHelper { get; set; } = "";
    public string? MarshallHelper { get; set; }
}

[DynamoDBMarshaller]
public sealed partial class TrackerNames
{
    public string? TrackerNamesNames { get; set; }
    public string? TrackerNamesValues { get; set; }
    public Nested? Child { get; set; }

    public sealed class Nested
    {
        public string? NestedNames { get; set; }
        public string? NestedValues { get; set; }
    }
}

[DynamoDbMarshallerOptions(Converters = typeof(Converters))]
[DynamoDBMarshaller]
public sealed partial class DeclaredMarshallerOptions
{
    public string? MarshallerOptions { get; set; }

    public sealed class Converters(string dependency) : AttributeValueConverters
    {
        public string Dependency { get; } = dependency;
    }
}

public class MarshallerOptionsBase
{
    public string? MarshallerOptions { get; set; }
}

[DynamoDBMarshaller]
public sealed partial class InheritedMarshallerOptions : MarshallerOptionsBase;

[DynamoDBMarshaller]
public sealed partial class TakenFallbackName
{
    public string? MarshallerOptions { get; set; }
    public string? GeneratedMarshallerOptions { get; set; }
}

public class IgnoredMarshallerOptionsBase
{
    [DynamoDBIgnore]
    public string? MarshallerOptions { get; set; }

    [DynamoDBIgnore]
    public string? IgnoredMarshallerOptionsNames { get; set; }
}

[DynamoDBMarshaller]
public sealed partial class IgnoredMarshallerOptions : IgnoredMarshallerOptionsBase;

public sealed class Hosted
{
    public string? Name { get; set; }
}

public class MarshallerHostBase
{
    public string? MarshallerOptions { get; set; }
    public string? HostedNames { get; set; }
}

[DynamoDBMarshaller(EntityType = typeof(Hosted))]
public sealed partial class MarshallerHost : MarshallerHostBase;

[DynamoDBMarshaller]
public sealed partial class AttributeValueMarshaller
{
    public AttributeValueUnmarshaller? Child { get; set; }
}

public sealed class AttributeValueUnmarshaller
{
    public string? Name { get; set; }
}
