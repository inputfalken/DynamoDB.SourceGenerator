using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Exceptions;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Deserialize;

[DynamoDBMarshaller(EntityType = typeof(StoredNumbers))]
[DynamoDBMarshaller(EntityType = typeof(StoredLookup))]
[DynamoDBMarshaller(EntityType = typeof(StoredOptionals))]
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

    [Theory]
    [InlineData("Text")]
    [InlineData("Letter")]
    [InlineData("Number")]
    [InlineData("Bytes")]
    [InlineData("List")]
    [InlineData("Array")]
    [InlineData("Sequence")]
    [InlineData("Set")]
    [InlineData("Numbers")]
    [InlineData("Dictionary")]
    [InlineData("Lookup")]
    [InlineData("Child")]
    public void Unmarshall_NullableMemberStoredAsOtherType_ReportsMember(string name)
    {
        var act = () => StoredOptionalsMarshaller.Unmarshall(new Dictionary<string, AttributeValue> { [name] = new() { BOOL = true } });

        act.Should().Throw<DynamoDBMarshallingException>()
            .WithMessage("The stored value can not be converted*")
            .Which.MemberName.Should().Be(name);
        StoredOptionalsMarshaller.Unmarshall(new Dictionary<string, AttributeValue> { [name] = new() { NULL = true } }).Should().Be(new StoredOptionals());
    }

    [Fact]
    public void Unmarshall_NullableElementStoredAsOtherType_ReportsPosition()
    {
        var act = () => StoredOptionalsMarshaller.Unmarshall(new Dictionary<string, AttributeValue>
        {
            ["List"] = new() { L = [new AttributeValue { S = "a" }, new AttributeValue { NULL = true }, new AttributeValue { N = "1" }] }
        });

        act.Should().Throw<DynamoDBMarshallingException>().Which.MemberName.Should().Be("List[2]");
    }

    [Fact]
    public void Unmarshall_RequiredMemberStoredAsNull_SaysThatItIsNull()
    {
        var act = () => StoredLookupMarshaller.Unmarshall(new Dictionary<string, AttributeValue> { ["Values"] = new() { NULL = true } });

        act.Should().Throw<DynamoDBMarshallingException>().WithMessage("The data member is not supposed to be null*");
    }
}

public record StoredNumbers(HashSet<byte> Numbers, SortedSet<byte> Sorted, HashSet<byte?> Nullable, SortedSet<byte?> NullableSorted);

public record StoredLookup(ILookup<string, int> Values);

public record StoredOptionals(
    string? Text = null,
    char? Letter = null,
    int? Number = null,
    MemoryStream? Bytes = null,
    List<string?>? List = null,
    string[]? Array = null,
    IEnumerable<string>? Sequence = null,
    HashSet<string>? Set = null,
    HashSet<int>? Numbers = null,
    Dictionary<string, string>? Dictionary = null,
    ILookup<string, string>? Lookup = null,
    StoredLookup? Child = null
);
