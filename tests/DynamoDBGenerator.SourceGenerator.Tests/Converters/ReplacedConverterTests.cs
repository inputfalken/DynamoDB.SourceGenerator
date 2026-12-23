using System.Globalization;
using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Converters;
using DynamoDBGenerator.Options;
using DynamoDBGenerator.SourceGenerator.Tests.Support;

namespace DynamoDBGenerator.SourceGenerator.Tests.Converters;

public sealed class ReplacedConverterTests
{
    private static readonly Guid Id = new("0f8fad5b-d9cb-469f-a165-70867728950e");

    public static IEnumerable<TheoryDataRow<StoredCase>> Values =>
    [
        ContainerRows.Stored(AssignedConverter.Created, new DateTime(2023, 12, 31, 0, 0, 0, DateTimeKind.Utc), new() { N = "1703980800" }),
        ContainerRows.Stored(HidingConverter.Created, new DateTime(2023, 12, 31, 0, 0, 0, DateTimeKind.Utc), new() { N = "1703980800" }),
        ContainerRows.Stored(BuiltInTypeConverter.Day, DayOfWeek.Friday, new() { S = "FR" }),
        ContainerRows.Stored(BuiltInTypeConverter.NullableDay, DayOfWeek.Monday, new() { S = "MO" }),
        ContainerRows.Stored(BuiltInTypeConverter.Tags, ["a", "b"], new() { S = "a,b" }),
        ContainerRows.Stored(BuiltInTypeConverter.NullableIds, [Id], new() { SS = ["0f8fad5b-d9cb-469f-a165-70867728950e"] }),
        ContainerRows.Stored(BuiltInTypeConverter.NullableIds, null, null)
    ];

    [Theory]
    [MemberData(nameof(Values))]
    public void Marshall_ConverterForSupportedType_ReplacesBuiltInConversion(StoredCase stored) =>
        stored.Marshall().Should().BeEquivalentTo(stored.Attributes);

    [Theory]
    [MemberData(nameof(Values))]
    public void Unmarshall_ConverterForSupportedType_ReplacesBuiltInConversion(StoredCase stored) =>
        stored.Unmarshall().Should().BeEquivalentTo(stored.Value);

    [Fact]
    public void AttributeValueConverters_BuiltInConverters_CanBeReplacedByDerivedTypes() =>
        typeof(AttributeValueConverters).GetProperties().Should().NotBeEmpty().And.OnlyContain(x => x.SetMethod != null && x.SetMethod.IsFamily);

    public sealed class ExplicitUnixTimeConverter : IValueTypeConverter<DateTime>
    {
        DateTime? IValueTypeConverter<DateTime>.Read(AttributeValue attributeValue) =>
            DateTimeOffset.FromUnixTimeSeconds(long.Parse(attributeValue.N, CultureInfo.InvariantCulture)).UtcDateTime;

        AttributeValue IValueTypeConverter<DateTime>.Write(DateTime element) =>
            new() { N = new DateTimeOffset(element).ToUnixTimeSeconds().ToString(CultureInfo.InvariantCulture) };
    }

    public sealed class DayConverter : IValueTypeConverter<DayOfWeek>
    {
        public DayOfWeek? Read(AttributeValue attributeValue) => attributeValue.S is "FR" ? DayOfWeek.Friday : DayOfWeek.Monday;

        public AttributeValue Write(DayOfWeek element) => new() { S = element is DayOfWeek.Friday ? "FR" : "MO" };
    }

    public sealed class TagsConverter : IReferenceTypeConverter<List<string>>
    {
        public List<string>? Read(AttributeValue attributeValue) => [.. attributeValue.S.Split(',')];

        public AttributeValue Write(List<string> element) => new() { S = string.Join(',', element) };
    }

    public sealed class IdsConverter : IReferenceTypeConverter<HashSet<Guid>>
    {
        public HashSet<Guid>? Read(AttributeValue attributeValue) => [.. attributeValue.SS.Select(Guid.Parse)];

        public AttributeValue Write(HashSet<Guid> element) => new() { SS = [.. element.Select(x => x.ToString())] };
    }

    public sealed class AssignedConverters : AttributeValueConverters
    {
        public AssignedConverters() => DateTimeConverter = new ExplicitUnixTimeConverter();
    }

    public sealed class HidingConverters : AttributeValueConverters
    {
        public new ExplicitUnixTimeConverter DateTimeConverter { get; } = new();
    }

    public sealed class BuiltInConverters : AttributeValueConverters
    {
        public DayConverter DayConverter { get; } = new();
        public TagsConverter TagsConverter { get; } = new();
        public IdsConverter IdsConverter { get; } = new();
    }
}

[DynamoDbMarshallerOptions(Converters = typeof(ReplacedConverterTests.AssignedConverters))]
[DynamoDBMarshaller(EntityType = typeof(Container<DateTime>), AccessName = "Created")]
public static partial class AssignedConverter;

[DynamoDbMarshallerOptions(Converters = typeof(ReplacedConverterTests.HidingConverters))]
[DynamoDBMarshaller(EntityType = typeof(Container<DateTime>), AccessName = "Created")]
public static partial class HidingConverter;

[DynamoDbMarshallerOptions(Converters = typeof(ReplacedConverterTests.BuiltInConverters), EnumConversion = EnumConversion.Name)]
[DynamoDBMarshaller(EntityType = typeof(Container<DayOfWeek>), AccessName = "Day")]
[DynamoDBMarshaller(EntityType = typeof(Container<DayOfWeek?>), AccessName = "NullableDay")]
[DynamoDBMarshaller(EntityType = typeof(Container<List<string>>), AccessName = "Tags")]
[DynamoDBMarshaller(EntityType = typeof(Container<HashSet<Guid>?>), AccessName = "NullableIds")]
public static partial class BuiltInTypeConverter;
