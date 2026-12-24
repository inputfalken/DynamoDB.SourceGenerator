using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Exceptions;
using DynamoDBGenerator.SourceGenerator.Tests.Support;

namespace DynamoDBGenerator.SourceGenerator.Tests.Collections;

[DynamoDBMarshaller(EntityType = typeof(Container<ILookup<string, int>>), AccessName = "Numbers")]
[DynamoDBMarshaller(EntityType = typeof(Container<ILookup<string, string>>), AccessName = "Texts")]
[DynamoDBMarshaller(EntityType = typeof(Container<ILookup<string, string?>>), AccessName = "NullableTexts")]
[DynamoDBMarshaller(EntityType = typeof(Container<ILookup<string, List<string>>>), AccessName = "Lists")]
[DynamoDBMarshaller(EntityType = typeof(Container<ILookup<string, Person>>), AccessName = "People")]
public sealed partial class LookupTests
{
    public static IEnumerable<TheoryDataRow<StoredCase>> Values =>
    [
        ContainerRows.Stored(
            Numbers,
            Lookup(("first", 2), ("second", 3), ("first", 1)),
            new() { M = new() { ["first"] = new() { L = [new() { N = "2" }, new() { N = "1" }] }, ["second"] = new() { L = [new() { N = "3" }] } } }),
        ContainerRows.Stored(
            NullableTexts,
            Lookup(("a", "q"), ("a", (string?)null)),
            new() { M = new() { ["a"] = new() { L = [new() { S = "q" }, new() { NULL = true }] } } }),
        ContainerRows.Stored(
            People,
            Lookup(("a", new Person("John", 40)), ("a", new Person("Ann", 30))),
            new()
            {
                M = new()
                {
                    ["a"] = new()
                    {
                        L =
                        [
                            new() { M = new() { ["Name"] = new() { S = "John" }, ["Age"] = new() { N = "40" } } },
                            new() { M = new() { ["Name"] = new() { S = "Ann" }, ["Age"] = new() { N = "30" } } }
                        ]
                    }
                }
            }),
        ContainerRows.Stored(Numbers, Lookup<int>(), new() { M = [] })
    ];

    [Theory]
    [MemberData(nameof(Values))]
    public void Marshall_Lookup_WritesListPerKey(StoredCase stored) =>
        stored.Marshall().Should().BeEquivalentTo(stored.Attributes);

    [Theory]
    [MemberData(nameof(Values))]
    public void Unmarshall_ListPerKey_ReadsElementsInOrder(StoredCase stored) =>
        stored.Unmarshall().Should().BeEquivalentTo(stored.Value);

    // BeEquivalentTo compares the elements of the groups but not their keys.
    [Fact]
    public void Unmarshall_ListPerKey_ReadsKeys()
    {
        var lookup = Numbers.Unmarshall(new()
        {
            ["Element"] = new() { M = new() { ["first"] = new() { L = [new() { N = "2" }, new() { N = "1" }] }, ["second"] = new() { L = [new() { N = "3" }] } } }
        }).Element;

        lookup.ToDictionary(x => x.Key, x => x.ToArray()).Should().BeEquivalentTo(new Dictionary<string, int[]>
        {
            ["first"] = [2, 1],
            ["second"] = [3]
        });
    }

    [Fact]
    public void Marshall_NullInGroupOfRequiredElements_ReportsKeyAndPosition()
    {
        var act = () => Texts.Marshall(new(Lookup(("a", "x"), ("a", null!))));

        act.Should().ThrowExactly<DynamoDBMarshallingException>().Which.MemberName.Should().Be("Element[a][1]");
    }

    [Fact]
    public void Marshall_NullKey_ReportsMember()
    {
        var act = () => Numbers.Marshall(new(Lookup((null!, 1))));

        act.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage("A key can not be null, because it is the name of an attribute. (Data member 'Element')")
            .Which.MemberName.Should().Be("Element");
    }

    [Fact]
    public void Marshall_NullInListInGroup_ReportsEveryPosition()
    {
        var act = () => Lists.Marshall(new(Lookup<List<string>>(("a", []), ("a", ["x", null!]))));

        act.Should().ThrowExactly<DynamoDBMarshallingException>().Which.MemberName.Should().Be("Element[a][1][1]");
    }

    [Fact]
    public void Unmarshall_UnreadableElementInGroup_ReportsKeyAndPosition()
    {
        var act = () => Texts.Unmarshall(new() { ["Element"] = new() { M = new() { ["a"] = new() { L = [new() { S = "x" }, new() { N = "1" }] } } } });

        act.Should().ThrowExactly<DynamoDBMarshallingException>().Which.MemberName.Should().Be("Element[a][1]");
    }

    [Fact]
    public void Unmarshall_UnreadableElementInListInGroup_ReportsEveryPosition()
    {
        var act = () => Lists.Unmarshall(new()
        {
            ["Element"] = new() { M = new() { ["a"] = new() { L = [new() { L = [] }, new() { L = [new() { S = "x" }, new() { N = "1" }] }] } } }
        });

        act.Should().ThrowExactly<DynamoDBMarshallingException>().Which.MemberName.Should().Be("Element[a][1][1]");
    }

    [Fact]
    public void Unmarshall_GroupStoredAsNull_ReportsNullGroup()
    {
        var act = () => Texts.Unmarshall(new() { ["Element"] = new() { M = new() { ["a"] = new() { NULL = true } } } });

        act.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage("The value is null or missing, but the data member is not nullable. To allow this, make the data member nullable. (Data member 'Element[a]')")
            .Which.MemberName.Should().Be("Element[a]");
    }

    [Fact]
    public void Unmarshall_GroupWithoutAttributeValue_ReportsGroup()
    {
        var act = () => Texts.Unmarshall(new() { ["Element"] = new() { M = new() { ["a"] = null! } } });

        act.Should().ThrowExactly<DynamoDBMarshallingException>().Which.MemberName.Should().Be("Element[a]");
    }

    [Fact]
    public void Unmarshall_GroupStoredAsText_ReportsUnreadableGroup()
    {
        var act = () => Texts.Unmarshall(new() { ["Element"] = new() { M = new() { ["a"] = new() { S = "x" } } } });

        act.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage("The stored value can not be converted to the type of the data member. Correct the stored value, or add a custom converter that can read it. (Data member 'Element[a]')")
            .Which.MemberName.Should().Be("Element[a]");
    }

    private static ILookup<string, T> Lookup<T>(params (string Key, T Element)[] elements) =>
        elements.ToLookup(x => x.Key, x => x.Element);

    public sealed record Person(string Name, int Age);
}
