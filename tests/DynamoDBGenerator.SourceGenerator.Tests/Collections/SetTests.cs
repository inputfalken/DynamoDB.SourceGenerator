using System.Collections;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Exceptions;
using DynamoDBGenerator.SourceGenerator.Tests.Support;

namespace DynamoDBGenerator.SourceGenerator.Tests.Collections;

[DynamoDBMarshaller(EntityType = typeof(Container<HashSet<string>>), AccessName = "HashSetOfString")]
[DynamoDBMarshaller(EntityType = typeof(Container<SortedSet<string>>), AccessName = "SortedSetOfString")]
[DynamoDBMarshaller(EntityType = typeof(Container<ISet<string>>), AccessName = "ISetOfString")]
[DynamoDBMarshaller(EntityType = typeof(Container<IReadOnlySet<string>>), AccessName = "IReadOnlySetOfString")]
[DynamoDBMarshaller(EntityType = typeof(Container<HashSet<string?>>), AccessName = "HashSetOfNullableString")]
[DynamoDBMarshaller(EntityType = typeof(Container<SortedSet<string?>>), AccessName = "SortedSetOfNullableString")]
[DynamoDBMarshaller(EntityType = typeof(Container<ISet<string?>>), AccessName = "ISetOfNullableString")]
[DynamoDBMarshaller(EntityType = typeof(Container<IReadOnlySet<string?>>), AccessName = "IReadOnlySetOfNullableString")]
[DynamoDBMarshaller(EntityType = typeof(Container<HashSet<int>>), AccessName = "HashSetOfInt")]
[DynamoDBMarshaller(EntityType = typeof(Container<SortedSet<int>>), AccessName = "SortedSetOfInt")]
[DynamoDBMarshaller(EntityType = typeof(Container<ISet<int>>), AccessName = "ISetOfInt")]
[DynamoDBMarshaller(EntityType = typeof(Container<IReadOnlySet<int>>), AccessName = "IReadOnlySetOfInt")]
[DynamoDBMarshaller(EntityType = typeof(Container<HashSet<int?>>), AccessName = "HashSetOfNullableInt")]
[DynamoDBMarshaller(EntityType = typeof(Container<SortedSet<int?>>), AccessName = "SortedSetOfNullableInt")]
[DynamoDBMarshaller(EntityType = typeof(Container<ISet<int?>>), AccessName = "ISetOfNullableInt")]
[DynamoDBMarshaller(EntityType = typeof(Container<IReadOnlySet<int?>>), AccessName = "IReadOnlySetOfNullableInt")]
[DynamoDBMarshaller(EntityType = typeof(Container<HashSet<sbyte>>), AccessName = "HashSetOfSByte")]
[DynamoDBMarshaller(EntityType = typeof(Container<HashSet<byte>>), AccessName = "HashSetOfByte")]
[DynamoDBMarshaller(EntityType = typeof(Container<HashSet<short>>), AccessName = "HashSetOfShort")]
[DynamoDBMarshaller(EntityType = typeof(Container<HashSet<ushort>>), AccessName = "HashSetOfUShort")]
[DynamoDBMarshaller(EntityType = typeof(Container<HashSet<uint>>), AccessName = "HashSetOfUInt")]
[DynamoDBMarshaller(EntityType = typeof(Container<HashSet<long>>), AccessName = "HashSetOfLong")]
[DynamoDBMarshaller(EntityType = typeof(Container<HashSet<ulong>>), AccessName = "HashSetOfULong")]
[DynamoDBMarshaller(EntityType = typeof(Container<HashSet<float>>), AccessName = "HashSetOfFloat")]
[DynamoDBMarshaller(EntityType = typeof(Container<HashSet<double>>), AccessName = "HashSetOfDouble")]
[DynamoDBMarshaller(EntityType = typeof(Container<HashSet<double?>>), AccessName = "HashSetOfNullableDouble")]
[DynamoDBMarshaller(EntityType = typeof(Container<HashSet<decimal>>), AccessName = "HashSetOfDecimal")]
[DynamoDBMarshaller(EntityType = typeof(Container<HashSet<decimal?>>), AccessName = "HashSetOfNullableDecimal")]
[DynamoDBMarshaller(EntityType = typeof(Container<HashSet<int>?>), AccessName = "NullableHashSet")]
[DynamoDBMarshaller(EntityType = typeof(Container<List<HashSet<string>>>), AccessName = "ListOfSets")]
[DynamoDBMarshaller(EntityType = typeof(Container<Dictionary<string, HashSet<int>>>), AccessName = "DictionaryOfSets")]
public sealed partial class SetTests
{
    public static IEnumerable<TheoryDataRow<StoredCase>> Values =>
    [
        ContainerRows.Stored(HashSetOfString, ["b", "", "a"], new() { SS = ["b", "", "a"] }),
        ContainerRows.Stored(SortedSetOfString, ["b", "", "a"], new() { SS = ["", "a", "b"] }),
        ContainerRows.Stored(ISetOfString, new HashSet<string> { "b", "", "a" }, new() { SS = ["b", "", "a"] }),
        ContainerRows.Stored(IReadOnlySetOfString, new HashSet<string> { "b", "", "a" }, new() { SS = ["b", "", "a"] }),

        ContainerRows.Stored(HashSetOfNullableString, ["b", "", "a"], new() { SS = ["b", "", "a"] }),
        ContainerRows.Stored(SortedSetOfNullableString, ["b", "", "a"], new() { SS = ["", "a", "b"] }),
        ContainerRows.Stored(ISetOfNullableString, new HashSet<string?> { "b", "", "a" }, new() { SS = ["b", "", "a"] }),
        ContainerRows.Stored(IReadOnlySetOfNullableString, new HashSet<string?> { "b", "", "a" }, new() { SS = ["b", "", "a"] }),

        ContainerRows.Stored(HashSetOfInt, [2, -10, 1], new() { NS = ["2", "-10", "1"] }),
        ContainerRows.Stored(SortedSetOfInt, [2, -10, 1], new() { NS = ["-10", "1", "2"] }),
        ContainerRows.Stored(ISetOfInt, new HashSet<int> { 2, -10, 1 }, new() { NS = ["2", "-10", "1"] }),
        ContainerRows.Stored(IReadOnlySetOfInt, new HashSet<int> { 2, -10, 1 }, new() { NS = ["2", "-10", "1"] }),

        ContainerRows.Stored(HashSetOfNullableInt, [2, -10, 1], new() { NS = ["2", "-10", "1"] }),
        ContainerRows.Stored(SortedSetOfNullableInt, [2, -10, 1], new() { NS = ["-10", "1", "2"] }),
        ContainerRows.Stored(ISetOfNullableInt, new HashSet<int?> { 2, -10, 1 }, new() { NS = ["2", "-10", "1"] }),
        ContainerRows.Stored(IReadOnlySetOfNullableInt, new HashSet<int?> { 2, -10, 1 }, new() { NS = ["2", "-10", "1"] }),

        ContainerRows.Stored(HashSetOfSByte, [-3], new() { NS = ["-3"] }),
        ContainerRows.Stored(HashSetOfByte, [255], new() { NS = ["255"] }),
        ContainerRows.Stored(HashSetOfShort, [-1], new() { NS = ["-1"] }),
        ContainerRows.Stored(HashSetOfUShort, [65535], new() { NS = ["65535"] }),
        ContainerRows.Stored(HashSetOfUInt, [4294967295], new() { NS = ["4294967295"] }),
        ContainerRows.Stored(HashSetOfLong, [-9223372036854775808], new() { NS = ["-9223372036854775808"] }),
        ContainerRows.Stored(HashSetOfULong, [18446744073709551615], new() { NS = ["18446744073709551615"] }),
        ContainerRows.Stored(HashSetOfFloat, [1.5f], new() { NS = ["1.5"] }),
        ContainerRows.Stored(HashSetOfDouble, [-0.25], new() { NS = ["-0.25"] }),
        ContainerRows.Stored(HashSetOfDecimal, [0.323232932m], new() { NS = ["0.323232932"] }),
        ContainerRows.Stored(HashSetOfNullableDecimal, [0.323232932m], new() { NS = ["0.323232932"] }),

        ContainerRows.Stored(NullableHashSet, [1], new() { NS = ["1"] }),
        ContainerRows.Stored(NullableHashSet, null, null),
        ContainerRows.Stored(ListOfSets, [["b", "a"], ["c"]], new() { L = [new() { SS = ["b", "a"] }, new() { SS = ["c"] }] }),
        ContainerRows.Stored(DictionaryOfSets, new() { ["one"] = [2, 1] }, new() { M = new() { ["one"] = new() { NS = ["2", "1"] } } })
    ];

