using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Exceptions;
using DynamoDBGenerator.SourceGenerator.Tests.Support;

namespace DynamoDBGenerator.SourceGenerator.Tests.Collections;

[DynamoDBMarshaller(EntityType = typeof(Container<string[]>), AccessName = "Array")]
[DynamoDBMarshaller(EntityType = typeof(Container<List<string>>), AccessName = "List")]
[DynamoDBMarshaller(EntityType = typeof(Container<IList<string>>), AccessName = "IList")]
[DynamoDBMarshaller(EntityType = typeof(Container<ICollection<string>>), AccessName = "ICollection")]
[DynamoDBMarshaller(EntityType = typeof(Container<IReadOnlyList<string>>), AccessName = "IReadOnlyList")]
[DynamoDBMarshaller(EntityType = typeof(Container<IReadOnlyCollection<string>>), AccessName = "IReadOnlyCollection")]
[DynamoDBMarshaller(EntityType = typeof(Container<IEnumerable<string>>), AccessName = "IEnumerable")]
[DynamoDBMarshaller(EntityType = typeof(Container<string?[]>), AccessName = "ArrayOfNullable")]
[DynamoDBMarshaller(EntityType = typeof(Container<List<string?>>), AccessName = "ListOfNullable")]
[DynamoDBMarshaller(EntityType = typeof(Container<IList<string?>>), AccessName = "IListOfNullable")]
[DynamoDBMarshaller(EntityType = typeof(Container<ICollection<string?>>), AccessName = "ICollectionOfNullable")]
[DynamoDBMarshaller(EntityType = typeof(Container<IReadOnlyList<string?>>), AccessName = "IReadOnlyListOfNullable")]
[DynamoDBMarshaller(EntityType = typeof(Container<IReadOnlyCollection<string?>>), AccessName = "IReadOnlyCollectionOfNullable")]
[DynamoDBMarshaller(EntityType = typeof(Container<IEnumerable<string?>>), AccessName = "IEnumerableOfNullable")]
[DynamoDBMarshaller(EntityType = typeof(Container<List<string>?>), AccessName = "NullableList")]
[DynamoDBMarshaller(EntityType = typeof(Container<List<double>>), AccessName = "ListOfDouble")]
[DynamoDBMarshaller(EntityType = typeof(Container<MutableElement[]>), AccessName = "ArrayOfObject")]
[DynamoDBMarshaller(EntityType = typeof(Container<IEnumerable<MutableElement>>), AccessName = "IEnumerableOfObject")]
[DynamoDBMarshaller(EntityType = typeof(OptionalCollections))]
public sealed partial class CollectionTests
{
    public static IEnumerable<TheoryDataRow<StoredCase>> Values =>
    [
        ContainerRows.Stored(Array, ["b", "", "a"], new() { L = [new() { S = "b" }, new() { S = "" }, new() { S = "a" }] }),
        ContainerRows.Stored(List, ["b", "", "a"], new() { L = [new() { S = "b" }, new() { S = "" }, new() { S = "a" }] }),
        ContainerRows.Stored(IList, ["b", "", "a"], new() { L = [new() { S = "b" }, new() { S = "" }, new() { S = "a" }] }),
        ContainerRows.Stored(ICollection, ["b", "", "a"], new() { L = [new() { S = "b" }, new() { S = "" }, new() { S = "a" }] }),
        ContainerRows.Stored(IReadOnlyList, ["b", "", "a"], new() { L = [new() { S = "b" }, new() { S = "" }, new() { S = "a" }] }),
        ContainerRows.Stored(IReadOnlyCollection, ["b", "", "a"], new() { L = [new() { S = "b" }, new() { S = "" }, new() { S = "a" }] }),
        ContainerRows.Stored(IEnumerable, ["b", "", "a"], new() { L = [new() { S = "b" }, new() { S = "" }, new() { S = "a" }] }),

        ContainerRows.Stored(ArrayOfNullable, ["b", null, "a"], new() { L = [new() { S = "b" }, new() { NULL = true }, new() { S = "a" }] }),
        ContainerRows.Stored(ListOfNullable, ["b", null, "a"], new() { L = [new() { S = "b" }, new() { NULL = true }, new() { S = "a" }] }),
        ContainerRows.Stored(IListOfNullable, ["b", null, "a"], new() { L = [new() { S = "b" }, new() { NULL = true }, new() { S = "a" }] }),
        ContainerRows.Stored(ICollectionOfNullable, ["b", null, "a"], new() { L = [new() { S = "b" }, new() { NULL = true }, new() { S = "a" }] }),
        ContainerRows.Stored(IReadOnlyListOfNullable, ["b", null, "a"], new() { L = [new() { S = "b" }, new() { NULL = true }, new() { S = "a" }] }),
        ContainerRows.Stored(IReadOnlyCollectionOfNullable, ["b", null, "a"], new() { L = [new() { S = "b" }, new() { NULL = true }, new() { S = "a" }] }),
        ContainerRows.Stored(IEnumerableOfNullable, ["b", null, "a"], new() { L = [new() { S = "b" }, new() { NULL = true }, new() { S = "a" }] }),

        ContainerRows.Stored(Array, [], new() { L = [] }),
        ContainerRows.Stored(List, [], new() { L = [] }),
        ContainerRows.Stored(IList, [], new() { L = [] }),
        ContainerRows.Stored(ICollection, [], new() { L = [] }),
        ContainerRows.Stored(IReadOnlyList, [], new() { L = [] }),
        ContainerRows.Stored(IReadOnlyCollection, [], new() { L = [] }),
        ContainerRows.Stored(IEnumerable, [], new() { L = [] }),

        ContainerRows.Stored(NullableList, ["b", "a"], new() { L = [new() { S = "b" }, new() { S = "a" }] })
    ];

