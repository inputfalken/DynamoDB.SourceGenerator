using System.Globalization;
using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Exceptions;
using DynamoDBGenerator.Options;
using DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller.Asserters;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller.Types;

[DynamoDbMarshallerOptions(EnumConversion = EnumConversion.Name)]
[DynamoDBMarshaller(EntityType = typeof(Container<DayOfWeek>))]
public partial class StringEnumTests : RecordMarshalAsserter<DayOfWeek>
{
    public StringEnumTests() : base(new[] { DayOfWeek.Monday, DayOfWeek.Friday },
        x => new AttributeValue { S = x.ToString() })
    {
    }

    protected override Container<DayOfWeek> UnmarshallImplementation(Dictionary<string, AttributeValue> attributeValues)
    {
        return ContainerMarshaller.Unmarshall(attributeValues);
    }

    protected override Dictionary<string, AttributeValue> MarshallImplementation(Container<DayOfWeek> element)
    {
        return ContainerMarshaller.Marshall(element);
    }
}

[DynamoDbMarshallerOptions(EnumConversion = EnumConversion.Name)]
[DynamoDBMarshaller(EntityType = typeof(Container<DayOfWeek?>))]
public partial class NullableStringEnumTests : RecordMarshalAsserter<DayOfWeek?>
{
    public NullableStringEnumTests() : base(new DayOfWeek?[] { DayOfWeek.Monday, DayOfWeek.Friday, null },
        x => x is not null ? new AttributeValue { S = x.ToString() } : null)
    {
    }

    protected override Container<DayOfWeek?> UnmarshallImplementation(
        Dictionary<string, AttributeValue> attributeValues)
    {
        return ContainerMarshaller.Unmarshall(attributeValues);
    }

    protected override Dictionary<string, AttributeValue> MarshallImplementation(Container<DayOfWeek?> element)
    {
        return ContainerMarshaller.Marshall(element);
    }
}

[DynamoDbMarshallerOptions(EnumConversion = EnumConversion.CaseInsensitiveName)]
[DynamoDBMarshaller(EntityType = typeof(Container<DayOfWeek>))]
public partial class StringCIEnumTests : RecordMarshalAsserter<DayOfWeek>
{
    public StringCIEnumTests() : base(new[] { DayOfWeek.Monday, DayOfWeek.Friday },
        x => new AttributeValue { S = x.ToString() })
    {
    }

    protected override Container<DayOfWeek> UnmarshallImplementation(Dictionary<string, AttributeValue> attributeValues)
    {
        return ContainerMarshaller.Unmarshall(attributeValues);
    }

    [Fact]
    public void Unmarshall_Parsing_ShouldBeCaseInsensitive()
    {
        ContainerMarshaller.Unmarshall(new Dictionary<string, AttributeValue>
            {
                {
                    nameof(Container<DayOfWeek>.Element),
                    new AttributeValue { S = DayOfWeek.Monday.ToString().ToUpper() }
                }
            })
            .Should()
            .BeEquivalentTo(new Container<DayOfWeek>(DayOfWeek.Monday));
    }

    protected override Dictionary<string, AttributeValue> MarshallImplementation(Container<DayOfWeek> element)
    {
        return ContainerMarshaller.Marshall(element);
    }
}

[DynamoDbMarshallerOptions(EnumConversion = EnumConversion.CaseInsensitiveName)]
[DynamoDBMarshaller(EntityType = typeof(Container<DayOfWeek?>))]
public partial class NullableStringCIEnumTests : RecordMarshalAsserter<DayOfWeek?>
{
    public NullableStringCIEnumTests() : base(new DayOfWeek?[] { DayOfWeek.Monday, DayOfWeek.Friday, null },
        x => x is not null ? new AttributeValue { S = x.Value.ToString() } : null)
    {
    }

