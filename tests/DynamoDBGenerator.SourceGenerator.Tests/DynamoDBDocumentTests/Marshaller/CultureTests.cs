using System.Globalization;
using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller;

[DynamoDBMarshaller(EntityType = typeof(CultureSensitiveEntity))]
public partial class CultureTests
{
    private static readonly CultureSensitiveEntity Entity = new()
    {
        SByteValue = -5,
        ShortValue = -5,
        IntValue = -5,
        LongValue = -5,
        FloatValue = -1.5f,
        DoubleValue = -1.5,
        DecimalValue = -1.5m,
        EnumValue = NegativeEnum.MinusFive,
        IntSet = [-5],
        DecimalSet = [-1.5m],
        NullableDoubleSet = [-1.5],
        DateOnly = new DateOnly(2026, 12, 22),
        TimeOnly = new TimeOnly(13, 14, 15),
        DateTime = new DateTime(2026, 12, 22, 13, 14, 15),
        DateTimeOffset = new DateTimeOffset(2026, 12, 22, 13, 14, 15, TimeSpan.Zero)
    };

    private static readonly Dictionary<string, AttributeValue> AttributeValues = new()
    {
        [nameof(CultureSensitiveEntity.SByteValue)] = new AttributeValue { N = "-5" },
        [nameof(CultureSensitiveEntity.ShortValue)] = new AttributeValue { N = "-5" },
        [nameof(CultureSensitiveEntity.IntValue)] = new AttributeValue { N = "-5" },
        [nameof(CultureSensitiveEntity.LongValue)] = new AttributeValue { N = "-5" },
        [nameof(CultureSensitiveEntity.FloatValue)] = new AttributeValue { N = "-1.5" },
        [nameof(CultureSensitiveEntity.DoubleValue)] = new AttributeValue { N = "-1.5" },
        [nameof(CultureSensitiveEntity.DecimalValue)] = new AttributeValue { N = "-1.5" },
        [nameof(CultureSensitiveEntity.EnumValue)] = new AttributeValue { N = "-5" },
        [nameof(CultureSensitiveEntity.IntSet)] = new AttributeValue { NS = ["-5"] },
        [nameof(CultureSensitiveEntity.DecimalSet)] = new AttributeValue { NS = ["-1.5"] },
        [nameof(CultureSensitiveEntity.NullableDoubleSet)] = new AttributeValue { NS = ["-1.5"] },
        [nameof(CultureSensitiveEntity.DateOnly)] = new AttributeValue { S = "2026-12-22" },
        [nameof(CultureSensitiveEntity.TimeOnly)] = new AttributeValue { S = "13:14:15.0000000" },
        [nameof(CultureSensitiveEntity.DateTime)] = new AttributeValue { S = "2026-12-22T13:14:15.0000000" },
        [nameof(CultureSensitiveEntity.DateTimeOffset)] = new AttributeValue { S = "2026-12-22T13:14:15.0000000+00:00" }
    };

    [Theory]
    [InlineData("sv-SE")]
    [InlineData("de-DE")]
    [InlineData("fa-IR")]
    public void Marshall_CultureWithOtherFormats_WritesInvariantValues(string culture)
    {
        var result = RunWithCulture(culture, () => CultureSensitiveEntityMarshaller.Marshall(Entity));

        result.Should().BeEquivalentTo(AttributeValues);
    }

    [Theory]
    [InlineData("sv-SE")]
    [InlineData("de-DE")]
    [InlineData("fa-IR")]
    [InlineData("th-TH")]
    public void Unmarshall_CultureWithOtherFormats_ReadsInvariantValues(string culture)
    {
        var result = RunWithCulture(culture, () => CultureSensitiveEntityMarshaller.Unmarshall(AttributeValues));

        result.Should().BeEquivalentTo(Entity);
    }

    private static T RunWithCulture<T>(string culture, Func<T> func)
    {
        var original = CultureInfo.CurrentCulture;
        try
        {
            CultureInfo.CurrentCulture = CultureInfo.GetCultureInfo(culture);
            return func();
        }
        finally
        {
            CultureInfo.CurrentCulture = original;
        }
    }
}

public enum NegativeEnum
{
    MinusFive = -5
}

public class CultureSensitiveEntity
{
    public sbyte SByteValue { get; set; }
    public short ShortValue { get; set; }
    public int IntValue { get; set; }
    public long LongValue { get; set; }
    public float FloatValue { get; set; }
    public double DoubleValue { get; set; }
    public decimal DecimalValue { get; set; }
    public NegativeEnum EnumValue { get; set; }
    public HashSet<int> IntSet { get; set; } = [];
    public SortedSet<decimal> DecimalSet { get; set; } = [];
    public HashSet<double?> NullableDoubleSet { get; set; } = [];
    public DateOnly DateOnly { get; set; }
    public TimeOnly TimeOnly { get; set; }
    public DateTime DateTime { get; set; }
    public DateTimeOffset DateTimeOffset { get; set; }
}
