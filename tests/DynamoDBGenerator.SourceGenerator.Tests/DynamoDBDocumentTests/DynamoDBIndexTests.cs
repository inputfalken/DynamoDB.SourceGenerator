using DynamoDBGenerator.Attributes;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests;

[DynamoDBMarshaller(EntityType = typeof(ReverseAccessIndexSetup))]
[DynamoDBMarshaller(EntityType = typeof(SeveralIndexesSetup))]
public partial class DynamoDBIndexTests
{
    [Fact]
    public void PartitionKey_Primary_KeyAccess()
    {
        ReverseAccessIndexSetupMarshaller.PrimaryKeyMarshaller
            .PartitionKey("I AM PRIMARY HASH KEY")
            .Should()
            .SatisfyRespectively(x =>
                {
                    x.Key.Should().Be(nameof(ReverseAccessIndexSetup.PrimaryHashAndGsiRange));
                    x.Value.S.Should().Be("I AM PRIMARY HASH KEY");
                }
            );
    }

    [Fact]
    public void PartitionKey_GSI_KeyAccess()
    {
        ReverseAccessIndexSetupMarshaller
            .IndexKeyMarshaller(ReverseAccessIndexSetup.ReversedAccessPatternGsi)
            .PartitionKey("I AM PRIMARY HASH KEY")
            .Should()
            .SatisfyRespectively(x =>
                {
                    x.Key.Should().Be(nameof(ReverseAccessIndexSetup.PrimaryRangeKeyAndGsiHash));
                    x.Value.S.Should().Be("I AM PRIMARY HASH KEY");
                }
            );
    }

    [Fact]
    public void PartitionKey_LSI_KeyAccess()
    {
        ReverseAccessIndexSetupMarshaller
            .IndexKeyMarshaller(ReverseAccessIndexSetup.Lsi)
            .PartitionKey("I AM PRIMARY HASH KEY")
            .Should()
            .SatisfyRespectively(x =>
                {
                    x.Key.Should().Be(nameof(ReverseAccessIndexSetup.PrimaryHashAndGsiRange));
                    x.Value.S.Should().Be("I AM PRIMARY HASH KEY");
                }
            );
    }


    [Fact]
    public void RangeKey_Primary_KeyAccess()
    {
        ReverseAccessIndexSetupMarshaller.PrimaryKeyMarshaller
            .RangeKey("I AM PRIMARY RANGE KEY")
            .Should()
            .SatisfyRespectively(
                x =>
                {
                    x.Key.Should().Be(nameof(ReverseAccessIndexSetup.PrimaryRangeKeyAndGsiHash));
                    x.Value.S.Should().Be("I AM PRIMARY RANGE KEY");
                }
            );
    }

    [Fact]
    public void RangeKey_GSI_KeyAccess()
    {
        ReverseAccessIndexSetupMarshaller
            .IndexKeyMarshaller(ReverseAccessIndexSetup.ReversedAccessPatternGsi)
            .RangeKey("I AM PRIMARY RANGE KEY")
            .Should()
            .SatisfyRespectively(
                x =>
                {
                    x.Key.Should().Be(nameof(ReverseAccessIndexSetup.PrimaryHashAndGsiRange));
                    x.Value.S.Should().Be("I AM PRIMARY RANGE KEY");
                }
            );
    }

    [Fact]
    public void RangeKey_LSI_KeyAccess()
    {
        ReverseAccessIndexSetupMarshaller
            .IndexKeyMarshaller(ReverseAccessIndexSetup.Lsi)
            .RangeKey("I AM LSI RANGE KEY")
            .Should()
            .SatisfyRespectively(
                x =>
                {
                    x.Key.Should().Be(nameof(ReverseAccessIndexSetup.LsiRangeKeyAndGSiHash));
                    x.Value.S.Should().Be("I AM LSI RANGE KEY");
                }
            );
    }

    [Fact]
    public void Keys_Primary_KeyAccess()
    {
        ReverseAccessIndexSetupMarshaller.PrimaryKeyMarshaller
            .Keys("I AM PRIMARY HASH KEY", "I AM PRIMARY RANGE KEY")
            .Should()
            .SatisfyRespectively(
                x =>
                {
                    x.Key.Should().Be(nameof(ReverseAccessIndexSetup.PrimaryHashAndGsiRange));
                    x.Value.S.Should().Be("I AM PRIMARY HASH KEY");
                },
                x =>
                {
                    x.Key.Should().Be(nameof(ReverseAccessIndexSetup.PrimaryRangeKeyAndGsiHash));
                    x.Value.S.Should().Be("I AM PRIMARY RANGE KEY");
                }
            );
    }

    [Fact]
    public void Keys_GSI_KeyAccess()
    {
        ReverseAccessIndexSetupMarshaller
            .IndexKeyMarshaller(ReverseAccessIndexSetup.ReversedAccessPatternGsi)
            .Keys("I AM PRIMARY HASH KEY", "I AM PRIMARY RANGE KEY")
            .Should()
            .SatisfyRespectively(x =>
                {
                    x.Key.Should().Be(nameof(ReverseAccessIndexSetup.PrimaryRangeKeyAndGsiHash));
                    x.Value.S.Should().Be("I AM PRIMARY HASH KEY");
                },
                x =>
                {
                    x.Key.Should().Be(nameof(ReverseAccessIndexSetup.PrimaryHashAndGsiRange));
                    x.Value.S.Should().Be("I AM PRIMARY RANGE KEY");
                }
            );
    }

