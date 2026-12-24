using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.SourceGenerator.Tests.Support;

namespace DynamoDBGenerator.SourceGenerator.Tests.Objects;

[DynamoDBMarshaller(EntityType = typeof(Parent))]
[DynamoDBMarshaller(EntityType = typeof(Animal))]
public sealed partial class NestedObjectTests
{
    public static IEnumerable<TheoryDataRow<StoredCase>> Objects =>
    [
        ObjectRows.Stored(
            ParentMarshaller,
            new() { Id = "1", Child = new() { Id = "2", GrandChild = new() { Id = "3" } } },
            new()
            {
                ["Id"] = new() { S = "1" },
                ["Child"] = new()
                {
                    M = new()
                    {
                        ["Id"] = new() { S = "2" },
                        ["GrandChild"] = new() { M = new() { ["Id"] = new() { S = "3" } } }
                    }
                }
            }
        ),
        ObjectRows.Stored(
            AnimalMarshaller,
            new("1", [new("2", []), new("3", [new("4", [])])]),
            new()
            {
                ["Id"] = new() { S = "1" },
                ["Siblings"] = new()
                {
                    L =
                    [
                        new() { M = new() { ["Id"] = new() { S = "2" }, ["Siblings"] = new() { L = [] } } },
                        new()
                        {
                            M = new()
                            {
                                ["Id"] = new() { S = "3" },
                                ["Siblings"] = new()
                                {
                                    L = [new() { M = new() { ["Id"] = new() { S = "4" }, ["Siblings"] = new() { L = [] } } }]
                                }
                            }
                        }
                    ]
                }
            }
        )
    ];

    [Theory]
    [MemberData(nameof(Objects))]
    public void Marshall_NestedObjects_WritesMaps(StoredCase stored) =>
        stored.Marshall().Should().BeEquivalentTo(stored.Attributes);

    [Theory]
    [MemberData(nameof(Objects))]
    public void Unmarshall_NestedMaps_ReadsObjects(StoredCase stored) =>
        stored.Unmarshall().Should().BeEquivalentTo(stored.Value);

    [Fact]
    public void Marshall_ObjectContainsItself_Throws()
    {
        var siblings = new List<Animal>();
        var animal = new Animal("1", siblings);
        siblings.Add(animal);

        // The assertion library follows the members of the object too, so only the type is checked.
        Assert.Throws<InsufficientExecutionStackException>(() => AnimalMarshaller.Marshall(animal));
    }

    [Fact]
    public void Unmarshall_NullItem_ReportsArgument()
    {
        var act = () => ParentMarshaller.Unmarshall(null!);

        act.Should().ThrowExactly<ArgumentNullException>().WithParameterName("attributes");
    }

    [Fact]
    public void Marshall_NullChild_IsLeftOut() =>
        ParentMarshaller
            .Marshall(new() { Id = "1", Child = null })
            .Should()
            .BeEquivalentTo(new Dictionary<string, AttributeValue> { ["Id"] = new() { S = "1" } });

    [Fact]
    public void Unmarshall_MissingChild_ReturnsNullChild() =>
        ParentMarshaller
            .Unmarshall(new() { ["Id"] = new() { S = "1" } })
            .Should()
            .BeEquivalentTo(new Parent { Id = "1", Child = null });

    [Fact]
    public void Marshall_ChildWithoutValues_WritesEmptyMap() =>
        ParentMarshaller
            .Marshall(new() { Child = new() })
            .Should()
            .BeEquivalentTo(new Dictionary<string, AttributeValue> { ["Child"] = new() { M = [] } });

    [Fact]
    public void Unmarshall_EmptyMapForChild_ReturnsChildWithoutValues() =>
        ParentMarshaller
            .Unmarshall(new() { ["Child"] = new() { M = [] } })
            .Should()
            .BeEquivalentTo(new Parent { Child = new() { Id = null, GrandChild = null } });

    [Fact]
    public void Unmarshall_AttributeWithoutValueForChild_ReturnsNullChild() =>
        ParentMarshaller
            .Unmarshall(new() { ["Id"] = new() { S = "1" }, ["Child"] = new() })
            .Should()
            .BeEquivalentTo(new Parent { Id = "1", Child = null });

    public sealed class Parent
    {
        public string? Id { get; set; }
        public Child? Child { get; set; }
    }

    public sealed class Child
    {
        public string? Id { get; set; }
        public GrandChild? GrandChild { get; set; }
    }

    public sealed class GrandChild
    {
        public string? Id { get; set; }
    }

    public sealed record Animal(string Id, IReadOnlyList<Animal> Siblings);
}
