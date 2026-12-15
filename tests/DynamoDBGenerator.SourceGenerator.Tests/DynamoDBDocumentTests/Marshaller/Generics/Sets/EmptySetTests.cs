using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller.Generics.Sets;

/// <summary>
/// DynamoDB cannot store an empty set. An empty set member is left out of the item, but inside a list or a dictionary
/// a value is required, so it is written as NULL instead. Both read back as an empty set.
/// </summary>
[DynamoDBMarshaller(EntityType = typeof(EntityWithNestedSets))]
public partial class EmptySetTests
{
    private static EntityWithNestedSets Empty() => new()
    {
        Numbers = [],
        OptionalNumbers = [],
        ListOfSets = [[], ["a"]],
        SetsByName = new() { ["empty"] = [], ["one"] = [1] }
    };

    [Fact]
    public void Marshall_EmptySets_LeavesOutMembersAndWritesNullInsideCollections()
    {
        var item = EntityWithNestedSetsMarshaller.Marshall(Empty());

        item.Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
        {
            [nameof(EntityWithNestedSets.ListOfSets)] = new()
            {
                L = [new() { NULL = true }, new() { SS = ["a"] }]
            },
            [nameof(EntityWithNestedSets.SetsByName)] = new()
            {
                M = new() { ["empty"] = new() { NULL = true }, ["one"] = new() { NS = ["1"] } }
            }
        });
    }

    [Fact]
    public void Unmarshall_NullInsideCollections_ShouldBeEmptySets()
    {
        var entity = EntityWithNestedSetsMarshaller.Unmarshall(new Dictionary<string, AttributeValue>
        {
            [nameof(EntityWithNestedSets.ListOfSets)] = new() { L = [new() { NULL = true }] },
            [nameof(EntityWithNestedSets.SetsByName)] = new() { M = new() { ["empty"] = new() { NULL = true } } }
        });

        entity.ListOfSets.Should().ContainSingle().Which.Should().BeEmpty();
        entity.SetsByName.Should().ContainKey("empty").WhoseValue.Should().BeEmpty();
    }

    [Fact]
    public void Marshall_EmptySets_IsEquivalentTo_UnmarshallResult()
    {
        var entity = Empty();

        var result = EntityWithNestedSetsMarshaller.Unmarshall(EntityWithNestedSetsMarshaller.Marshall(entity));

        // Once left out, an empty nullable set cannot be told apart from null, so it reads back as null.
        result.Should().BeEquivalentTo(entity with { OptionalNumbers = null });
    }
}

public record EntityWithNestedSets
{
    public required HashSet<int> Numbers { get; init; }
    public HashSet<int>? OptionalNumbers { get; init; }
    public required List<HashSet<string>> ListOfSets { get; init; }
    public required Dictionary<string, HashSet<int>> SetsByName { get; init; }
}
