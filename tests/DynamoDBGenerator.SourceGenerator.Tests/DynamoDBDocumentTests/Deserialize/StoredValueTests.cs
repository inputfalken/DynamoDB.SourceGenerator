using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Exceptions;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Deserialize;

[DynamoDBMarshaller(EntityType = typeof(StoredNumbers))]
[DynamoDBMarshaller(EntityType = typeof(StoredLookup))]
public partial class StoredValueTests
{
    [Theory]
    [InlineData("300")]
    [InlineData("1.5")]
    public void Unmarshall_SetWithNumberThatDoesNotFit_ReportsMember(string number)
    {
        foreach (var name in new[] { "Numbers", "Sorted", "Nullable", "NullableSorted" })
        {
            var attributeValues = StoredNumbersMarshaller.Marshall(new StoredNumbers([1], [1], [1], [1]));
            attributeValues[name] = new AttributeValue { NS = [number] };

            var act = () => StoredNumbersMarshaller.Unmarshall(attributeValues);

            act.Should().Throw<DynamoDBMarshallingException>().Which.MemberName.Should().Be($"{name}[UNKNOWN]");
        }
    }

    [Fact]
    public void Unmarshall_LookupWithoutList_ReportsMember()
    {
        var act = () => StoredLookupMarshaller.Unmarshall(new Dictionary<string, AttributeValue>
        {
            ["Values"] = new() { M = new Dictionary<string, AttributeValue> { ["a"] = new() { S = "1" } } }
        });

        act.Should().Throw<DynamoDBMarshallingException>().Which.MemberName.Should().Be("Values[a]");
    }
}

public record StoredNumbers(HashSet<byte> Numbers, SortedSet<byte> Sorted, HashSet<byte?> Nullable, SortedSet<byte?> NullableSorted);

public record StoredLookup(ILookup<string, int> Values);