    protected override Container<DayOfWeek?> UnmarshallImplementation(
        Dictionary<string, AttributeValue> attributeValues)
    {
        return ContainerMarshaller.Unmarshall(attributeValues);
    }

    [Fact]
    public void Unmarshall_Parsing_ShouldBeCaseInsensitive()
    {
        ContainerMarshaller.Unmarshall(new Dictionary<string, AttributeValue>
            {
                {
                    nameof(Container<DayOfWeek>.Element),
                    new AttributeValue { S = DayOfWeek.Monday.ToString().ToUpper() }
                }
            })
            .Should()
            .BeEquivalentTo(new Container<DayOfWeek>(DayOfWeek.Monday));
    }

    protected override Dictionary<string, AttributeValue> MarshallImplementation(Container<DayOfWeek?> element)
    {
        return ContainerMarshaller.Marshall(element);
    }
}

[DynamoDbMarshallerOptions(EnumConversion = EnumConversion.Number)]
[DynamoDBMarshaller(EntityType = typeof(Container<DayOfWeek>))]
public partial class IntEnumTests : RecordMarshalAsserter<DayOfWeek>
{
    public IntEnumTests() : base(Enum.GetValues<DayOfWeek>(), x => new AttributeValue { N = ((int)x).ToString() })
    {
    }

    protected override Container<DayOfWeek> UnmarshallImplementation(Dictionary<string, AttributeValue> attributeValues)
    {
        return ContainerMarshaller.Unmarshall(attributeValues);
    }

    protected override Dictionary<string, AttributeValue> MarshallImplementation(Container<DayOfWeek> element)
    {
        return ContainerMarshaller.Marshall(element);
    }
}

[DynamoDbMarshallerOptions(EnumConversion = EnumConversion.Number)]
[DynamoDBMarshaller(EntityType = typeof(Container<DayOfWeek?>))]
public partial class NullableIntEnumTests : RecordMarshalAsserter<DayOfWeek?>
{
    public NullableIntEnumTests() : base(Enum.GetValues<DayOfWeek>().Cast<DayOfWeek?>().Append(null),
        x => x is null ? null : new AttributeValue { N = ((int)x).ToString() })
    {
    }

    protected override Container<DayOfWeek?> UnmarshallImplementation(
        Dictionary<string, AttributeValue> attributeValues)
    {
        return ContainerMarshaller.Unmarshall(attributeValues);
    }

    protected override Dictionary<string, AttributeValue> MarshallImplementation(Container<DayOfWeek?> element)
    {
        return ContainerMarshaller.Marshall(element);
    }
}

[DynamoDBMarshaller(EntityType = typeof(Container<DayOfWeek>))]
public partial class DefaultEnumTests : RecordMarshalAsserter<DayOfWeek>
{
    public DefaultEnumTests() : base(Enum.GetValues<DayOfWeek>(), x => new AttributeValue { N = ((int)x).ToString() })
    {
    }

    protected override Container<DayOfWeek> UnmarshallImplementation(Dictionary<string, AttributeValue> attributeValues)
    {
        return ContainerMarshaller.Unmarshall(attributeValues);
    }

    protected override Dictionary<string, AttributeValue> MarshallImplementation(Container<DayOfWeek> element)
    {
        return ContainerMarshaller.Marshall(element);
    }
}

[DynamoDBMarshaller(EntityType = typeof(Container<DayOfWeek?>))]
public partial class DefaultNullableEnumTests : RecordMarshalAsserter<DayOfWeek?>
{
    public DefaultNullableEnumTests() : base(Enum.GetValues<DayOfWeek>().Cast<DayOfWeek?>().Append(null),
        x => x is null ? null : new AttributeValue { N = ((int)x).ToString() })
    {
    }

    protected override Container<DayOfWeek?> UnmarshallImplementation(
        Dictionary<string, AttributeValue> attributeValues)
    {
        return ContainerMarshaller.Unmarshall(attributeValues);
    }