    [Theory]
    [MemberData(nameof(Values))]
    public void Marshall_Collection_WritesListInOrder(StoredCase stored) =>
        stored.Marshall().Should().BeEquivalentTo(stored.Attributes);

    [Theory]
    [MemberData(nameof(Values))]
    public void Unmarshall_StoredList_ReadsElementsInOrder(StoredCase stored) =>
        stored.Unmarshall().Should().BeEquivalentTo(stored.Value);

    [Fact]
    public void Marshall_SequenceThatCanOnlyBeReadOnce_WritesElementsInOrder() =>
        IEnumerable.Marshall(new(ReadOnce("b", "c", "a"))).Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
        {
            ["Element"] = new() { L = [new() { S = "b" }, new() { S = "c" }, new() { S = "a" }] }
        });

    [Fact]
    public void Unmarshall_MutableInterface_ReadsList()
    {
        IList.Unmarshall(StoredTexts()).Element.Should().BeOfType<List<string>>();
        ICollection.Unmarshall(StoredTexts()).Element.Should().BeOfType<List<string>>();
    }

    [Fact]
    public void Unmarshall_ReadOnlyInterface_ReadsArray()
    {
        IReadOnlyList.Unmarshall(StoredTexts()).Element.Should().BeOfType<string[]>();
        IReadOnlyCollection.Unmarshall(StoredTexts()).Element.Should().BeOfType<string[]>();
        IEnumerable.Unmarshall(StoredTexts()).Element.Should().BeOfType<string[]>();
    }

    [Fact]
    public void Unmarshall_IEnumerable_KeepsChangesToElements()
    {
        var elements = IEnumerableOfObject.Unmarshall(new() { ["Element"] = new() { L = [new() { M = new() { ["Name"] = new() { S = "a" } } }] } }).Element;

        elements.First().Name = "changed";

        elements.First().Name.Should().Be("changed");
    }

    [Fact]
    public void Marshall_NumberInListThatCanNotBeStored_ReportsPosition()
    {
        var act = () => ListOfDouble.Marshall(new([1, double.NaN]));

        act.Should().ThrowExactly<DynamoDBMarshallingException>().Which.MemberName.Should().Be("Element[1]");
    }

    public static IEnumerable<TheoryDataRow<Action>> UnreadableElements =>
    [
        ContainerRows.Unreadable(Array, new() { L = [new() { S = "a" }, new() { N = "1" }] }),
        ContainerRows.Unreadable(List, new() { L = [new() { S = "a" }, new() { N = "1" }] }),
        ContainerRows.Unreadable(IEnumerable, new() { L = [new() { S = "a" }, new() { N = "1" }] })
    ];

    [Theory]
    [MemberData(nameof(UnreadableElements))]
    public void Unmarshall_UnreadableElement_ReportsPosition(Action act) =>
        act.Should().ThrowExactly<DynamoDBMarshallingException>().Which.MemberName.Should().Be("Element[1]");

    public static IEnumerable<TheoryDataRow<Action>> NullElements =>
    [
        ContainerRows.Unwritable(Array, ["a", null!]),
        ContainerRows.Unwritable(List, ["a", null!]),
        ContainerRows.Unwritable(IReadOnlyList, ["a", null!]),
        ContainerRows.Unwritable(IEnumerable, ReadOnce("a", null!))
    ];

    [Theory]
    [MemberData(nameof(NullElements))]
    public void Marshall_NullInCollectionOfRequiredElements_ReportsPosition(Action act) =>
        act.Should().ThrowExactly<DynamoDBMarshallingException>().Which.MemberName.Should().Be("Element[1]");

    [Fact]
    public void Marshall_ArrayOfDerivedType_WritesElements() =>
        ArrayOfObject.Marshall(new(new DerivedElement[] { new() { Name = "a" } }))["Element"].L
            .Should().ContainSingle().Which.M["Name"].S.Should().Be("a");

    [Fact]
    public void Marshall_NullElements_WritesSeparateValues()
    {
        var elements = ListOfNullable.Marshall(new([null, null]))["Element"].L;

        elements[0].Should().NotBeSameAs(elements[1]);
    }

    [Fact]
    public void Unmarshall_MissingRequiredCollection_ReportsMember()
    {
        var act = () => List.Unmarshall([]);

        act.Should().ThrowExactly<DynamoDBMarshallingException>().Which.MemberName.Should().Be("Element");
    }

    public static IEnumerable<TheoryDataRow<Action>> StoredSets =>
    [
        ContainerRows.Unreadable(NullableList, new() { SS = ["a"] }),
        ContainerRows.Unreadable(NullableList, new() { NS = ["1"] }),
        ContainerRows.Unreadable(NullableList, new() { BS = [new MemoryStream([1])] })
    ];

    [Theory]
    [MemberData(nameof(StoredSets))]
    public void Unmarshall_SetInNullableList_ReportsUnreadableValue(Action act) =>
        act.Should().ThrowExactly<DynamoDBMarshallingException>().WithMessage(
            "The stored value can not be converted to the type of the data member. Correct the stored value, or add a custom converter that can read it. (Data member 'Element')");

    [Fact]
    public void Marshall_NullCollections_LeavesThemOut() =>
        OptionalCollectionsMarshaller.Marshall(new()).Should().BeEmpty();

    [Fact]
    public void Unmarshall_MissingOptionalCollections_ReadsNull() =>
        OptionalCollectionsMarshaller.Unmarshall([]).Should().Be(new OptionalCollections());

    private static Dictionary<string, AttributeValue> StoredTexts() =>
        new() { ["Element"] = new() { L = [new() { S = "a" }, new() { S = "b" }] } };

    private static IEnumerable<string> ReadOnce(params string[] elements)
    {
        var remaining = new Queue<string>(elements);
        return Dequeue();

        IEnumerable<string> Dequeue()
        {
            while (remaining.TryDequeue(out var element))
                yield return element;
        }
    }

    public class MutableElement
    {
        public string? Name { get; set; }
    }

    public sealed class DerivedElement : MutableElement;

    public sealed record OptionalCollections
    {
        public string[]? Array { get; init; }
        public List<string>? List { get; init; }
        public IList<string>? IList { get; init; }
        public ICollection<string>? ICollection { get; init; }
        public IReadOnlyList<string>? IReadOnlyList { get; init; }
        public IReadOnlyCollection<string>? IReadOnlyCollection { get; init; }
        public IEnumerable<string>? IEnumerable { get; init; }
        public HashSet<string>? HashSet { get; init; }
        public SortedSet<int>? SortedSet { get; init; }
        public ISet<string?>? ISet { get; init; }
        public IReadOnlySet<int?>? IReadOnlySet { get; init; }
        public Dictionary<string, int>? Dictionary { get; init; }
        public IDictionary<string, int>? IDictionary { get; init; }
        public IReadOnlyDictionary<string, int>? IReadOnlyDictionary { get; init; }
        public ILookup<string, int>? ILookup { get; init; }
    }
}
