using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Extensions;
using DynamoDBGenerator.SourceGenerator.Tests.Support;

namespace DynamoDBGenerator.SourceGenerator.Tests.Objects;

[DynamoDBMarshaller(EntityType = typeof(NameInConstructor))]
[DynamoDBMarshaller(EntityType = typeof(NamedKeys))]
[DynamoDBMarshaller(EntityType = typeof(NameInArgument))]
[DynamoDBMarshaller(EntityType = typeof(NameInOtherAttributes))]
[DynamoDBMarshaller(EntityType = typeof(SeveralNames))]
[DynamoDBMarshaller(EntityType = typeof(OtherCharacters))]
[DynamoDBMarshaller(EntityType = typeof(NullableWithOtherCharacters))]
[DynamoDBMarshaller(EntityType = typeof(LikePlaceholders))]
[DynamoDBMarshaller(EntityType = typeof(LongNames))]
[DynamoDBMarshaller(EntityType = typeof(BlankName))]
public sealed partial class AttributeNameTests
{
    public static IEnumerable<TheoryDataRow<StoredCase>> Names =>
    [
        ObjectRows.Stored(
            NameInConstructorMarshaller,
            new("1", "2", "3", "4", "5"),
            new()
            {
                ["Plain"] = new() { S = "1" },
                ["Property"] = new() { S = "2" },
                ["name"] = new() { S = "3" },
                ["HashKey"] = new() { S = "4" },
                ["RangeKey"] = new() { S = "5" }
            }
        ),
        ObjectRows.Stored(
            NamedKeysMarshaller,
            new("1", "2"),
            new() { ["PK"] = new() { S = "1" }, ["SK"] = new() { S = "2" } }
        ),
        ObjectRows.Stored(
            NameInArgumentMarshaller,
            new("1", "2", "3", "4", "5", "6", 7),
            new()
            {
                ["PK"] = new() { S = "1" },
                ["SK"] = new() { S = "2" },
                ["name"] = new() { S = "3" },
                ["GSI1PK"] = new() { S = "4" },
                ["GSI1SK"] = new() { S = "5" },
                ["LSI1SK"] = new() { S = "6" },
                ["revision"] = new() { N = "7" }
            }
        ),
        ObjectRows.Stored(
            NameInOtherAttributesMarshaller,
            new(1, 2, new(2026, 12, 23, 1, 2, 3), new(2026, 12, 24, 1, 2, 3)),
            new()
            {
                ["revision"] = new() { N = "1" },
                ["views"] = new() { N = "2" },
                ["changed"] = new() { S = "2026-12-23T01:02:03.0000000" },
                ["created"] = new() { S = "2026-12-24T01:02:03.0000000" }
            }
        ),
        // The constructor name of a key or property attribute goes before all others.
        ObjectRows.Stored(
            SeveralNamesMarshaller,
            new("1", "2", "3"),
            new()
            {
                ["PK"] = new() { S = "1" },
                ["SK"] = new() { S = "2" },
                ["name"] = new() { S = "3" }
            }
        ),
        ObjectRows.Stored(
            OtherCharactersMarshaller,
            new("1", "2", "3", new("4")),
            new()
            {
                ["p-k"] = new() { S = "1" },
                [@"a\b""{c}"] = new() { S = "2" },
                ["a_b"] = new() { S = "3" },
                ["Ålder"] = new() { M = new() { ["x.y"] = new() { S = "4" } } }
            }
        ),
        ObjectRows.Stored(
            NullableWithOtherCharactersMarshaller,
            new("1"),
            new() { [@"a\b""{c}"] = new() { S = "1" } }
        )
    ];

    [Theory]
    [MemberData(nameof(Names))]
    public void Marshall_NameInAttribute_WritesName(StoredCase stored) =>
        stored.Marshall().Should().BeEquivalentTo(stored.Attributes);

    [Theory]
    [MemberData(nameof(Names))]
    public void Unmarshall_NameInAttribute_ReadsName(StoredCase stored) =>
        stored.Unmarshall().Should().BeEquivalentTo(stored.Value);

    [Fact]
    public void PartitionKey_NameWithOtherCharacters_UsesName() =>
        OtherCharactersMarshaller.PrimaryKeyMarshaller
            .PartitionKey("1")
            .Should()
            .BeEquivalentTo(new Dictionary<string, AttributeValue> { ["p-k"] = new() { S = "1" } });

    [Fact]
    public void ToAttributeExpression_OtherCharacters_EscapesThoseNotAllowedInPlaceholders()
    {
        var result = OtherCharactersMarshaller.ToAttributeExpression(
            new("1", "2", "3", new("4")),
            (x, y) => $"{x.HashKey} = {y.HashKey} AND {x.Escaped} = {y.Escaped} AND {x.Plain} = {y.Plain} AND {x.Child.Value} = {y.Child.Value}"
        );

        result.Expressions.Should().Equal("#p_002D_k = :p1 AND #a_005C_b_0022__007B_c_007D_ = :p2 AND #a_b = :p3 AND #_00C5_lder.#x_002E_y = :p4");
        result.Names.Should().BeEquivalentTo(new Dictionary<string, string>
        {
            ["#p_002D_k"] = "p-k",
            ["#a_005C_b_0022__007B_c_007D_"] = @"a\b""{c}",
            ["#a_b"] = "a_b",
            ["#_00C5_lder"] = "Ålder",
            ["#x_002E_y"] = "x.y"
        });
    }

