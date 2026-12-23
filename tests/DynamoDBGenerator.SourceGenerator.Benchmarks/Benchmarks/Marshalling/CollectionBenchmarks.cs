using Amazon.DynamoDBv2.Model;
using BenchmarkDotNet.Attributes;
using DynamoDBGenerator.Attributes;

namespace DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling;

[DynamoDBMarshaller(EntityType = typeof(Container<Dictionary<string, int>>), AccessName = "DictionaryMarshaller")]
[DynamoDBMarshaller(EntityType = typeof(Container<HashSet<string>>), AccessName = "StringHashSetMarshaller")]
[DynamoDBMarshaller(EntityType = typeof(Container<List<string>>), AccessName = "ListMarshaller")]
[DynamoDBMarshaller(EntityType = typeof(Container<IReadOnlyList<string>>), AccessName = "ReadOnlyListMarshaller")]
[DynamoDBMarshaller(EntityType = typeof(Container<HashSet<int>>), AccessName = "IntHashSetMarshaller")]
[DynamoDBMarshaller(EntityType = typeof(Container<List<KeyValuePair<string, int>>>), AccessName = "KeyValuePairListMarshaller")]
public partial class CollectionBenchmarks
{
    private const string First = "Value8f6c1f0e-3b0c-4a59-9a43-5f6d2c1b7e90";
    private const string Second = "Value1d2b7a64-90f1-4c3e-8b75-c2a9e4f60d18";
    private const string Third = "Valuee57c03b9-6a8d-4f12-b1e6-07d94a3c5f2b";

    private readonly Container<Dictionary<string, int>> _dictionary = new(new() { [First] = 12, [Second] = 123, [Third] = 234 });
    private readonly Container<HashSet<string>> _stringHashSet = new([First, Second, Third]);
    private readonly Container<List<string>> _stringList = new([First, Second, Third]);
    private readonly Container<IReadOnlyList<string>> _stringReadOnlyList = new([First, Second, Third]);
    private readonly Container<HashSet<int>> _intHashSet = new([12, 123, 234]);
    private readonly Container<List<KeyValuePair<string, int>>> _keyValuePairList = new([new(First, 12), new(Second, 123), new(Third, 234)]);

    private readonly Dictionary<string, AttributeValue> _dictionaryItem;
    private readonly Dictionary<string, AttributeValue> _stringHashSetItem;
    private readonly Dictionary<string, AttributeValue> _stringListItem;
    private readonly Dictionary<string, AttributeValue> _stringReadOnlyListItem;
    private readonly Dictionary<string, AttributeValue> _intHashSetItem;
    private readonly Dictionary<string, AttributeValue> _keyValuePairListItem;

    public CollectionBenchmarks()
    {
        _dictionaryItem = Marshall_Dictionary();
        _stringHashSetItem = Marshall_StringHashSet();
        _stringListItem = Marshall_StringList();
        _stringReadOnlyListItem = Marshall_StringReadOnlyList();
        _intHashSetItem = Marshall_IntHashSet();
        _keyValuePairListItem = Marshall_KeyValuePairList();
    }

    [Benchmark]
    public Container<Dictionary<string, int>> Unmarshall_Dictionary() => DictionaryMarshaller.Unmarshall(_dictionaryItem);

    [Benchmark]
    public Dictionary<string, AttributeValue> Marshall_Dictionary() => DictionaryMarshaller.Marshall(_dictionary);

    [Benchmark]
    public Container<HashSet<string>> Unmarshall_StringHashSet() => StringHashSetMarshaller.Unmarshall(_stringHashSetItem);

    [Benchmark]
    public Dictionary<string, AttributeValue> Marshall_StringHashSet() => StringHashSetMarshaller.Marshall(_stringHashSet);

    [Benchmark]
    public Container<List<string>> Unmarshall_StringList() => ListMarshaller.Unmarshall(_stringListItem);

    [Benchmark]
    public Dictionary<string, AttributeValue> Marshall_StringList() => ListMarshaller.Marshall(_stringList);

    [Benchmark]
    public Container<IReadOnlyList<string>> Unmarshall_StringReadOnlyList() => ReadOnlyListMarshaller.Unmarshall(_stringReadOnlyListItem);

    [Benchmark]
    public Dictionary<string, AttributeValue> Marshall_StringReadOnlyList() => ReadOnlyListMarshaller.Marshall(_stringReadOnlyList);

    [Benchmark]
    public Container<HashSet<int>> Unmarshall_IntHashSet() => IntHashSetMarshaller.Unmarshall(_intHashSetItem);

    [Benchmark]
    public Dictionary<string, AttributeValue> Marshall_IntHashSet() => IntHashSetMarshaller.Marshall(_intHashSet);

    [Benchmark]
    public Container<List<KeyValuePair<string, int>>> Unmarshall_KeyValuePairList() => KeyValuePairListMarshaller.Unmarshall(_keyValuePairListItem);

    [Benchmark]
    public Dictionary<string, AttributeValue> Marshall_KeyValuePairList() => KeyValuePairListMarshaller.Marshall(_keyValuePairList);
}
