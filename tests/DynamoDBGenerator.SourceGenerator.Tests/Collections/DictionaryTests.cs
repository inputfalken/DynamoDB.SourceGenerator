using System.Collections;
using System.Diagnostics.CodeAnalysis;
using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Exceptions;
using DynamoDBGenerator.SourceGenerator.Tests.Support;

namespace DynamoDBGenerator.SourceGenerator.Tests.Collections;

[DynamoDBMarshaller(EntityType = typeof(Container<Dictionary<string, int>>), AccessName = "Numbers")]
[DynamoDBMarshaller(EntityType = typeof(Container<IDictionary<string, int>>), AccessName = "IDictionary")]
[DynamoDBMarshaller(EntityType = typeof(Container<IReadOnlyDictionary<string, int>>), AccessName = "IReadOnlyDictionary")]
[DynamoDBMarshaller(EntityType = typeof(Container<Dictionary<string, int?>>), AccessName = "NullableNumbers")]
[DynamoDBMarshaller(EntityType = typeof(Container<Dictionary<string, string>>), AccessName = "Texts")]
[DynamoDBMarshaller(EntityType = typeof(Container<Dictionary<string, Person>>), AccessName = "People")]
[DynamoDBMarshaller(EntityType = typeof(Container<Dictionary<string, Person?>>), AccessName = "NullablePeople")]
public sealed partial class DictionaryTests
{
    public static IEnumerable<TheoryDataRow<StoredCase>> Values =>
    [
        ContainerRows.Stored(Numbers, new() { ["two"] = 2, ["one"] = 1 }, new() { M = new() { ["two"] = new() { N = "2" }, ["one"] = new() { N = "1" } } }),
        ContainerRows.Stored(IDictionary, new Dictionary<string, int> { ["two"] = 2, ["one"] = 1 }, new() { M = new() { ["two"] = new() { N = "2" }, ["one"] = new() { N = "1" } } }),
        ContainerRows.Stored(IReadOnlyDictionary, new Dictionary<string, int> { ["two"] = 2, ["one"] = 1 }, new() { M = new() { ["two"] = new() { N = "2" }, ["one"] = new() { N = "1" } } }),
        ContainerRows.Stored(NullableNumbers, new() { ["a"] = null, ["b"] = 1 }, new() { M = new() { ["a"] = new() { NULL = true }, ["b"] = new() { N = "1" } } }),
        ContainerRows.Stored(People, new() { ["first"] = new("John", 40) }, new() { M = new() { ["first"] = new() { M = new() { ["Name"] = new() { S = "John" }, ["Age"] = new() { N = "40" } } } } }),
        ContainerRows.Stored(NullablePeople, new() { ["a"] = null, ["b"] = new("John", 40) }, new() { M = new() { ["a"] = new() { NULL = true }, ["b"] = new() { M = new() { ["Name"] = new() { S = "John" }, ["Age"] = new() { N = "40" } } } } }),
        ContainerRows.Stored(Numbers, [], new() { M = [] })
    ];

    [Theory]
    [MemberData(nameof(Values))]
    public void Marshall_Dictionary_WritesMap(StoredCase stored) =>
        stored.Marshall().Should().BeEquivalentTo(stored.Attributes);

    [Theory]
    [MemberData(nameof(Values))]
    public void Unmarshall_StoredMap_ReadsKeysAndValues(StoredCase stored) =>
        stored.Unmarshall().Should().BeEquivalentTo(stored.Value);

    [Fact]
    public void Unmarshall_DictionaryInterface_ReadsDictionary()
    {
        IDictionary.Unmarshall(new() { ["Element"] = new() { M = [] } }).Element.Should().BeOfType<Dictionary<string, int>>();
        IReadOnlyDictionary.Unmarshall(new() { ["Element"] = new() { M = [] } }).Element.Should().BeOfType<Dictionary<string, int>>();
    }

    [Fact]
    public void Marshall_DictionaryWithoutKnownCount_WritesEveryValue()
    {
        var dictionary = new DictionaryWithoutCount(new() { ["two"] = 2, ["one"] = 1 });

        IReadOnlyDictionary.Marshall(new(dictionary)).Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
        {
            ["Element"] = new() { M = new() { ["two"] = new() { N = "2" }, ["one"] = new() { N = "1" } } }
        });
    }

    [Fact]
    public void Marshall_InheritedDictionaryWithOwnEnumerator_WritesEnumeratedValues() =>
        Numbers.Marshall(new(new DictionaryWithOwnEnumerator { ["a"] = 1 }))["Element"].M.Should().BeEquivalentTo(new Dictionary<string, AttributeValue> { ["b"] = new() { N = "2" } });

    [Fact]
    public void Marshall_NullInDictionaryOfRequiredValues_ReportsKey()
    {
        var act = () => Texts.Marshall(new(new() { ["a"] = "1", ["b"] = null! }));

        act.Should().ThrowExactly<DynamoDBMarshallingException>().Which.MemberName.Should().Be("Element[b]");
    }

    [Fact]
    public void Unmarshall_UnreadableValue_ReportsKey()
    {
        var act = () => Texts.Unmarshall(new() { ["Element"] = new() { M = new() { ["a"] = new() { S = "1" }, ["b"] = new() { N = "2" } } } });

        act.Should().ThrowExactly<DynamoDBMarshallingException>().Which.MemberName.Should().Be("Element[b]");
    }

    public sealed record Person(string Name, int Age);

    private sealed class DictionaryWithOwnEnumerator : Dictionary<string, int>, IEnumerable<KeyValuePair<string, int>>
    {
        IEnumerator<KeyValuePair<string, int>> IEnumerable<KeyValuePair<string, int>>.GetEnumerator() => Enumerable.Repeat(KeyValuePair.Create("b", 2), 1).GetEnumerator();
    }

    // Does not implement ICollection<T>, which is where Enumerable.TryGetNonEnumeratedCount finds the count.
    private sealed class DictionaryWithoutCount(Dictionary<string, int> elements) : IReadOnlyDictionary<string, int>
    {
        public int Count => elements.Count;
        public int this[string key] => elements[key];
        public IEnumerable<string> Keys => elements.Keys;
        public IEnumerable<int> Values => elements.Values;
        public bool ContainsKey(string key) => elements.ContainsKey(key);
        public bool TryGetValue(string key, [MaybeNullWhen(false)] out int value) => elements.TryGetValue(key, out value);
        public IEnumerator<KeyValuePair<string, int>> GetEnumerator() => elements.GetEnumerator();
        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();
    }
}
