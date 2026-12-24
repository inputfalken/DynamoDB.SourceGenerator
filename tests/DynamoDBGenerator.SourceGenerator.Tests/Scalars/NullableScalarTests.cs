using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Exceptions;

namespace DynamoDBGenerator.SourceGenerator.Tests.Scalars;

[DynamoDBMarshaller(EntityType = typeof(NullableScalars))]
public sealed partial class NullableScalarTests
{
    private static readonly MemoryStream Bytes = new([1, 2]);

    private static readonly NullableScalars AllSet = new()
    {
        Bool = false,
        Byte = 1,
        SByte = -1,
        Short = -2,
        UShort = 2,
        Int = 0,
        UInt = 3,
        Long = -4,
        ULong = 4,
        Float = 0.5f,
        Double = 1.5,
        Decimal = 2.5m,
        Char = 'A',
        String = "Hey",
        Guid = new Guid("0f8fad5b-d9cb-469f-a165-70867728950e"),
        MemoryStream = Bytes,
        DateOnly = new DateOnly(2023, 12, 8),
        TimeOnly = new TimeOnly(22, 12, 8),
        DateTime = new DateTime(2023, 12, 31, 10, 0, 0, DateTimeKind.Utc),
        DateTimeOffset = new DateTimeOffset(2023, 12, 31, 10, 0, 0, TimeSpan.Zero),
        TimeSpan = new TimeSpan(1, 0, 0, 0),
        Enum = DayOfWeek.Friday
    };

    private static readonly Dictionary<string, AttributeValue> AllSetAttributes = new()
    {
        ["Bool"] = new() { BOOL = false },
        ["Byte"] = new() { N = "1" },
        ["SByte"] = new() { N = "-1" },
        ["Short"] = new() { N = "-2" },
        ["UShort"] = new() { N = "2" },
        ["Int"] = new() { N = "0" },
        ["UInt"] = new() { N = "3" },
        ["Long"] = new() { N = "-4" },
        ["ULong"] = new() { N = "4" },
        ["Float"] = new() { N = "0.5" },
        ["Double"] = new() { N = "1.5" },
        ["Decimal"] = new() { N = "2.5" },
        ["Char"] = new() { S = "A" },
        ["String"] = new() { S = "Hey" },
        ["Guid"] = new() { S = "0f8fad5b-d9cb-469f-a165-70867728950e" },
        ["MemoryStream"] = new() { B = Bytes },
        ["DateOnly"] = new() { S = "2023-12-08" },
        ["TimeOnly"] = new() { S = "22:12:08.0000000" },
        ["DateTime"] = new() { S = "2023-12-31T10:00:00.0000000Z" },
        ["DateTimeOffset"] = new() { S = "2023-12-31T10:00:00.0000000+00:00" },
        ["TimeSpan"] = new() { S = "P1D" },
        ["Enum"] = new() { N = "5" }
    };

    [Fact]
    public void Marshall_MembersAreSet_WritesEveryMember() =>
        NullableScalarsMarshaller.Marshall(AllSet).Should().BeEquivalentTo(AllSetAttributes);

    [Fact]
    public void Unmarshall_MembersAreStored_ReadsEveryMember() =>
        NullableScalarsMarshaller.Unmarshall(AllSetAttributes).Should().Be(AllSet);

    [Fact]
    public void Marshall_MembersAreNull_LeavesThemOut() =>
        NullableScalarsMarshaller.Marshall(new()).Should().BeEmpty();

    [Fact]
    public void Unmarshall_KeysAreMissing_ReadsNull() =>
        NullableScalarsMarshaller.Unmarshall([]).Should().Be(new NullableScalars());

    [Fact]
    public void Unmarshall_NullableIntWithEmptyAttributeValue_ReportsMember()
    {
        var act = () => NullableScalarsMarshaller.Unmarshall(new() { ["Int"] = new() });

        act.Should().ThrowExactly<DynamoDBMarshallingException>().Which.MemberName.Should().Be("Int");
    }

    public sealed record NullableScalars
    {
        public bool? Bool { get; init; }
        public byte? Byte { get; init; }
        public sbyte? SByte { get; init; }
        public short? Short { get; init; }
        public ushort? UShort { get; init; }
        public int? Int { get; init; }
        public uint? UInt { get; init; }
        public long? Long { get; init; }
        public ulong? ULong { get; init; }
        public float? Float { get; init; }
        public double? Double { get; init; }
        public decimal? Decimal { get; init; }
        public char? Char { get; init; }
        public string? String { get; init; }
        public Guid? Guid { get; init; }
        public MemoryStream? MemoryStream { get; init; }
        public DateOnly? DateOnly { get; init; }
        public TimeOnly? TimeOnly { get; init; }
        public DateTime? DateTime { get; init; }
        public DateTimeOffset? DateTimeOffset { get; init; }
        public TimeSpan? TimeSpan { get; init; }
        public DayOfWeek? Enum { get; init; }
    }
}