    [Fact]
    public void Keys_LSI_KeyAccess()
    {
        ReverseAccessIndexSetupMarshaller
            .IndexKeyMarshaller(ReverseAccessIndexSetup.Lsi)
            .Keys("I AM PRIMARY HASH KEY", "I AM LSI RANGE KEY")
            .Should()
            .SatisfyRespectively(x =>
                {
                    x.Key.Should().Be(nameof(ReverseAccessIndexSetup.PrimaryHashAndGsiRange));
                    x.Value.S.Should().Be("I AM PRIMARY HASH KEY");
                },
                x =>
                {
                    x.Key.Should().Be(nameof(ReverseAccessIndexSetup.LsiRangeKeyAndGSiHash));
                    x.Value.S.Should().Be("I AM LSI RANGE KEY");
                }
            );
    }

    [Fact]
    public void PartitionKey_GsiPartitionKeyOnly_KeyAccess()
    {
        ReverseAccessIndexSetupMarshaller
            .IndexKeyMarshaller(ReverseAccessIndexSetup.PartitionGsiOnly)
            .PartitionKey("I AM PRIMARY HASH KEY")
            .Should()
            .SatisfyRespectively(x =>
                {
                    x.Key.Should().Be(nameof(ReverseAccessIndexSetup.LsiRangeKeyAndGSiHash));
                    x.Value.S.Should().Be("I AM PRIMARY HASH KEY");
                }
            );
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
    [InlineData("LSI1", "PrimaryHash", "LsiRange")]
    [InlineData("LSI2", "PrimaryHash", "LsiRange")]
    [InlineData("LSI3", "PrimaryHash", "NamedLsiRange")]
    public void Keys_MemberWithSeveralIndexes_KeyAccess(string index, string partitionKey, string rangeKey)
    {
        SeveralIndexesSetupMarshaller.IndexKeyMarshaller(index).Keys("1", "2").Keys.Should().Equal(partitionKey, rangeKey);
    }

    [Fact]
    public void Keys_GsiWithoutHashKeyAttribute_UsesHashKeyOfTable()
    {
        SeveralIndexesSetupMarshaller
            .IndexKeyMarshaller(SeveralIndexesSetup.RangeGsiOnly)
            .Keys("1", "2")
            .Keys
            .Should()
            .Equal(nameof(SeveralIndexesSetup.PrimaryHash), nameof(SeveralIndexesSetup.RangeOnly));
    }
}

public class ReverseAccessIndexSetup
{
    public const string ReversedAccessPatternGsi = "REVERSED_ACCESS_PATTERN";
    public const string PartitionGsiOnly = "SINGLE_GSI";

    public const string Lsi = "LSI";

    // Is used to ensure we don't mix indexes
    private const string PrivateLsi = "1";

    // Is used to ensure we don't mix indexes
    private const string PrivateLsi2 = "2";

    [DynamoDBHashKey]
    [DynamoDBGlobalSecondaryIndexRangeKey(ReversedAccessPatternGsi)]
    [DynamoDBLocalSecondaryIndexRangeKey(PrivateLsi)]

    public string PrimaryHashAndGsiRange { get; set; } = null!;

    [DynamoDBRangeKey]
    [DynamoDBGlobalSecondaryIndexHashKey(ReversedAccessPatternGsi)]
    [DynamoDBLocalSecondaryIndexRangeKey(PrivateLsi2)]
    public string PrimaryRangeKeyAndGsiHash { get; set; } = null!;


    [DynamoDBLocalSecondaryIndexRangeKey(Lsi)]
    [DynamoDBGlobalSecondaryIndexHashKey(PartitionGsiOnly)]
    public string LsiRangeKeyAndGSiHash { get; set; } = null!;
}

public class SeveralIndexesSetup
{
    public const string RangeGsiOnly = "RANGE_GSI";

    [DynamoDBHashKey]
    public string PrimaryHash { get; set; } = null!;

    [DynamoDBGlobalSecondaryIndexHashKey("GSI1", "GSI2")]
    public string GsiHash { get; set; } = null!;

    [DynamoDBGlobalSecondaryIndexRangeKey("GSI1", "GSI2")]
    public string GsiRange { get; set; } = null!;

    [DynamoDBGlobalSecondaryIndexHashKey(0, "GSI3", "GSI4")]
    public string OrderedGsiHash { get; set; } = null!;

    [DynamoDBGlobalSecondaryIndexRangeKey(0, "GSI3", "GSI4")]
    public string OrderedGsiRange { get; set; } = null!;

    [DynamoDBGlobalSecondaryIndexHashKey(IndexNames = ["GSI5", "GSI6"])]
    public string NamedGsiHash { get; set; } = null!;

    [DynamoDBGlobalSecondaryIndexRangeKey(IndexNames = ["GSI5", "GSI6"])]
    public string NamedGsiRange { get; set; } = null!;

    [DynamoDBGlobalSecondaryIndexHashKey("GSI7")]
    [DynamoDBGlobalSecondaryIndexHashKey("GSI8")]
    public string RepeatedGsiHash { get; set; } = null!;

    [DynamoDBGlobalSecondaryIndexRangeKey("GSI7")]
    [DynamoDBGlobalSecondaryIndexRangeKey("GSI8")]
    public string RepeatedGsiRange { get; set; } = null!;

    [DynamoDBLocalSecondaryIndexRangeKey("LSI1", "LSI2")]
    public string LsiRange { get; set; } = null!;

    [DynamoDBLocalSecondaryIndexRangeKey(IndexNames = ["LSI3"])]
    public string NamedLsiRange { get; set; } = null!;

    [DynamoDBGlobalSecondaryIndexRangeKey(RangeGsiOnly)]
    public string RangeOnly { get; set; } = null!;
}
