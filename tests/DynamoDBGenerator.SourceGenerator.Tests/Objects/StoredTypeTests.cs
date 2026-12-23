using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Exceptions;

namespace DynamoDBGenerator.SourceGenerator.Tests.Objects;

[DynamoDBMarshaller(EntityType = typeof(NullableMembers))]
public sealed partial class StoredTypeTests
{
    public static TheoryData<string> NullableMemberNames =>
    [
        "Text", "Letter", "Number", "Bytes", "List", "Array", "Sequence", "Set", "Numbers", "Dictionary", "Lookup", "Child"
    ];

    public static IEnumerable<TheoryDataRow<string, AttributeValue>> SetsStoredAsOtherTypes =>
    [
        new("Set", new() { S = "1" }) { Label = "Set of strings as S" },
        new("Set", new() { N = "1" }) { Label = "Set of strings as N" },
        new("Set", new() { B = new([1]) }) { Label = "Set of strings as B" },
        new("Set", new() { L = [new() { S = "1" }] }) { Label = "Set of strings as L" },
        new("Set", new() { M = new() { ["1"] = new() { S = "1" } } }) { Label = "Set of strings as M" },
        new("Set", new() { NS = ["1"] }) { Label = "Set of strings as NS" },
        new("Set", new() { BS = [new([1])] }) { Label = "Set of strings as BS" },
        new("Numbers", new() { SS = ["1"] }) { Label = "Set of numbers as SS" }
    ];

    [Theory]
    [MemberData(nameof(NullableMemberNames))]
    public void Unmarshall_NullableMemberStoredAsBool_ReportsMemberAsUnreadable(string name)
    {
        var act = () => NullableMembersMarshaller.Unmarshall(new() { [name] = new() { BOOL = true } });

        act.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage("The stored value can not be converted to the type of the data member.*")
            .Which.MemberName.Should().Be(name);
    }

    [Theory]
    [MemberData(nameof(SetsStoredAsOtherTypes))]
    public void Unmarshall_NullableSetStoredAsOtherType_ReportsMemberAsUnreadable(string name, AttributeValue stored)
    {
        var act = () => NullableMembersMarshaller.Unmarshall(new() { [name] = stored });

        act.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage("The stored value can not be converted to the type of the data member.*")
            .Which.MemberName.Should().Be(name);
    }

    [Theory]
    [MemberData(nameof(NullableMemberNames))]
    public void Unmarshall_NullableMemberStoredAsNull_ReturnsNull(string name) =>
        NullableMembersMarshaller.Unmarshall(new() { [name] = new() { NULL = true } }).Should().Be(new NullableMembers());

    [Fact]
    public void Unmarshall_NullableElementStoredAsOtherType_ReportsPosition()
    {
        var act = () => NullableMembersMarshaller.Unmarshall(new()
        {
            ["List"] = new() { L = [new() { S = "a" }, new() { NULL = true }, new() { N = "1" }] }
        });

        act.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage("The stored value can not be converted to the type of the data member.*")
            .Which.MemberName.Should().Be("List[2]");
    }

    public sealed record NullableMembers(
        string? Text = null,
        char? Letter = null,
        int? Number = null,
        MemoryStream? Bytes = null,
        List<string?>? List = null,
        string[]? Array = null,
        IEnumerable<string>? Sequence = null,
        HashSet<string>? Set = null,
        HashSet<int>? Numbers = null,
        Dictionary<string, string>? Dictionary = null,
        ILookup<string, string>? Lookup = null,
        NumbersByName? Child = null
    );

    public sealed record NumbersByName(ILookup<string, int> Values);
}