    protected override Dictionary<string, AttributeValue> MarshallImplementation(Container<DayOfWeek?> element)
    {
        return ContainerMarshaller.Marshall(element);
    }
}

[DynamoDBMarshaller(EntityType = typeof(Container<LongEnum>))]
public partial class LongEnumTests : RecordMarshalAsserter<LongEnum>
{
    public LongEnumTests() : base(Enum.GetValues<LongEnum>(), x => new AttributeValue { N = ((long)x).ToString(CultureInfo.InvariantCulture) })
    {
    }

    protected override Container<LongEnum> UnmarshallImplementation(Dictionary<string, AttributeValue> attributeValues)
    {
        return ContainerMarshaller.Unmarshall(attributeValues);
    }

    protected override Dictionary<string, AttributeValue> MarshallImplementation(Container<LongEnum> element)
    {
        return ContainerMarshaller.Marshall(element);
    }
}

[DynamoDBMarshaller(EntityType = typeof(Container<UIntEnum>))]
public partial class UIntEnumTests : RecordMarshalAsserter<UIntEnum>
{
    public UIntEnumTests() : base(Enum.GetValues<UIntEnum>(), x => new AttributeValue { N = ((long)x).ToString() })
    {
    }

    [Fact]
    public void Unmarshall_SavedAsNegativeNumber_ReadsValue()
    {
        ContainerMarshaller.Unmarshall(new Dictionary<string, AttributeValue>
            {
                { nameof(Container<UIntEnum>.Element), new AttributeValue { N = "-1" } }
            })
            .Should()
            .BeEquivalentTo(new Container<UIntEnum>(UIntEnum.Max));
    }

    protected override Container<UIntEnum> UnmarshallImplementation(Dictionary<string, AttributeValue> attributeValues)
    {
        return ContainerMarshaller.Unmarshall(attributeValues);
    }

    protected override Dictionary<string, AttributeValue> MarshallImplementation(Container<UIntEnum> element)
    {
        return ContainerMarshaller.Marshall(element);
    }
}

[DynamoDBMarshaller(EntityType = typeof(Container<ULongEnum>))]
public partial class ULongEnumTests : RecordMarshalAsserter<ULongEnum>
{
    public ULongEnumTests() : base(Enum.GetValues<ULongEnum>(), x => new AttributeValue { N = ((ulong)x).ToString(CultureInfo.InvariantCulture) })
    {
    }

    protected override Container<ULongEnum> UnmarshallImplementation(Dictionary<string, AttributeValue> attributeValues)
    {
        return ContainerMarshaller.Unmarshall(attributeValues);
    }

    protected override Dictionary<string, AttributeValue> MarshallImplementation(Container<ULongEnum> element)
    {
        return ContainerMarshaller.Marshall(element);
    }
}

[DynamoDBMarshaller(EntityType = typeof(OutOfRangeEnums))]
public partial class OutOfRangeEnumTests
{
    [Theory]
    [InlineData(nameof(OutOfRangeEnums.Byte), "256")]
    [InlineData(nameof(OutOfRangeEnums.Byte), "-1")]
    [InlineData(nameof(OutOfRangeEnums.UInt), "4294967296")]
    [InlineData(nameof(OutOfRangeEnums.UInt), "-2147483649")]
    [InlineData(nameof(OutOfRangeEnums.ULong), "-1")]
    public void Unmarshall_NumberOutOfRange_ShouldThrow(string member, string number)
    {
        var act = () => OutOfRangeEnumsMarshaller.Unmarshall(new Dictionary<string, AttributeValue> { [member] = new() { N = number } });

        act.Should().Throw<DynamoDBMarshallingException>().Which.MemberName.Should().Be(member);
    }
}

public record OutOfRangeEnums(ByteEnum? Byte, UIntEnum? UInt, ULongEnum? ULong);

public enum ByteEnum : byte
{
    Max = byte.MaxValue
}

public enum LongEnum : long
{
    Min = long.MinValue,

