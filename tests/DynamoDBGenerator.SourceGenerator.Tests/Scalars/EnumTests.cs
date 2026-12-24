using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Exceptions;
using DynamoDBGenerator.Options;
using DynamoDBGenerator.SourceGenerator.Tests.Support;

namespace DynamoDBGenerator.SourceGenerator.Tests.Scalars;

public sealed class EnumTests
{
    public static IEnumerable<TheoryDataRow<StoredCase>> Values =>
    [
        ContainerRows.Stored(DefaultEnums.Day, DayOfWeek.Sunday, new() { N = "0" }),
        ContainerRows.Stored(DefaultEnums.Day, DayOfWeek.Friday, new() { N = "5" }),
        ContainerRows.Stored(DefaultEnums.NullableByte, ByteEnum.Max, new() { N = "255" }),
        ContainerRows.Stored(DefaultEnums.UInt, UIntEnum.Max, new() { N = "4294967295" }),
        ContainerRows.Stored(DefaultEnums.Long, LongEnum.Min, new() { N = "-9223372036854775808" }),
        ContainerRows.Stored(DefaultEnums.Long, LongEnum.Max, new() { N = "9223372036854775807" }),
        ContainerRows.Stored(DefaultEnums.ULong, ULongEnum.LongMax, new() { N = "9223372036854775807" }),
        ContainerRows.Stored(DefaultEnums.ULong, ULongEnum.Max, new() { N = "18446744073709551615" }),
        ContainerRows.Stored(DefaultEnums.Access, Access.Read | Access.Write, new() { N = "3" }),
        ContainerRows.Stored(NumberEnums.Day, DayOfWeek.Friday, new() { N = "5" }),
        ContainerRows.Stored(NameEnums.Day, DayOfWeek.Friday, new() { S = "Friday" }),
        ContainerRows.Stored(NameEnums.NullableDay, DayOfWeek.Friday, new() { S = "Friday" }),
        ContainerRows.Stored(NameEnums.NullableDay, null, null),
        ContainerRows.Stored(NameEnums.Access, Access.Read | Access.Write, new() { S = "Read, Write" }),
        ContainerRows.Stored(CaseInsensitiveNameEnums.Day, DayOfWeek.Friday, new() { S = "Friday" }),
        ContainerRows.Stored(UpperCaseNameEnums.Day, DayOfWeek.Friday, new() { S = "FRIDAY" }),
        ContainerRows.Stored(LowerCaseNameEnums.Day, DayOfWeek.Friday, new() { S = "friday" }),
        ContainerRows.Stored(LowerCaseNameEnums.Access, Access.Read | Access.Write, new() { S = "read, write" })
    ];

    public static IEnumerable<TheoryDataRow<StoredCase>> OtherCasings =>
    [
        ContainerRows.Stored(CaseInsensitiveNameEnums.Day, DayOfWeek.Friday, new() { S = "fRIDAY" }),
        ContainerRows.Stored(UpperCaseNameEnums.Day, DayOfWeek.Friday, new() { S = "fRIDAY" }),
        ContainerRows.Stored(LowerCaseNameEnums.Day, DayOfWeek.Friday, new() { S = "fRIDAY" })
    ];

    public static IEnumerable<TheoryDataRow<Action>> UnreadableValues =>
    [
        ContainerRows.Unreadable(DefaultEnums.Day, new() { S = "Friday" }),
        ContainerRows.Unreadable(DefaultEnums.NullableByte, new() { N = "256" }),
        ContainerRows.Unreadable(DefaultEnums.NullableByte, new() { N = "-1" }),
        ContainerRows.Unreadable(DefaultEnums.UInt, new() { N = "4294967296" }),
        ContainerRows.Unreadable(DefaultEnums.UInt, new() { N = "-2147483649" }),
        ContainerRows.Unreadable(DefaultEnums.ULong, new() { N = "-1" }),
        ContainerRows.Unreadable(NameEnums.Day, new() { S = "friday" }),
        ContainerRows.Unreadable(NameEnums.Day, new() { S = "Someday" }),
        ContainerRows.Unreadable(NameEnums.Day, new() { N = "5" }),
        ContainerRows.Unreadable(CaseInsensitiveNameEnums.Day, new() { S = "Someday" })
    ];

