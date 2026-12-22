using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Exceptions;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller.Generics.Sets;

/// <summary>
/// DynamoDB rejects empty sets, so marshalling one throws wherever it appears. A nullable set holding null is the way
/// to store no values.
/// </summary>
[DynamoDBMarshaller(EntityType = typeof(EntityWithNestedSets))]
public partial class EmptySetTests
{
    private static EntityWithNestedSets NonEmpty() => new()
    {
        Numbers = [1],
        OptionalNumbers = [2],
        ListOfSets = [["a"]],
        SetsByName = new() { ["one"] = [1] }
    };

    [Fact]
    public void Marshall_EmptySetMember_ShouldThrow()
    {
        var act = () => EntityWithNestedSetsMarshaller.Marshall(NonEmpty() with { Numbers = [] });

        act.Should().Throw<DynamoDBMarshallingException>()
            .Which.MemberName.Should().Be(nameof(EntityWithNestedSets.Numbers));
    }

    [Fact]
    public void Marshall_EmptyNullableSetMember_ShouldThrow()
    {
        var act = () => EntityWithNestedSetsMarshaller.Marshall(NonEmpty() with { OptionalNumbers = [] });

        act.Should().Throw<DynamoDBMarshallingException>()
            .Which.MemberName.Should().Be(nameof(EntityWithNestedSets.OptionalNumbers));
    }

    [Fact]
    public void Marshall_NullNullableSetMember_IsLeftOut()
    {
        var item = EntityWithNestedSetsMarshaller.Marshall(NonEmpty() with { OptionalNumbers = null });

        item.Should().NotContainKey(nameof(EntityWithNestedSets.OptionalNumbers));
    }

    [Fact]
    public void Marshall_EmptySetInList_ShouldThrow()
    {
        var act = () => EntityWithNestedSetsMarshaller.Marshall(NonEmpty() with { ListOfSets = [["a"], []] });

        act.Should().Throw<DynamoDBMarshallingException>()
            .Which.MemberName.Should().Be($"{nameof(EntityWithNestedSets.ListOfSets)}[1]");
    }

    [Fact]
    public void Marshall_EmptySetInDictionary_ShouldThrow()
    {
        var act = () => EntityWithNestedSetsMarshaller.Marshall(NonEmpty() with { SetsByName = new() { ["empty"] = [] } });

        act.Should().Throw<DynamoDBMarshallingException>()
            .Which.MemberName.Should().Be($"{nameof(EntityWithNestedSets.SetsByName)}[empty]");
    }
}

public record EntityWithNestedSets
{
    public required HashSet<int> Numbers { get; init; }
    public HashSet<int>? OptionalNumbers { get; init; }
    public required List<HashSet<string>> ListOfSets { get; init; }
    public required Dictionary<string, HashSet<int>> SetsByName { get; init; }
}