    Max = long.MaxValue
}

public enum UIntEnum : uint
{
    Max = uint.MaxValue
}

public enum ULongEnum : ulong
{
    LongMax = long.MaxValue,

    Max = ulong.MaxValue
}

[DynamoDbMarshallerOptions(EnumConversion = EnumConversion.UpperCaseName)]
[DynamoDBMarshaller(EntityType = typeof(Container<DayOfWeek>))]
public partial class UpperCaseEnumTests : RecordMarshalAsserter<DayOfWeek>
{
    public UpperCaseEnumTests() : base(Enum.GetValues<DayOfWeek>(),
        x => new AttributeValue { S = x.ToString().ToUpperInvariant() })
    {
    }

    protected override Container<DayOfWeek> UnmarshallImplementation(
        Dictionary<string, AttributeValue> attributeValues)
    {
        return ContainerMarshaller.Unmarshall(attributeValues);
    }

    protected override Dictionary<string, AttributeValue> MarshallImplementation(Container<DayOfWeek> element)
    {
        return ContainerMarshaller.Marshall(element);
    }
}

[DynamoDbMarshallerOptions(EnumConversion = EnumConversion.UpperCaseName)]
[DynamoDBMarshaller(EntityType = typeof(Container<DayOfWeek?>))]
public partial class NullableUpperCaseEnumTests : RecordMarshalAsserter<DayOfWeek?>
{
    public NullableUpperCaseEnumTests() : base(Enum.GetValues<DayOfWeek>().Cast<DayOfWeek?>().Append(null),
        x => x is null ? null : new AttributeValue { S = x.Value.ToString().ToUpperInvariant() })
    {
    }

    protected override Container<DayOfWeek?> UnmarshallImplementation(
        Dictionary<string, AttributeValue> attributeValues)
    {
        return ContainerMarshaller.Unmarshall(attributeValues);
    }

    protected override Dictionary<string, AttributeValue> MarshallImplementation(Container<DayOfWeek?> element)
    {
        return ContainerMarshaller.Marshall(element);
    }
}

[DynamoDbMarshallerOptions(EnumConversion = EnumConversion.LowerCaseName)]
[DynamoDBMarshaller(EntityType = typeof(Container<DayOfWeek>))]
public partial class LowerCaseEnumTests : RecordMarshalAsserter<DayOfWeek>
{
    public LowerCaseEnumTests() : base(Enum.GetValues<DayOfWeek>(),
        x => new AttributeValue { S = x.ToString().ToLowerInvariant() })
    {
    }

    protected override Container<DayOfWeek> UnmarshallImplementation(
        Dictionary<string, AttributeValue> attributeValues)
    {
        return ContainerMarshaller.Unmarshall(attributeValues);
    }

    protected override Dictionary<string, AttributeValue> MarshallImplementation(Container<DayOfWeek> element)
    {
        return ContainerMarshaller.Marshall(element);
    }
}

[DynamoDbMarshallerOptions(EnumConversion = EnumConversion.LowerCaseName)]
[DynamoDBMarshaller(EntityType = typeof(Container<DayOfWeek?>))]
public partial class NullableLowerCaseEnumTests : RecordMarshalAsserter<DayOfWeek?>
{
    public NullableLowerCaseEnumTests() : base(Enum.GetValues<DayOfWeek>().Cast<DayOfWeek?>().Append(null),
        x => x is null ? null : new AttributeValue { S = x.Value.ToString().ToLowerInvariant() })
    {
    }

    protected override Container<DayOfWeek?> UnmarshallImplementation(
        Dictionary<string, AttributeValue> attributeValues)
    {
        return ContainerMarshaller.Unmarshall(attributeValues);
    }

    protected override Dictionary<string, AttributeValue> MarshallImplementation(Container<DayOfWeek?> element)
    {
        return ContainerMarshaller.Marshall(element);
    }
}