    [Theory]
    [MemberData(nameof(Values))]
    public void Marshall_Set_WritesStringSetOrNumberSet(StoredCase stored) =>
        stored.Marshall().Should().BeEquivalentTo(stored.Attributes);

    [Theory]
    [MemberData(nameof(Values))]
    public void Unmarshall_StringSetOrNumberSet_ReadsElements(StoredCase stored) =>
        stored.Unmarshall().Should().BeEquivalentTo(stored.Value);

    // DynamoDB cannot store these, but they can still be read.
    public static IEnumerable<TheoryDataRow<StoredCase>> ReadOnlyValues =>
    [
        ContainerRows.Stored(HashSetOfString, [], new() { SS = [] }),
        ContainerRows.Stored(SortedSetOfString, [], new() { SS = [] }),
        ContainerRows.Stored(HashSetOfNullableString, [], new() { SS = [] }),
        ContainerRows.Stored(SortedSetOfNullableString, [], new() { SS = [] }),
        ContainerRows.Stored(HashSetOfInt, [], new() { NS = [] }),
        ContainerRows.Stored(SortedSetOfInt, [], new() { NS = [] }),
        ContainerRows.Stored(HashSetOfNullableInt, [], new() { NS = [] }),
        ContainerRows.Stored(SortedSetOfNullableInt, [], new() { NS = [] }),

        ContainerRows.Stored(HashSetOfNullableString, ["a", null], new() { SS = ["a", null!] }),
        ContainerRows.Stored(SortedSetOfNullableString, [null, "a"], new() { SS = ["a", null!] }),
        ContainerRows.Stored(HashSetOfNullableInt, [1, null], new() { NS = ["1", null!] }),
        ContainerRows.Stored(SortedSetOfNullableInt, [null, 1], new() { NS = ["1", null!] })
    ];

