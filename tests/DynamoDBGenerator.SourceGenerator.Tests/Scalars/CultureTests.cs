using System.Globalization;
using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;

namespace DynamoDBGenerator.SourceGenerator.Tests.Scalars;

[DynamoDBMarshaller(EntityType = typeof(FormattedValues))]
public sealed partial class CultureTests
{
    private static readonly FormattedValues Values = new()
    {
        SByte = -5,
        Short = -5,
        Int = -5,
        Long = -5,
        Float = -1.5f,
        Double = -1.5,
        Decimal = -1.5m,
        Enum = Negative.MinusFive,
        Set = [-5],
        SortedSet = [-1.5m],
        NullableSet = [-1.5],
        DateOnly = new DateOnly(2026, 12, 22),
        TimeOnly = new TimeOnly(13, 14, 15),
        DateTime = new DateTime(2026, 12, 22, 13, 14, 15),
        DateTimeOffset = new DateTimeOffset(2026, 12, 22, 13, 14, 15, TimeSpan.Zero),
        TimeSpan = new TimeSpan(0, 0, 0, -1, -500)
    };

    private static readonly Dictionary<string, AttributeValue> Attributes = new()
    {
        ["SByte"] = new() { N = "-5" },
        ["Short"] = new() { N = "-5" },
        ["Int"] = new() { N = "-5" },
        ["Long"] = new() { N = "-5" },
        ["Float"] = new() { N = "-1.5" },
        ["Double"] = new() { N = "-1.5" },
        ["Decimal"] = new() { N = "-1.5" },
        ["Enum"] = new() { N = "-5" },
        ["Set"] = new() { NS = ["-5"] },
        ["SortedSet"] = new() { NS = ["-1.5"] },
        ["NullableSet"] = new() { NS = ["-1.5"] },
        ["DateOnly"] = new() { S = "2026-12-22" },
        ["TimeOnly"] = new() { S = "13:14:15.0000000" },
        ["DateTime"] = new() { S = "2026-12-22T13:14:15.0000000" },
        ["DateTimeOffset"] = new() { S = "2026-12-22T13:14:15.0000000+00:00" },
        ["TimeSpan"] = new() { S = "-PT1.5S" }
    };

    // Persian has its own calendar, decimal separator and minus sign.
    [Fact]
    public void Marshall_PersianCulture_WritesInvariantValues() =>
        RunWithCulture("fa-IR", () => FormattedValuesMarshaller.Marshall(Values)).Should().BeEquivalentTo(Attributes);

    [Fact]
    public void Unmarshall_PersianCulture_ReadsInvariantValues() =>
        RunWithCulture("fa-IR", () => FormattedValuesMarshaller.Unmarshall(Attributes)).Should().BeEquivalentTo(Values);

    // Turkish pairs i with İ and I with ı.
    [Fact]
    public void Marshall_UpperCaseNameWithTurkishCulture_WritesInvariantName() =>
        RunWithCulture("tr-TR", () => UpperCaseNameEnums.Style.Marshall(new(EnumTests.Style.Italic)))
            .Should().BeEquivalentTo(new Dictionary<string, AttributeValue> { ["Element"] = new() { S = "ITALIC" } });

    [Fact]
    public void Marshall_LowerCaseNameWithTurkishCulture_WritesInvariantName() =>
        RunWithCulture("tr-TR", () => LowerCaseNameEnums.Style.Marshall(new(EnumTests.Style.Italic)))
            .Should().BeEquivalentTo(new Dictionary<string, AttributeValue> { ["Element"] = new() { S = "italic" } });

    [Fact]
    public void Unmarshall_LowerCaseNameWithTurkishCulture_ReadsValue() =>
        RunWithCulture("tr-TR", () => LowerCaseNameEnums.Style.Unmarshall(new() { ["Element"] = new() { S = "italic" } }))
            .Element.Should().Be(EnumTests.Style.Italic);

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

    public enum Negative
    {
        MinusFive = -5
    }

    public sealed record FormattedValues
    {
        public required sbyte SByte { get; init; }
        public required short Short { get; init; }
        public required int Int { get; init; }
        public required long Long { get; init; }
        public required float Float { get; init; }
        public required double Double { get; init; }
        public required decimal Decimal { get; init; }
        public required Negative Enum { get; init; }
        public required HashSet<int> Set { get; init; }
        public required SortedSet<decimal> SortedSet { get; init; }
        public required HashSet<double?> NullableSet { get; init; }
        public required DateOnly DateOnly { get; init; }
        public required TimeOnly TimeOnly { get; init; }
        public required DateTime DateTime { get; init; }
        public required DateTimeOffset DateTimeOffset { get; init; }
        public required TimeSpan TimeSpan { get; init; }
    }
}
