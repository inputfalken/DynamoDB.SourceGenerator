using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;

namespace DynamoDBGenerator.SourceGenerator.Tests.Keys;

[DynamoDBMarshaller(EntityType = typeof(Order))]
[DynamoDBMarshaller(EntityType = typeof(IndexNameForms))]
[DynamoDBMarshaller(EntityType = typeof(NamedAttributes))]
[DynamoDBMarshaller(EntityType = typeof(OverriddenIndexKey))]
[DynamoDBMarshaller(EntityType = typeof(Match))]
public sealed partial class IndexKeyTests
{
    [Theory]
    [InlineData("GsiReversed", "Number", "Customer")]
    [InlineData("LsiDate", "Customer", "Date")]
    [InlineData("LsiNumber", "Customer", "Number")]
    public void Keys_MembersInSeveralIndexes_WritesMembersOfIndex(string index, string partitionKey, string rangeKey) =>
        OrderMarshaller.IndexKeyMarshaller(index).Keys("1", "2").Select(x => (x.Key, x.Value.S))
            .Should().Equal((partitionKey, "1"), (rangeKey, "2"));

    [Theory]
    [InlineData("GsiEmail", "Email")]
    [InlineData("LsiAmount", "Customer")]
    public void Keys_IntRangeKey_WritesNumber(string index, string partitionKey) =>
        OrderMarshaller.IndexKeyMarshaller(index).Keys("a", 1).Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
        {
            [partitionKey] = new() { S = "a" },
            ["Amount"] = new() { N = "1" }
        });

    [Theory]
    [InlineData("GsiReversed", "Number")]
    [InlineData("GsiDate", "Date")]
    [InlineData("LsiDate", "Customer")]
    public void PartitionKey_Index_WritesPartitionKeyOfIndex(string index, string partitionKey) =>
        OrderMarshaller.IndexKeyMarshaller(index).PartitionKey("1").Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
        {
            [partitionKey] = new() { S = "1" }
        });

    [Theory]
    [InlineData("GsiReversed", "Customer")]
    [InlineData("LsiDate", "Date")]
    public void RangeKey_Index_WritesRangeKeyOfIndex(string index, string rangeKey) =>
        OrderMarshaller.IndexKeyMarshaller(index).RangeKey("2").Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
        {
            [rangeKey] = new() { S = "2" }
        });

    public static IEnumerable<TheoryDataRow<Func<IDynamoDBKeyMarshaller, object>>> RangeKeyValues =>
    [
        new(x => x.RangeKey("b")) { Label = "RangeKey(\"b\")" },
        new(x => x.Keys("a", "b")) { Label = "Keys(\"a\", \"b\")" }
    ];

    [Theory]
    [MemberData(nameof(RangeKeyValues))]
    public void Keys_RangeKeyValueForIndexWithoutRangeKey_ReportsValue(Func<IDynamoDBKeyMarshaller, object> createKeys)
    {
        var act = () => createKeys(OrderMarshaller.IndexKeyMarshaller("GsiDate"));

        act.Should().ThrowExactly<InvalidOperationException>()
            .WithMessage("Argument 'rangeKey' with the value 'b' can not be used, because no data member has the attribute for that key.");
    }

    [Theory]
    [InlineData("GSI1", "GsiHash", "GsiRange")]
    [InlineData("GSI2", "GsiHash", "GsiRange")]
    [InlineData("GSI3", "OrderedGsiHash", "OrderedGsiRange")]
    [InlineData("GSI4", "OrderedGsiHash", "OrderedGsiRange")]
    [InlineData("GSI5", "NamedGsiHash", "NamedGsiRange")]
    [InlineData("GSI6", "NamedGsiHash", "NamedGsiRange")]
    [InlineData("GSI7", "RepeatedGsiHash", "RepeatedGsiRange")]
    [InlineData("GSI8", "RepeatedGsiHash", "RepeatedGsiRange")]
    [InlineData("GSI9", "TableHash", "GsiRangeOnly")]
    [InlineData("LSI1", "TableHash", "LsiRange")]
    [InlineData("LSI2", "TableHash", "LsiRange")]
    [InlineData("LSI3", "TableHash", "NamedLsiRange")]
    public void Keys_IndexNameForms_FindsEveryIndex(string index, string partitionKey, string rangeKey) =>
        IndexNameFormsMarshaller.IndexKeyMarshaller(index).Keys("1", "2").Select(x => (x.Key, x.Value.S))
            .Should().Equal((partitionKey, "1"), (rangeKey, "2"));

    [Theory]
    [InlineData("GSI1", "GSI1PK", "GSI1SK")]
    [InlineData("LSI1", "PK", "LSI1SK")]
    public void Keys_IndexAttributeWithAttributeName_WritesNamedAttributes(string index, string partitionKey, string rangeKey) =>
        NamedAttributesMarshaller.IndexKeyMarshaller(index).Keys("1", "2").Select(x => (x.Key, x.Value.S))
            .Should().Equal((partitionKey, "1"), (rangeKey, "2"));

    [Theory]
    [InlineData("OfBase")]
    [InlineData("OfOverride")]
    public void Keys_IndexesOnBaseAndOverride_FindsBoth(string index) =>
        OverriddenIndexKeyMarshaller.IndexKeyMarshaller(index).Keys("1", "2").Select(x => (x.Key, x.Value.S))
            .Should().Equal(("Id", "1"), ("Range", "2"));

    public static IEnumerable<TheoryDataRow<Func<object>, string, string>> KeysWithSeveralAttributes =>
    [
        new(() => MatchMarshaller.IndexKeyMarshaller("PartitionKeys").PartitionKey("a"), "partitionKey", "PartitionKeys") { Label = "Partition keys: PartitionKey" },
        new(() => MatchMarshaller.IndexKeyMarshaller("PartitionKeys").Keys("a", "b"), "partitionKey", "PartitionKeys") { Label = "Partition keys: Keys" },
        new(() => MatchMarshaller.IndexKeyMarshaller("SortKeys").RangeKey("b"), "rangeKey", "SortKeys") { Label = "Sort keys: RangeKey" },
        new(() => MatchMarshaller.IndexKeyMarshaller("SortKeys").Keys("a", "b"), "rangeKey", "SortKeys") { Label = "Sort keys: Keys" }
    ];

    [Theory]
    [MemberData(nameof(KeysWithSeveralAttributes))]
    public void Keys_PartWithSeveralAttributes_ReportsArgumentAndIndex(Func<object> createKeys, string argument, string index) =>
        createKeys.Should().ThrowExactly<NotSupportedException>()
            .WithMessage($"Argument '{argument}' can not be used for the index '{index}', because that part of the key has several attributes.");

    [Fact]
    public void Keys_OtherPartHasSeveralAttributes_WritesPartWithOne()
    {
        MatchMarshaller.IndexKeyMarshaller("PartitionKeys").RangeKey("1").Keys.Should().Equal("Round");
        MatchMarshaller.IndexKeyMarshaller("SortKeys").PartitionKey("1").Keys.Should().Equal("Region");
    }

    [Fact]
    public void Index_ExistingIndex_IsName() =>
        OrderMarshaller.IndexKeyMarshaller("GsiReversed").Index.Should().Be("GsiReversed");

    [Fact]
    public void PartitionKey_UnknownIndex_ReportsIndex()
    {
        var act = () => OrderMarshaller.IndexKeyMarshaller("Unknown").PartitionKey("1");

        act.Should().ThrowExactly<ArgumentOutOfRangeException>()
            .WithMessage("No data member has an attribute for an index with the name 'Unknown'. (Parameter 'index')")
            .WithParameterName("index");
    }

    [Fact]
    public void IndexKeyMarshaller_NullIndex_ReportsParameter()
    {
        var act = () => OrderMarshaller.IndexKeyMarshaller(null!);

        act.Should().ThrowExactly<ArgumentNullException>().WithParameterName("index");
    }

    public sealed record Order(
        [property: DynamoDBHashKey, DynamoDBGlobalSecondaryIndexRangeKey("GsiReversed")] string Customer,
        [property: DynamoDBRangeKey, DynamoDBGlobalSecondaryIndexHashKey("GsiReversed"), DynamoDBLocalSecondaryIndexRangeKey("LsiNumber")] string Number,
        [property: DynamoDBLocalSecondaryIndexRangeKey("LsiDate"), DynamoDBGlobalSecondaryIndexHashKey("GsiDate")] string Date,
        [property: DynamoDBGlobalSecondaryIndexHashKey("GsiEmail")] string Email,
        [property: DynamoDBGlobalSecondaryIndexRangeKey("GsiEmail"), DynamoDBLocalSecondaryIndexRangeKey("LsiAmount")] int Amount);

    public sealed record IndexNameForms(
        [property: DynamoDBHashKey] string TableHash,
        [property: DynamoDBGlobalSecondaryIndexHashKey("GSI1", "GSI2")] string GsiHash,
        [property: DynamoDBGlobalSecondaryIndexRangeKey("GSI1", "GSI2")] string GsiRange,
        [property: DynamoDBGlobalSecondaryIndexHashKey(0, "GSI3", "GSI4")] string OrderedGsiHash,
        [property: DynamoDBGlobalSecondaryIndexRangeKey(0, "GSI3", "GSI4")] string OrderedGsiRange,
        [property: DynamoDBGlobalSecondaryIndexHashKey(IndexNames = ["GSI5", "GSI6"])] string NamedGsiHash,
        [property: DynamoDBGlobalSecondaryIndexRangeKey(IndexNames = ["GSI5", "GSI6"])] string NamedGsiRange,
        [property: DynamoDBGlobalSecondaryIndexHashKey("GSI7"), DynamoDBGlobalSecondaryIndexHashKey("GSI8")] string RepeatedGsiHash,
        [property: DynamoDBGlobalSecondaryIndexRangeKey("GSI7"), DynamoDBGlobalSecondaryIndexRangeKey("GSI8")] string RepeatedGsiRange,
        [property: DynamoDBGlobalSecondaryIndexRangeKey("GSI9")] string GsiRangeOnly,
        [property: DynamoDBLocalSecondaryIndexRangeKey("LSI1", "LSI2")] string LsiRange,
        [property: DynamoDBLocalSecondaryIndexRangeKey(IndexNames = ["LSI3"])] string NamedLsiRange);

    public sealed record NamedAttributes(
        [property: DynamoDBHashKey(AttributeName = "PK")] string Id,
        [property: DynamoDBGlobalSecondaryIndexHashKey("GSI1", AttributeName = "GSI1PK")] string GsiHash,
        [property: DynamoDBGlobalSecondaryIndexRangeKey("GSI1", AttributeName = "GSI1SK")] string GsiRange,
        [property: DynamoDBLocalSecondaryIndexRangeKey("LSI1", AttributeName = "LSI1SK")] string LsiRange);

    public sealed record Match(
        [property: DynamoDBHashKey] string Id,
        [property: DynamoDBGlobalSecondaryIndexHashKey(0, "PartitionKeys")] string Tournament,
        [property: DynamoDBGlobalSecondaryIndexHashKey(1, "PartitionKeys"), DynamoDBGlobalSecondaryIndexHashKey("SortKeys")] string Region,
        [property: DynamoDBGlobalSecondaryIndexRangeKey("PartitionKeys"), DynamoDBGlobalSecondaryIndexRangeKey(0, "SortKeys")] string Round,
        [property: DynamoDBGlobalSecondaryIndexRangeKey(1, "SortKeys")] string Bracket);

    public class IndexKey
    {
        [DynamoDBHashKey]
        public string? Id { get; set; }

        [DynamoDBGlobalSecondaryIndexRangeKey("OfBase")]
        public virtual string? Range { get; set; }
    }

    public sealed class OverriddenIndexKey : IndexKey
    {
        [DynamoDBGlobalSecondaryIndexRangeKey("OfOverride")]
        public override string? Range { get; set; }
    }
}
