using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Exceptions;
using DynamoDBGenerator.SourceGenerator.Tests.Support;

namespace DynamoDBGenerator.SourceGenerator.Tests.Scalars;

public sealed class ScalarTests
{
    private static readonly MemoryStream Bytes = new([1, 2]);

    public static IEnumerable<TheoryDataRow<StoredCase>> Values =>
    [
        ContainerRows.Stored(Scalar.Bool, true, new() { BOOL = true }),
        ContainerRows.Stored(Scalar.Bool, false, new() { BOOL = false }),
        ContainerRows.Stored(Scalar.Byte, byte.MaxValue, new() { N = "255" }),
        ContainerRows.Stored(Scalar.SByte, sbyte.MinValue, new() { N = "-128" }),
        ContainerRows.Stored(Scalar.SByte, sbyte.MaxValue, new() { N = "127" }),
        ContainerRows.Stored(Scalar.Short, short.MinValue, new() { N = "-32768" }),
        ContainerRows.Stored(Scalar.Short, short.MaxValue, new() { N = "32767" }),
        ContainerRows.Stored(Scalar.UShort, ushort.MaxValue, new() { N = "65535" }),
        ContainerRows.Stored(Scalar.Int, 0, new() { N = "0" }),
        ContainerRows.Stored(Scalar.Int, int.MinValue, new() { N = "-2147483648" }),
        ContainerRows.Stored(Scalar.Int, int.MaxValue, new() { N = "2147483647" }),
        ContainerRows.Stored(Scalar.UInt, uint.MaxValue, new() { N = "4294967295" }),
        ContainerRows.Stored(Scalar.Long, long.MinValue, new() { N = "-9223372036854775808" }),
        ContainerRows.Stored(Scalar.Long, long.MaxValue, new() { N = "9223372036854775807" }),
        ContainerRows.Stored(Scalar.ULong, ulong.MaxValue, new() { N = "18446744073709551615" }),
        ContainerRows.Stored(Scalar.Float, 0.1f, new() { N = "0.1" }),
        ContainerRows.Stored(Scalar.Float, float.MinValue, new() { N = "-3.4028235E+38" }),
        ContainerRows.Stored(Scalar.Double, 0.30000000000000004, new() { N = "0.30000000000000004" }),
        ContainerRows.Stored(Scalar.Double, -1.5E+100, new() { N = "-1.5E+100" }),
        ContainerRows.Stored(Scalar.Double, 9.999999999999998E+125, new() { N = "9.999999999999998E+125" }),
        ContainerRows.Stored(Scalar.Double, -1E-130, new() { N = "-1E-130" }),
        ContainerRows.Stored(Scalar.Double, 0, new() { N = "0" }),
        ContainerRows.Stored(Scalar.Float, float.Epsilon, new() { N = "1E-45" }),
        ContainerRows.Stored(Scalar.Decimal, 30.32093290329m, new() { N = "30.32093290329" }),
        ContainerRows.Stored(Scalar.Decimal, decimal.MinValue, new() { N = "-79228162514264337593543950335" }),
        ContainerRows.Stored(Scalar.Char, 'A', new() { S = "A" }),
        ContainerRows.Stored(Scalar.String, "Hey", new() { S = "Hey" }),
        ContainerRows.Stored(Scalar.String, "", new() { S = "" }),
        ContainerRows.Stored(Scalar.Guid, new Guid("0F8FAD5B-D9CB-469F-A165-70867728950E"), new() { S = "0f8fad5b-d9cb-469f-a165-70867728950e" }),
        ContainerRows.Stored(Scalar.MemoryStream, Bytes, new() { B = Bytes }),
        ContainerRows.Stored(Scalar.DateOnly, new DateOnly(2023, 12, 8), new() { S = "2023-12-08" }),
        ContainerRows.Stored(Scalar.TimeOnly, new TimeOnly(22, 12, 8).Add(new TimeSpan(1234567)), new() { S = "22:12:08.1234567" }),
        ContainerRows.Stored(Scalar.DateTime, new DateTime(2023, 12, 31, 10, 0, 0, DateTimeKind.Utc).AddTicks(1234567), new() { S = "2023-12-31T10:00:00.1234567Z" }),
        ContainerRows.Stored(Scalar.DateTime, new DateTime(2023, 12, 31, 10, 0, 0), new() { S = "2023-12-31T10:00:00.0000000" }),
        ContainerRows.Stored(Scalar.DateTimeOffset, new DateTimeOffset(2026, 1, 2, 3, 4, 5, new TimeSpan(5, 30, 0)), new() { S = "2026-01-02T03:04:05.0000000+05:30" }),
        ContainerRows.Stored(Scalar.TimeSpan, new TimeSpan(1, 0, 0, 0), new() { S = "P1D" }),
        ContainerRows.Stored(Scalar.TimeSpan, new TimeSpan(1, 2, 3, 4), new() { S = "P1DT2H3M4S" }),
        ContainerRows.Stored(Scalar.TimeSpan, new TimeSpan(-1), new() { S = "-PT0.0000001S" }),
        ContainerRows.Stored(Scalar.TimeSpan, new TimeSpan(0, 0, 0, -1, -500), new() { S = "-PT1.5S" }),
        ContainerRows.Stored(Scalar.TimeSpan, TimeSpan.MinValue, new() { S = "-P10675199DT2H48M5.4775808S" })
    ];

