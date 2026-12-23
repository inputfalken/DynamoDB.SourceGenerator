using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Exceptions;
using DynamoDBGenerator.SourceGenerator.Tests.Support;

namespace DynamoDBGenerator.SourceGenerator.Tests.Collections;

[DynamoDBMarshaller(EntityType = typeof(Container<KeyValuePair<string, int>>), AccessName = "Pair")]
[DynamoDBMarshaller(EntityType = typeof(Container<KeyValuePair<string?, int?>>), AccessName = "PairOfNullable")]
[DynamoDBMarshaller(EntityType = typeof(Container<IReadOnlyList<KeyValuePair<string, int>>>), AccessName = "Pairs")]
public sealed partial class KeyValuePairTests
{
    public static IEnumerable<TheoryDataRow<StoredCase>> Values =>
    [
        ContainerRows.Stored(Pair, new("a", 1), new() { M = new() { ["Key"] = new() { S = "a" }, ["Value"] = new() { N = "1" } } }),
        ContainerRows.Stored(PairOfNullable, new("a", 1), new() { M = new() { ["Key"] = new() { S = "a" }, ["Value"] = new() { N = "1" } } }),
        ContainerRows.Stored(PairOfNullable, new(null, 1), new() { M = new() { ["Value"] = new() { N = "1" } } }),
        ContainerRows.Stored(PairOfNullable, new("a", null), new() { M = new() { ["Key"] = new() { S = "a" } } }),
        ContainerRows.Stored(
            Pairs,
            [new("b", 1), new("a", 2)],
            new()
            {
                L =
                [
                    new() { M = new() { ["Key"] = new() { S = "b" }, ["Value"] = new() { N = "1" } } },
                    new() { M = new() { ["Key"] = new() { S = "a" }, ["Value"] = new() { N = "2" } } }
                ]
            })
    ];

    [Theory]
    [MemberData(nameof(Values))]
    public void Marshall_KeyValuePair_WritesKeyAndValueThatAreNotNull(StoredCase stored) =>
        stored.Marshall().Should().BeEquivalentTo(stored.Attributes);

    [Theory]
    [MemberData(nameof(Values))]
    public void Unmarshall_StoredKeyAndValue_ReadsKeyValuePair(StoredCase stored) =>
        stored.Unmarshall().Should().BeEquivalentTo(stored.Value);

    [Fact]
    public void Unmarshall_MissingRequiredKey_ReportsKey()
    {
        var act = () => Pair.Unmarshall(new() { ["Element"] = new() { M = new() { ["Value"] = new() { N = "1" } } } });

        act.Should().ThrowExactly<DynamoDBMarshallingException>().Which.MemberName.Should().Be("Key");
    }

    [Fact]
    public void Unmarshall_MissingRequiredValue_ReportsValue()
    {
        var act = () => Pair.Unmarshall(new() { ["Element"] = new() { M = new() { ["Key"] = new() { S = "a" } } } });

        act.Should().ThrowExactly<DynamoDBMarshallingException>().Which.MemberName.Should().Be("Value");
    }
}