    [Theory]
    [MemberData(nameof(Values))]
    public void Marshall_Value_WritesAttribute(StoredCase stored) =>
        stored.Marshall().Should().BeEquivalentTo(stored.Attributes);

    [Theory]
    [MemberData(nameof(Values))]
    public void Unmarshall_Attribute_ReadsValue(StoredCase stored) =>
        stored.Unmarshall().Should().Be(stored.Value);

    [Theory]
    [MemberData(nameof(OtherCasings))]
    public void Unmarshall_NameWithOtherCasing_ReadsValue(StoredCase stored) =>
        stored.Unmarshall().Should().Be(stored.Value);

    [Theory]
    [MemberData(nameof(UnreadableValues))]
    public void Unmarshall_UnknownValue_SaysThatItIsUnreadable(Action unmarshall) =>
        unmarshall.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage("The stored value can not be converted to the type of the data member.*")
            .Which.MemberName.Should().Be("Element");

    // Earlier versions saved large uint values as negative numbers.
    [Fact]
    public void Unmarshall_UIntEnumStoredAsNegativeNumber_ReadsUnsignedValue() =>
        DefaultEnums.UInt.Unmarshall(new() { ["Element"] = new() { N = "-1" } }).Element.Should().Be(UIntEnum.Max);

    public enum ByteEnum : byte
    {
        Max = byte.MaxValue
    }

    public enum UIntEnum : uint
    {
        Max = uint.MaxValue
    }

    public enum LongEnum : long
    {
        Min = long.MinValue,

        Max = long.MaxValue
    }

    public enum ULongEnum : ulong
    {
        LongMax = long.MaxValue,

        Max = ulong.MaxValue
    }

    [Flags]
    public enum Access
    {
        Read = 1,

        Write = 2
    }

    public enum Style
    {
        Italic
    }
}

[DynamoDBMarshaller(EntityType = typeof(Container<DayOfWeek>), AccessName = "Day")]
[DynamoDBMarshaller(EntityType = typeof(Container<EnumTests.ByteEnum?>), AccessName = "NullableByte")]
[DynamoDBMarshaller(EntityType = typeof(Container<EnumTests.UIntEnum>), AccessName = "UInt")]
[DynamoDBMarshaller(EntityType = typeof(Container<EnumTests.LongEnum>), AccessName = "Long")]
[DynamoDBMarshaller(EntityType = typeof(Container<EnumTests.ULongEnum>), AccessName = "ULong")]
[DynamoDBMarshaller(EntityType = typeof(Container<EnumTests.Access>), AccessName = "Access")]
public static partial class DefaultEnums;

[DynamoDbMarshallerOptions(EnumConversion = EnumConversion.Number)]
[DynamoDBMarshaller(EntityType = typeof(Container<DayOfWeek>), AccessName = "Day")]
public static partial class NumberEnums;

[DynamoDbMarshallerOptions(EnumConversion = EnumConversion.Name)]
[DynamoDBMarshaller(EntityType = typeof(Container<DayOfWeek>), AccessName = "Day")]
[DynamoDBMarshaller(EntityType = typeof(Container<DayOfWeek?>), AccessName = "NullableDay")]
[DynamoDBMarshaller(EntityType = typeof(Container<EnumTests.Access>), AccessName = "Access")]
public static partial class NameEnums;

[DynamoDbMarshallerOptions(EnumConversion = EnumConversion.CaseInsensitiveName)]
[DynamoDBMarshaller(EntityType = typeof(Container<DayOfWeek>), AccessName = "Day")]
public static partial class CaseInsensitiveNameEnums;

[DynamoDbMarshallerOptions(EnumConversion = EnumConversion.UpperCaseName)]
[DynamoDBMarshaller(EntityType = typeof(Container<DayOfWeek>), AccessName = "Day")]
[DynamoDBMarshaller(EntityType = typeof(Container<EnumTests.Style>), AccessName = "Style")]
public static partial class UpperCaseNameEnums;

[DynamoDbMarshallerOptions(EnumConversion = EnumConversion.LowerCaseName)]
[DynamoDBMarshaller(EntityType = typeof(Container<DayOfWeek>), AccessName = "Day")]
[DynamoDBMarshaller(EntityType = typeof(Container<EnumTests.Style>), AccessName = "Style")]
[DynamoDBMarshaller(EntityType = typeof(Container<EnumTests.Access>), AccessName = "Access")]
public static partial class LowerCaseNameEnums;
