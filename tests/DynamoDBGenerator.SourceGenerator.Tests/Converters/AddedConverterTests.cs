using System.Globalization;
using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Converters;
using DynamoDBGenerator.Exceptions;
using DynamoDBGenerator.Options;
using DynamoDBGenerator.SourceGenerator.Tests.Support;

namespace DynamoDBGenerator.SourceGenerator.Tests.Converters;

public sealed class AddedConverterTests
{
    public static IEnumerable<TheoryDataRow<StoredCase>> Values =>
    [
        ContainerRows.Stored(AddedConverter.Price, new Money(12.5m, "SEK"), new() { S = "12.5:SEK" }),
        ContainerRows.Stored(AddedConverter.NullablePrice, new Money(12.5m, "SEK"), new() { S = "12.5:SEK" }),
        ContainerRows.Stored(AddedConverter.NullablePrice, null, null),
        ContainerRows.Stored(ConverterFromParameter.Price(new(new ParameterConverters(new MoneyConverter('/')))), new Money(12.5m, "SEK"), new() { S = "12.5/SEK" }),
        ContainerRows.Stored(ConverterFromOptionalParameter.Price(new(new OptionalParameterConverters('/'))), new Money(12.5m, "SEK"), new() { S = "12.5/SEK" }),
        ContainerRows.Stored(ConverterFromSeveralConstructors.Price(new(new SeveralConstructorsConverters('/'))), new Money(12.5m, "SEK"), new() { S = "12.5/SEK" }),
        ContainerRows.Stored(ConverterFromSeveralConstructors.Price(new(new SeveralConstructorsConverters())), new Money(12.5m, "SEK"), new() { S = "12.5:SEK" })
    ];

    public static IEnumerable<TheoryDataRow<Action>> UnreadableValues =>
    [
        ContainerRows.Unreadable(AddedConverter.Price, new() { S = "12.5" }),
        ContainerRows.Unreadable(AddedConverter.NullablePrice, new() { S = "12.5" })
    ];

    [Theory]
    [MemberData(nameof(Values))]
    public void Marshall_ValueWithConverter_WritesAttributeOfConverter(StoredCase stored) =>
        stored.Marshall().Should().BeEquivalentTo(stored.Attributes);

    [Theory]
    [MemberData(nameof(Values))]
    public void Unmarshall_AttributeOfConverter_ReadsValue(StoredCase stored) =>
        stored.Unmarshall().Should().Be(stored.Value);

    [Theory]
    [MemberData(nameof(UnreadableValues))]
    public void Unmarshall_ConverterReturnsNull_SaysThatTheValueIsUnreadable(Action unmarshall) =>
        unmarshall.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage("The stored value can not be converted to the type of the data member.*")
            .Which.MemberName.Should().Be("Element");

    public readonly record struct Money(decimal Value, string Currency);

    public sealed class MoneyConverter(char separator) : IValueTypeConverter<Money>
    {
        public Money? Read(AttributeValue attributeValue) => attributeValue.S.Split(separator) is [var value, var currency]
            ? new(decimal.Parse(value, CultureInfo.InvariantCulture), currency)
            : null;

        public AttributeValue Write(Money element) => new() { S = $"{element.Value.ToString(CultureInfo.InvariantCulture)}{separator}{element.Currency}" };
    }

    public sealed class AddedConverters : AttributeValueConverters
    {
        public MoneyConverter MoneyConverter { get; } = new(':');
    }

    public sealed class ParameterConverters(MoneyConverter moneyConverter) : AttributeValueConverters
    {
        public MoneyConverter MoneyConverter { get; } = moneyConverter;
    }

    public sealed class OptionalParameterConverters(char separator = ':') : AttributeValueConverters
    {
        public MoneyConverter MoneyConverter { get; } = new(separator);
    }

    public sealed class SeveralConstructorsConverters(char separator) : AttributeValueConverters
    {
        public SeveralConstructorsConverters() : this(':')
        {
        }

        public MoneyConverter MoneyConverter { get; } = new(separator);
    }
}

[DynamoDbMarshallerOptions(Converters = typeof(AddedConverterTests.AddedConverters))]
[DynamoDBMarshaller(EntityType = typeof(Container<AddedConverterTests.Money>), AccessName = "Price")]
[DynamoDBMarshaller(EntityType = typeof(Container<AddedConverterTests.Money?>), AccessName = "NullablePrice")]
public static partial class AddedConverter;

[DynamoDbMarshallerOptions(Converters = typeof(AddedConverterTests.ParameterConverters))]
[DynamoDBMarshaller(EntityType = typeof(Container<AddedConverterTests.Money>), AccessName = "Price")]
public static partial class ConverterFromParameter;

[DynamoDbMarshallerOptions(Converters = typeof(AddedConverterTests.OptionalParameterConverters))]
[DynamoDBMarshaller(EntityType = typeof(Container<AddedConverterTests.Money>), AccessName = "Price")]
public static partial class ConverterFromOptionalParameter;

[DynamoDbMarshallerOptions(Converters = typeof(AddedConverterTests.SeveralConstructorsConverters))]
[DynamoDBMarshaller(EntityType = typeof(Container<AddedConverterTests.Money>), AccessName = "Price")]
public static partial class ConverterFromSeveralConstructors;