    [Theory]
    [MemberData(nameof(ReadOnlyValues))]
    public void Unmarshall_EmptySetOrNullInNullableSet_ReadsElements(StoredCase stored) =>
        stored.Unmarshall().Should().BeEquivalentTo(stored.Value);

    [Fact]
    public void Unmarshall_SortedSet_ComparesCharacterCodes()
    {
        // The last two are the same letter in every culture, but not the same bytes.
        SortedSetOfString.Unmarshall(new() { ["Element"] = new() { SS = ["\u00E9", "e\u0301", "a", "B", "A"] } }).Element.Should().Equal("A", "B", "a", "e\u0301", "\u00E9");
        SortedSetOfNullableString.Unmarshall(new() { ["Element"] = new() { SS = ["\u00E9", "e\u0301", "a", "B", "A"] } }).Element.Should().Equal("A", "B", "a", "e\u0301", "\u00E9");
    }

    [Fact]
    public void Unmarshall_ISet_ReadsHashSet()
    {
        ISetOfString.Unmarshall(new() { ["Element"] = new() { SS = ["a"] } }).Element.Should().BeOfType<HashSet<string>>();
        ISetOfNullableString.Unmarshall(new() { ["Element"] = new() { SS = ["a"] } }).Element.Should().BeOfType<HashSet<string?>>();
        ISetOfInt.Unmarshall(new() { ["Element"] = new() { NS = ["1"] } }).Element.Should().BeOfType<HashSet<int>>();
        ISetOfNullableInt.Unmarshall(new() { ["Element"] = new() { NS = ["1"] } }).Element.Should().BeOfType<HashSet<int?>>();
    }

