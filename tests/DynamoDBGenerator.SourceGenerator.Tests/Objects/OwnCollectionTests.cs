using System.Collections;
using System.Collections.ObjectModel;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.SourceGenerator.Tests.Support;

namespace DynamoDBGenerator.SourceGenerator.Tests.Objects;

[DynamoDBMarshaller(EntityType = typeof(Container<ConvertsFromList<int>>), AccessName = "FromList")]
[DynamoDBMarshaller(EntityType = typeof(Container<ConvertsFromArray<int>>), AccessName = "FromArray")]
public sealed partial class OwnCollectionTests
{
    public static IEnumerable<TheoryDataRow<StoredCase>> Collections =>
    [
        ContainerRows.Stored(FromList, [2, 1], new() { L = [new() { N = "2" }, new() { N = "1" }] }),
        ContainerRows.Stored(FromArray, new[] { 2, 1 }, new() { L = [new() { N = "2" }, new() { N = "1" }] })
    ];

    [Theory]
    [MemberData(nameof(Collections))]
    public void Marshall_CollectionWithImplicitConversion_WritesList(StoredCase stored) =>
        stored.Marshall().Should().BeEquivalentTo(stored.Attributes);

    [Theory]
    [MemberData(nameof(Collections))]
    public void Unmarshall_CollectionWithImplicitConversion_ReadsList(StoredCase stored) =>
        stored.Unmarshall().Should().BeEquivalentTo(stored.Value);

    public sealed class ConvertsFromList<T> : Collection<T>
    {
        public ConvertsFromList()
        {
        }

        private ConvertsFromList(IList<T> items) : base(items)
        {
        }

        public static implicit operator ConvertsFromList<T>(List<T> items) => new(items);
    }

    public sealed class ConvertsFromArray<T>(T[] items) : IReadOnlyList<T>
    {
        public int Count => items.Length;

        public T this[int index] => items[index];

        public IEnumerator<T> GetEnumerator() => items.AsEnumerable().GetEnumerator();

        IEnumerator IEnumerable.GetEnumerator() => GetEnumerator();

        public static implicit operator ConvertsFromArray<T>(T[] items) => new(items);
    }
}