    public static IEnumerable<TheoryDataRow<Action>> UnreadableValues =>
    [
        ContainerRows.Unreadable(Scalar.Bool, new() { S = "true" }),
        ContainerRows.Unreadable(Scalar.Byte, new() { N = "256" }),
        ContainerRows.Unreadable(Scalar.Byte, new() { N = "-1" }),
        ContainerRows.Unreadable(Scalar.SByte, new() { N = "128" }),
        ContainerRows.Unreadable(Scalar.Short, new() { N = "32768" }),
        ContainerRows.Unreadable(Scalar.UShort, new() { N = "-1" }),
        ContainerRows.Unreadable(Scalar.Int, new() { N = "2147483648" }),
        ContainerRows.Unreadable(Scalar.Int, new() { N = "1.5" }),
        ContainerRows.Unreadable(Scalar.Int, new() { S = "1" }),
        ContainerRows.Unreadable(Scalar.UInt, new() { N = "-1" }),
        ContainerRows.Unreadable(Scalar.Long, new() { N = "9223372036854775808" }),
        ContainerRows.Unreadable(Scalar.ULong, new() { N = "-1" }),
        ContainerRows.Unreadable(Scalar.Float, new() { N = "x" }),
        ContainerRows.Unreadable(Scalar.Float, new() { N = "1E+39" }),
        ContainerRows.Unreadable(Scalar.Float, new() { N = "-1E+39" }),
        ContainerRows.Unreadable(Scalar.Double, new() { N = "x" }),
        ContainerRows.Unreadable(Scalar.Decimal, new() { N = "x" }),
        ContainerRows.Unreadable(Scalar.Char, new() { N = "1" }),
        ContainerRows.Unreadable(Scalar.Char, new() { S = "AB" }),
        ContainerRows.Unreadable(Scalar.Char, new() { S = "" }),
        ContainerRows.Unreadable(Scalar.NullableChar, new() { S = "" }),
        ContainerRows.Unreadable(Scalar.String, new() { N = "1" }),
        ContainerRows.Unreadable(Scalar.Guid, new() { S = "x" }),
        ContainerRows.Unreadable(Scalar.MemoryStream, new() { S = "x" }),
        ContainerRows.Unreadable(Scalar.DateOnly, new() { N = "1" }),
        ContainerRows.Unreadable(Scalar.DateOnly, new() { S = "2023-13-01" }),
        ContainerRows.Unreadable(Scalar.TimeOnly, new() { N = "1" }),
        ContainerRows.Unreadable(Scalar.TimeOnly, new() { S = "25:00:00" }),
        ContainerRows.Unreadable(Scalar.DateTime, new() { N = "1" }),
        ContainerRows.Unreadable(Scalar.DateTime, new() { S = "x" }),
        ContainerRows.Unreadable(Scalar.DateTime, new() { S = "2023-12-31T10:00:00.0000000+05:75" }),
        ContainerRows.Unreadable(Scalar.DateTimeOffset, new() { N = "1" }),
        ContainerRows.Unreadable(Scalar.DateTimeOffset, new() { S = "x" }),
        ContainerRows.Unreadable(Scalar.DateTimeOffset, new() { S = "2023-12-31T10:00:00.0000000+05:75" }),
        ContainerRows.Unreadable(Scalar.TimeSpan, new() { N = "1" }),
        ContainerRows.Unreadable(Scalar.TimeSpan, new() { S = "" }),
        ContainerRows.Unreadable(Scalar.TimeSpan, new() { S = "x" }),
        ContainerRows.Unreadable(Scalar.TimeSpan, new() { S = "P" }),
        ContainerRows.Unreadable(Scalar.TimeSpan, new() { S = "P99999999D" })
    ];

    public static IEnumerable<TheoryDataRow<Action>> UnstorableNumbers =>
    [
        ContainerRows.Unwritable(Scalar.Double, double.NaN),
        ContainerRows.Unwritable(Scalar.Double, double.PositiveInfinity),
        ContainerRows.Unwritable(Scalar.Double, double.NegativeInfinity),
        ContainerRows.Unwritable(Scalar.Double, 1E+126),
        ContainerRows.Unwritable(Scalar.Double, -1E+126),
        ContainerRows.Unwritable(Scalar.Double, 9.999999999999999E-131),
        ContainerRows.Unwritable(Scalar.NullableDouble, double.NaN),
        ContainerRows.Unwritable(Scalar.Float, float.NaN),
        ContainerRows.Unwritable(Scalar.Float, float.PositiveInfinity)
    ];