    [Fact]
    public void Unmarshall_IReadOnlySet_ReadsHashSet()
    {
        IReadOnlySetOfString.Unmarshall(new() { ["Element"] = new() { SS = ["a"] } }).Element.Should().BeOfType<HashSet<string>>();
        IReadOnlySetOfNullableString.Unmarshall(new() { ["Element"] = new() { SS = ["a"] } }).Element.Should().BeOfType<HashSet<string?>>();
        IReadOnlySetOfInt.Unmarshall(new() { ["Element"] = new() { NS = ["1"] } }).Element.Should().BeOfType<HashSet<int>>();
        IReadOnlySetOfNullableInt.Unmarshall(new() { ["Element"] = new() { NS = ["1"] } }).Element.Should().BeOfType<HashSet<int?>>();
    }

    public static IEnumerable<TheoryDataRow<StoredCase>> SetsWithoutCount =>
    [
        ContainerRows.Stored(IReadOnlySetOfInt, new SetWithoutCount<int>(2, 1), new() { NS = ["2", "1"] }),
        ContainerRows.Stored(IReadOnlySetOfString, new SetWithoutCount<string>("b", "a"), new() { SS = ["b", "a"] })
    ];

    [Theory]
    [MemberData(nameof(SetsWithoutCount))]
    public void Marshall_SetWithoutKnownCount_WritesEveryElement(StoredCase stored) =>
        stored.Marshall().Should().BeEquivalentTo(stored.Attributes);

    [Fact]
    public void Marshall_InheritedSetWithOwnEnumerator_WritesEnumeratedElements() =>
        HashSetOfInt.Marshall(new(new SetWithOwnEnumerator { 1, 2 }))["Element"].NS.Should().Equal("3");

    public static IEnumerable<TheoryDataRow<Action>> EmptySets =>
    [
        ContainerRows.Unwritable(HashSetOfString, []),
        ContainerRows.Unwritable(HashSetOfNullableString, []),
        ContainerRows.Unwritable(HashSetOfInt, []),
        ContainerRows.Unwritable(HashSetOfNullableInt, []),
        ContainerRows.Unwritable(NullableHashSet, []),
        ContainerRows.Unwritable(IReadOnlySetOfInt, new SetWithoutCount<int>()),
        ContainerRows.Unwritable(IReadOnlySetOfNullableInt, new SetWithoutCount<int?>()),
        ContainerRows.Unwritable(IReadOnlySetOfString, new SetWithoutCount<string>()),
        ContainerRows.Unwritable(IReadOnlySetOfNullableString, new SetWithoutCount<string?>())
    ];

    [Theory]
    [MemberData(nameof(EmptySets))]
    public void Marshall_EmptySet_SuggestsNullableMember(Action act) =>
        act.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage("A set cannot be empty, because DynamoDB does not allow it. To store no values, make the data member nullable and set it to null. (Data member 'Element')")
            .Which.MemberName.Should().Be("Element");

    [Fact]
    public void Marshall_EmptySetInList_ReportsPosition()
    {
        var act = () => ListOfSets.Marshall(new([["a"], []]));

        act.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage("A set cannot be empty*")
            .Which.MemberName.Should().Be("Element[1]");
    }

    [Fact]
    public void Marshall_EmptySetInDictionary_ReportsKey()
    {
        var act = () => DictionaryOfSets.Marshall(new(new() { ["one"] = [1], ["empty"] = [] }));

        act.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage("A set cannot be empty*")
            .Which.MemberName.Should().Be("Element[empty]");
    }

    public static IEnumerable<TheoryDataRow<Action>> SetsWithNull =>
    [
        ContainerRows.Unwritable(HashSetOfString, ["a", null!]),
        ContainerRows.Unwritable(HashSetOfNullableString, ["a", null]),
        ContainerRows.Unwritable(HashSetOfNullableInt, [1, null])
    ];

    [Theory]
    [MemberData(nameof(SetsWithNull))]
    public void Marshall_NullInSet_ReportsThatSetsCanNotContainNull(Action act) =>
        act.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage("A set cannot contain null, because DynamoDB does not allow it. (Data member 'Element[UNKNOWN]')")
            .Which.MemberName.Should().Be("Element[UNKNOWN]");

    public static IEnumerable<TheoryDataRow<Action>> SetsWithUnstorableNumber =>
    [
        ContainerRows.Unwritable(HashSetOfDouble, [1, double.NaN]),
        ContainerRows.Unwritable(HashSetOfDouble, [1, 1E+126]),
        ContainerRows.Unwritable(HashSetOfNullableDouble, [1, double.PositiveInfinity]),
        ContainerRows.Unwritable(HashSetOfFloat, [1, float.NegativeInfinity])
    ];