    [Fact]
    public void ToAttributeExpression_NamesThatLookLikePlaceholders_UsesDifferentPlaceholders()
    {
        var result = LikePlaceholdersMarshaller.ToAttributeExpression(
            new("1", "2", "3", "4"),
            (x, _) => $"{x.Dash} {x.Escaped} {x.EscapedTwice} {x.Year}"
        );

        result.Expressions.Should().Equal("#a_002D_b #a_005F_002D_b #a_005F_005F_005F_002D_b #year_2024");
        result.Names.Should().BeEquivalentTo(new Dictionary<string, string>
        {
            ["#a_002D_b"] = "a-b",
            ["#a_005F_002D_b"] = "a_002D_b",
            ["#a_005F_005F_005F_002D_b"] = "a_005F_002D_b",
            ["#year_2024"] = "year_2024"
        });
    }

    [Fact]
    public void ToAttributeExpression_LongNames_UsesDifferentPlaceholdersWithinLimit()
    {
        var result = LongNamesMarshaller.ToAttributeExpression(new("1", "2"), (x, _) => $"{x.First} {x.Second}");

        result.Names.Values.Should().Equal(LongNames.FirstName, LongNames.SecondName);
        result.Names.Keys.Should().OnlyContain(x => x.Length <= 255).And.Equal(result.Expressions[0].Split(' '));
    }

    [Fact]
    public void Marshall_BlankAttributeName_UsesMemberName() =>
        BlankNameMarshaller.Marshall(new() { A = 1 }).Should().BeEquivalentTo(new Dictionary<string, AttributeValue> { ["A"] = new() { N = "1" } });

    public sealed record NameInConstructor(
        string Plain,
        [property: DynamoDBProperty] string Property,
        [property: DynamoDBProperty("name")] string NamedProperty,
        [property: DynamoDBHashKey] string HashKey,
        [property: DynamoDBRangeKey] string RangeKey
    );

    public sealed record NamedKeys(
        [property: DynamoDBHashKey("PK")] string HashKey,
        [property: DynamoDBRangeKey("SK")] string RangeKey
    );

    public sealed record NameInArgument(
        [property: DynamoDBHashKey(AttributeName = "PK")] string HashKey,
        [property: DynamoDBRangeKey(AttributeName = "SK")] string RangeKey,
        [property: DynamoDBProperty(AttributeName = "name")] string Property,
        [property: DynamoDBGlobalSecondaryIndexHashKey("GSI1", AttributeName = "GSI1PK")] string GsiHashKey,
        [property: DynamoDBGlobalSecondaryIndexRangeKey("GSI1", AttributeName = "GSI1SK")] string GsiRangeKey,
        [property: DynamoDBLocalSecondaryIndexRangeKey("LSI1", AttributeName = "LSI1SK")] string LsiRangeKey,
        [property: DynamoDBVersion(AttributeName = "revision")] int? Version
    );

    public sealed record NameInOtherAttributes(
        [property: DynamoDBVersion("revision")] int? Version,
        [property: DynamoDBAtomicCounter("views", 1, 0)] long? Counter,
        [property: DynamoDBAutoGeneratedTimestamp("changed")] DateTime? Timestamp,
        [property: DynamoDbUpdateBehavior("created", UpdateBehavior.IfNotExists)] DateTime? Created
    );

    public sealed record SeveralNames(
        [property: DynamoDBHashKey("PK"), DynamoDBProperty("unused")] string HashKey,
        [property: DynamoDBGlobalSecondaryIndexHashKey("GSI1", AttributeName = "unused"), DynamoDBRangeKey("SK")] string RangeKey,
        [property: DynamoDBProperty("name", AttributeName = "unused")] string Property
    );

    public sealed record OtherCharacters(
        [property: DynamoDBHashKey("p-k")] string HashKey,
        [property: DynamoDBProperty(@"a\b""{c}")] string Escaped,
        [property: DynamoDBProperty("a_b")] string Plain,
        [property: DynamoDBProperty("Ålder")] NestedName Child
    );

    public sealed record NullableWithOtherCharacters([property: DynamoDBProperty(@"a\b""{c}")] string? Escaped);

    public sealed record NestedName([property: DynamoDBProperty("x.y")] string Value);

    public sealed record LikePlaceholders(
        [property: DynamoDBProperty("a-b")] string Dash,
        [property: DynamoDBProperty("a_002D_b")] string Escaped,
        [property: DynamoDBProperty("a_005F_002D_b")] string EscapedTwice,
        [property: DynamoDBProperty("year_2024")] string Year
    );

    public sealed record LongNames(
        [property: DynamoDBProperty(LongNames.FirstName)] string First,
        [property: DynamoDBProperty(LongNames.SecondName)] string Second
    )
    {
        public const string FirstName = "åååååååååååååååååååååååååååååååååååååååååååååååååå1";
        public const string SecondName = "åååååååååååååååååååååååååååååååååååååååååååååååååå2";
    }

    public sealed class BlankName
    {
        [DynamoDBProperty(AttributeName = " ")]
        public int A { get; set; }
    }
}
