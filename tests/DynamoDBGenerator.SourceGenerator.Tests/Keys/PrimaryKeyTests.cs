using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Exceptions;

namespace DynamoDBGenerator.SourceGenerator.Tests.Keys;

[DynamoDBMarshaller(EntityType = typeof(HashAndRangeKey))]
[DynamoDBMarshaller(EntityType = typeof(NullableKeys))]
[DynamoDBMarshaller(EntityType = typeof(HashKeyOnly))]
[DynamoDBMarshaller(EntityType = typeof(RangeKeyOnly))]
[DynamoDBMarshaller(EntityType = typeof(NoKeys))]
[DynamoDBMarshaller(EntityType = typeof(EnumKey))]
[DynamoDBMarshaller(EntityType = typeof(DoubleKey))]
public sealed partial class PrimaryKeyTests
{
    [Fact]
    public void Keys_HashAndRangeKey_WritesBoth() =>
        HashAndRangeKeyMarshaller.PrimaryKeyMarshaller.Keys("a", 1).Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
        {
            ["PK"] = new() { S = "a" },
            ["SK"] = new() { N = "1" }
        });

    [Fact]
    public void Keys_NullableMembers_WritesBoth() =>
        NullableKeysMarshaller.PrimaryKeyMarshaller.Keys(1, "a").Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
        {
            ["Id"] = new() { N = "1" },
            ["Range"] = new() { S = "a" }
        });

    [Fact]
    public void PartitionKey_EnumMember_WritesNumber() =>
        EnumKeyMarshaller.PrimaryKeyMarshaller.PartitionKey(DayOfWeek.Friday).Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
        {
            ["Day"] = new() { N = "5" }
        });

    [Fact]
    public void PartitionKey_HashAndRangeKey_WritesHashKeyOnly() =>
        HashAndRangeKeyMarshaller.PrimaryKeyMarshaller.PartitionKey("a").Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
        {
            ["PK"] = new() { S = "a" }
        });

    [Fact]
    public void RangeKey_HashAndRangeKey_WritesRangeKeyOnly() =>
        HashAndRangeKeyMarshaller.PrimaryKeyMarshaller.RangeKey(1).Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
        {
            ["SK"] = new() { N = "1" }
        });

    [Fact]
    public void PartitionKey_NoRangeKey_WritesHashKey() =>
        HashKeyOnlyMarshaller.PrimaryKeyMarshaller.PartitionKey("a").Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
        {
            ["Id"] = new() { S = "a" }
        });

    public static IEnumerable<TheoryDataRow<Func<IDynamoDBKeyMarshaller, object>, string, string>> UnusableValues =>
    [
        new(x => x.PartitionKey(null!), "Id", "Argument 'partitionKey' can not be null. (Data member 'Id')") { Label = "PartitionKey(null)" },
        new(x => x.PartitionKey(2), "Id", "Argument 'partitionKey' must have the type 'string', but '2' has the type 'System.Int32'. (Data member 'Id')") { Label = "PartitionKey(2)" },
        new(x => x.RangeKey("b"), "Number", "Argument 'rangeKey' must have the type 'int', but 'b' has the type 'System.String'. (Data member 'Number')") { Label = "RangeKey(\"b\")" },
        new(x => x.Keys(null!, 1), "Id", "Argument 'partitionKey' can not be null. (Data member 'Id')") { Label = "Keys(null, 1)" },
        new(x => x.Keys("a", null!), "Number", "Argument 'rangeKey' can not be null. (Data member 'Number')") { Label = "Keys(\"a\", null)" },
        new(x => x.Keys(2, 1), "Id", "Argument 'partitionKey' must have the type 'string', but '2' has the type 'System.Int32'. (Data member 'Id')") { Label = "Keys(2, 1)" },
        new(x => x.Keys("a", "b"), "Number", "Argument 'rangeKey' must have the type 'int', but 'b' has the type 'System.String'. (Data member 'Number')") { Label = "Keys(\"a\", \"b\")" }
    ];

    [Theory]
    [MemberData(nameof(UnusableValues))]
    public void Keys_NullOrOtherType_ReportsMemberAndArgument(Func<IDynamoDBKeyMarshaller, object> createKeys, string memberName, string message)
    {
        var act = () => createKeys(HashAndRangeKeyMarshaller.PrimaryKeyMarshaller);

        act.Should().ThrowExactly<DynamoDBMarshallingException>().WithMessage(message).Which.MemberName.Should().Be(memberName);
    }

    [Fact]
    public void PartitionKey_NumberThatCanNotBeStored_ReportsMember()
    {
        var act = () => DoubleKeyMarshaller.PrimaryKeyMarshaller.PartitionKey(double.NaN);

        act.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage("The number 'NaN' can not be stored*")
            .Which.MemberName.Should().Be("Id");
    }

    public static IEnumerable<TheoryDataRow<Func<IDynamoDBKeyMarshaller, object>>> RangeKeyValues =>
    [
        new(x => x.RangeKey("b")) { Label = "RangeKey(\"b\")" },
        new(x => x.Keys("a", "b")) { Label = "Keys(\"a\", \"b\")" }
    ];

    [Theory]
    [MemberData(nameof(RangeKeyValues))]
    public void Keys_RangeKeyValueWithoutRangeKeyMember_ReportsValue(Func<IDynamoDBKeyMarshaller, object> createKeys)
    {
        var act = () => createKeys(HashKeyOnlyMarshaller.PrimaryKeyMarshaller);

        act.Should().ThrowExactly<InvalidOperationException>()
            .WithMessage("Argument 'rangeKey' with the value 'b' can not be used, because no data member has the attribute for that key.");
    }

    [Fact]
    public void Keys_NullRangeKeyWithoutRangeKeyMember_ReportsMissingAttribute()
    {
        var act = () => HashKeyOnlyMarshaller.PrimaryKeyMarshaller.Keys("a", null!);

        act.Should().ThrowExactly<InvalidOperationException>()
            .WithMessage("The key can not be created from the partition key 'a' and the range key '', because no data member has the attribute for one of them.");
    }

    [Fact]
    public void RangeKey_NullWithoutRangeKeyMember_ReportsMissingAttribute()
    {
        var act = () => HashKeyOnlyMarshaller.PrimaryKeyMarshaller.RangeKey(null!);

        act.Should().ThrowExactly<InvalidOperationException>()
            .WithMessage("The key can not be created from the partition key '' and the range key '', because no data member has the attribute for one of them.");
    }

    [Fact]
    public void Keys_NullPartitionKey_CanBeCaughtAsInvalidOperation()
    {
        var act = () => HashKeyOnlyMarshaller.PrimaryKeyMarshaller.Keys(null!, "b");

        act.Should().Throw<InvalidOperationException>();
    }

    public static IEnumerable<TheoryDataRow<Func<object>, string>> TypesWithoutHashKey =>
    [
        new(() => NoKeysMarshaller.PrimaryKeyMarshaller.PartitionKey("a"), "NoKeys") { Label = "NoKeys: PartitionKey" },
        new(() => NoKeysMarshaller.PrimaryKeyMarshaller.RangeKey("b"), "NoKeys") { Label = "NoKeys: RangeKey" },
        new(() => NoKeysMarshaller.PrimaryKeyMarshaller.Keys("a", "b"), "NoKeys") { Label = "NoKeys: Keys" },
        new(() => RangeKeyOnlyMarshaller.PrimaryKeyMarshaller.PartitionKey("a"), "RangeKeyOnly") { Label = "RangeKeyOnly: PartitionKey" },
        new(() => RangeKeyOnlyMarshaller.PrimaryKeyMarshaller.RangeKey("b"), "RangeKeyOnly") { Label = "RangeKeyOnly: RangeKey" },
        new(() => RangeKeyOnlyMarshaller.PrimaryKeyMarshaller.Keys("a", "b"), "RangeKeyOnly") { Label = "RangeKeyOnly: Keys" }
    ];

    [Theory]
    [MemberData(nameof(TypesWithoutHashKey))]
    public void Keys_NoHashKeyMember_ReportsType(Func<object> createKeys, string typeName)
    {
        createKeys.Should().ThrowExactly<InvalidOperationException>()
            .WithMessage($"Keys can not be created for 'DynamoDBGenerator.SourceGenerator.Tests.Keys.PrimaryKeyTests.{typeName}', because no data member has [DynamoDBHashKey]. Keys of indexes need it too.");
    }

    public sealed record HashAndRangeKey(
        [property: DynamoDBHashKey("PK")] string Id,
        [property: DynamoDBRangeKey("SK")] int Number);

    public sealed record NullableKeys(
        [property: DynamoDBHashKey] int? Id,
        [property: DynamoDBRangeKey] string? Range);

    public sealed record HashKeyOnly([property: DynamoDBHashKey] string Id);

    public sealed record RangeKeyOnly([property: DynamoDBRangeKey] string Id);

    public sealed record NoKeys(string Id);

    public sealed record DoubleKey([property: DynamoDBHashKey] double Id);

    public sealed record EnumKey([property: DynamoDBHashKey] DayOfWeek Day);
}