    public static IEnumerable<TheoryDataRow<Action>> HalvesOfSurrogatePairs =>
    [
        ContainerRows.Unwritable(Scalar.Char, '\uD83D'),
        ContainerRows.Unwritable(Scalar.Char, '\uDE00'),
        ContainerRows.Unwritable(Scalar.NullableChar, '\uD83D')
    ];

    public static IEnumerable<TheoryDataRow<StoredCase>> OtherPrecisions =>
    [
        ContainerRows.Stored(Scalar.DateTime, new DateTime(2023, 12, 31, 10, 0, 0, 123, DateTimeKind.Utc), new() { S = "2023-12-31T10:00:00.123Z" }),
        ContainerRows.Stored(Scalar.DateTimeOffset, new DateTimeOffset(2023, 12, 31, 10, 0, 0, TimeSpan.Zero), new() { S = "2023-12-31T10:00:00Z" }),
        ContainerRows.Stored(Scalar.TimeOnly, new TimeOnly(22, 12, 8), new() { S = "22:12:08" })
    ];

    public static IEnumerable<TheoryDataRow<Action>> MissingValues =>
    [
        ContainerRows.Unreadable(Scalar.String, null),
        ContainerRows.Unreadable(Scalar.String, new() { NULL = true }),
        ContainerRows.Unreadable(Scalar.String, new()),
        ContainerRows.Unreadable(Scalar.Int, null),
        ContainerRows.Unreadable(Scalar.Int, new() { NULL = true })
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
    [InlineData("2023-12-31T10:00:00.0000000Z", DateTimeKind.Utc)]
    [InlineData("2023-12-31T10:00:00.000Z", DateTimeKind.Utc)]
    [InlineData("2023-12-31T10:00:00.0000000", DateTimeKind.Unspecified)]
    public void Unmarshall_DateTime_KeepsKind(string stored, DateTimeKind kind) =>
        Scalar.DateTime.Unmarshall(new() { ["Element"] = new() { S = stored } }).Element.Kind.Should().Be(kind);

    [Theory]
    [MemberData(nameof(OtherPrecisions))]
    public void Unmarshall_TimeWithFewerDecimals_ReadsValue(StoredCase stored) =>
        stored.Unmarshall().Should().Be(stored.Value);

    [Fact]
    public void Marshall_LocalDateTime_IsReadBackAsLocal()
    {
        var local = new DateTime(2023, 12, 31, 10, 0, 0, DateTimeKind.Local);

        var result = Scalar.DateTime.Unmarshall(Scalar.DateTime.Marshall(new(local))).Element;

        result.Should().Be(local);
        result.Kind.Should().Be(DateTimeKind.Local);
    }

    [Fact]
    public void Unmarshall_DateTimeOffset_KeepsOffset() =>
        Scalar.DateTimeOffset.Unmarshall(new() { ["Element"] = new() { S = "2026-01-02T03:04:05.0000000+05:30" } }).Element
            .Should().BeExactly(new DateTimeOffset(2026, 1, 2, 3, 4, 5, new TimeSpan(5, 30, 0)));

    [Fact]
    public void Unmarshall_DateTimeOffsetWithoutOffset_IsReadAsLocal() =>
        Scalar.DateTimeOffset.Unmarshall(new() { ["Element"] = new() { S = "2026-01-02T03:04:05.0000000" } }).Element
            .Should().BeExactly(new DateTimeOffset(new DateTime(2026, 1, 2, 3, 4, 5, DateTimeKind.Local)));

    [Fact]
    public void Unmarshall_DateOnlyInOtherFormat_ReadsValue() =>
        Scalar.DateOnly.Unmarshall(new() { ["Element"] = new() { S = "2023/12/08" } }).Element.Should().Be(new DateOnly(2023, 12, 8));

    [Fact]
    public void Unmarshall_TimeSpanInDotNetFormat_ReadsValue() =>
        Scalar.TimeSpan.Unmarshall(new() { ["Element"] = new() { S = "1.02:03:04" } }).Element.Should().Be(new TimeSpan(1, 2, 3, 4));

    [Theory]
    [MemberData(nameof(UnreadableValues))]
    public void Unmarshall_ValueOfOtherFormat_SaysThatItIsUnreadable(Action unmarshall) =>
        unmarshall.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage("The stored value cannot be converted to the type of the data member.*")
            .Which.MemberName.Should().Be("Element");

    [Theory]
    [MemberData(nameof(UnstorableNumbers))]
    public void Marshall_NumberOutsideRangeOfDynamoDB_ReportsMember(Action marshall) =>
        marshall.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage("The number '*' cannot be stored, because DynamoDB only allows 0 and numbers between 1E-130 and 9.9999999999999999999999999999999999999E+125*")
            .Which.MemberName.Should().Be("Element");

    [Theory]
    [MemberData(nameof(HalvesOfSurrogatePairs))]
    public void Marshall_HalfOfSurrogatePair_ReportsMember(Action marshall) =>
        marshall.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage("The character 'U+*' is half of a surrogate pair and cannot be stored*")
            .Which.MemberName.Should().Be("Element");

    [Theory]
    [InlineData(true)]
    [InlineData(false)]
    public void Marshall_Bool_WritesSeparateValues(bool value) =>
        Scalar.Bool.Marshall(new(value))["Element"].Should().NotBeSameAs(Scalar.Bool.Marshall(new(value))["Element"]);

    [Theory]
    [MemberData(nameof(MissingValues))]
    public void Unmarshall_RequiredMemberWithoutValue_SaysThatItIsNull(Action unmarshall) =>
        unmarshall.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage("The value is null or missing*")
            .Which.MemberName.Should().Be("Element");

    [Fact]
    public void Unmarshall_RequiredMemberWithNullAttributeValue_SaysThatItIsNull()
    {
        var act = () => Scalar.String.Unmarshall(new() { ["Element"] = null! });

        act.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage("The value is null or missing*")
            .Which.MemberName.Should().Be("Element");
    }

    [Fact]
    public void Marshall_RequiredMemberIsNull_SaysThatItIsNull()
    {
        var act = () => Scalar.String.Marshall(new(null!));

        act.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage("The value is null or missing*")
            .Which.MemberName.Should().Be("Element");
    }

    [Fact]
    public void Marshall_NullEntity_ThrowsArgumentNullException()
    {
        var act = () => Scalar.Int.Marshall(null!);

        act.Should().ThrowExactly<ArgumentNullException>().WithParameterName("entity");
    }

    [Fact]
    public void Unmarshall_NullAttributeValues_ThrowsArgumentNullException()
    {
        var act = () => Scalar.Int.Unmarshall(null!);

        act.Should().ThrowExactly<ArgumentNullException>();
    }
}

[DynamoDBMarshaller(EntityType = typeof(Container<bool>), AccessName = "Bool")]
[DynamoDBMarshaller(EntityType = typeof(Container<byte>), AccessName = "Byte")]
[DynamoDBMarshaller(EntityType = typeof(Container<sbyte>), AccessName = "SByte")]
[DynamoDBMarshaller(EntityType = typeof(Container<short>), AccessName = "Short")]
[DynamoDBMarshaller(EntityType = typeof(Container<ushort>), AccessName = "UShort")]
[DynamoDBMarshaller(EntityType = typeof(Container<int>), AccessName = "Int")]
[DynamoDBMarshaller(EntityType = typeof(Container<uint>), AccessName = "UInt")]
[DynamoDBMarshaller(EntityType = typeof(Container<long>), AccessName = "Long")]
[DynamoDBMarshaller(EntityType = typeof(Container<ulong>), AccessName = "ULong")]
[DynamoDBMarshaller(EntityType = typeof(Container<float>), AccessName = "Float")]
[DynamoDBMarshaller(EntityType = typeof(Container<double>), AccessName = "Double")]
[DynamoDBMarshaller(EntityType = typeof(Container<double?>), AccessName = "NullableDouble")]
[DynamoDBMarshaller(EntityType = typeof(Container<decimal>), AccessName = "Decimal")]
[DynamoDBMarshaller(EntityType = typeof(Container<char>), AccessName = "Char")]
[DynamoDBMarshaller(EntityType = typeof(Container<char?>), AccessName = "NullableChar")]
[DynamoDBMarshaller(EntityType = typeof(Container<string>), AccessName = "String")]
[DynamoDBMarshaller(EntityType = typeof(Container<Guid>), AccessName = "Guid")]
[DynamoDBMarshaller(EntityType = typeof(Container<MemoryStream>), AccessName = "MemoryStream")]
[DynamoDBMarshaller(EntityType = typeof(Container<DateOnly>), AccessName = "DateOnly")]
[DynamoDBMarshaller(EntityType = typeof(Container<TimeOnly>), AccessName = "TimeOnly")]
[DynamoDBMarshaller(EntityType = typeof(Container<DateTime>), AccessName = "DateTime")]
[DynamoDBMarshaller(EntityType = typeof(Container<DateTimeOffset>), AccessName = "DateTimeOffset")]
[DynamoDBMarshaller(EntityType = typeof(Container<TimeSpan>), AccessName = "TimeSpan")]
public static partial class Scalar;