    [Theory]
    [MemberData(nameof(SetsWithUnstorableNumber))]
    public void Marshall_NumberInSetThatCanNotBeStored_ReportsElement(Action act) =>
        act.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage("The number '*' cannot be stored*")
            .Which.MemberName.Should().Be("Element[UNKNOWN]");

    public static IEnumerable<TheoryDataRow<Action>> StoredSetsWithNull =>
    [
        ContainerRows.Unreadable(HashSetOfString, new() { SS = ["a", null!] }),
        ContainerRows.Unreadable(SortedSetOfString, new() { SS = ["a", null!] }),
        ContainerRows.Unreadable(HashSetOfInt, new() { NS = ["1", null!] }),
        ContainerRows.Unreadable(SortedSetOfInt, new() { NS = ["1", null!] })
    ];

    [Theory]
    [MemberData(nameof(StoredSetsWithNull))]
    public void Unmarshall_NullInSetOfRequiredElements_ReportsNullElement(Action act) =>
        act.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage("The value is null or missing, but its type is not nullable. To allow this, make the type nullable. (Data member 'Element[UNKNOWN]')")
            .Which.MemberName.Should().Be("Element[UNKNOWN]");

    public static IEnumerable<TheoryDataRow<Action>> StoredSetsWithUnreadableNumber =>
    [
        ContainerRows.Unreadable(HashSetOfInt, new() { NS = ["1", "x"] }),
        ContainerRows.Unreadable(SortedSetOfInt, new() { NS = ["1", "x"] }),
        ContainerRows.Unreadable(HashSetOfNullableInt, new() { NS = ["1", "x"] }),
        ContainerRows.Unreadable(SortedSetOfNullableInt, new() { NS = ["1", "x"] }),
        ContainerRows.Unreadable(HashSetOfByte, new() { NS = ["1", "256"] }),
        ContainerRows.Unreadable(HashSetOfByte, new() { NS = ["1", "1.5"] }),
        ContainerRows.Unreadable(HashSetOfFloat, new() { NS = ["1", "1E+39"] })
    ];

    [Theory]
    [MemberData(nameof(StoredSetsWithUnreadableNumber))]
    public void Unmarshall_UnreadableNumberInSet_ReportsElement(Action act) =>
        act.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage("The stored value cannot be converted to the type of the data member. Correct the stored value, or add a custom converter that can read it. (Data member 'Element[UNKNOWN]')")
            .Which.MemberName.Should().Be("Element[UNKNOWN]");

    [Fact]
    public void Unmarshall_MissingRequiredSet_ReportsMember()
    {
        var act = () => HashSetOfString.Unmarshall([]);

        act.Should().ThrowExactly<DynamoDBMarshallingException>().Which.MemberName.Should().Be("Element");
    }

    private sealed class SetWithOwnEnumerator : HashSet<int>, IEnumerable<int>
    {
        IEnumerator<int> IEnumerable<int>.GetEnumerator() => Enumerable.Repeat(3, 1).GetEnumerator();
    }

    // Does not implement ICollection<T>, which is where Enumerable.TryGetNonEnumeratedCount finds the count.
    private sealed class SetWithoutCount<T>(params T[] elements) : IReadOnlySet<T>
    {
        private readonly HashSet<T> _elements = [.. elements];

        public int Count => _elements.Count;
        public bool Contains(T item) => _elements.Contains(item);
        public bool IsProperSubsetOf(IEnumerable<T> other) => _elements.IsProperSubsetOf(other);
        public bool IsProperSupersetOf(IEnumerable<T> other) => _elements.IsProperSupersetOf(other);
        public bool IsSubsetOf(IEnumerable<T> other) => _elements.IsSubsetOf(other);
        public bool IsSupersetOf(IEnumerable<T> other) => _elements.IsSupersetOf(other);
        public bool Overlaps(IEnumerable<T> other) => _elements.Overlaps(other);
        public bool SetEquals(IEnumerable<T> other) => _elements.SetEquals(other);
        public IEnumerator<T> GetEnumerator() => _elements.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
