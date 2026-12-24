using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Exceptions;

namespace DynamoDBGenerator.SourceGenerator.Tests.Objects;

[DynamoDBMarshaller(EntityType = typeof(Required))]
[DynamoDBMarshaller(EntityType = typeof(Optional))]
[DynamoDBMarshaller(EntityType = typeof(WithoutAnnotations))]
public sealed partial class MissingValueTests
{
    private static Dictionary<string, AttributeValue> RequiredAttributes => new()
    {
        ["Text"] = new() { S = "1" },
        ["Number"] = new() { N = "2" },
        ["Groups"] = new() { M = new() { ["3"] = new() { L = [new() { N = "4" }] } } },
        ["renamed"] = new() { S = "5" }
    };

    public static TheoryData<string, string> RequiredMembers => new()
    {
        { "Text", "Text" },
        { "Number", "Number" },
        { "Groups", "Groups" },
        { "renamed", "Renamed" }
    };

    [Theory]
    [MemberData(nameof(RequiredMembers))]
    public void Unmarshall_RequiredKeyIsMissing_ReportsMemberAsNull(string attributeName, string memberName)
    {
        var attributes = RequiredAttributes;
        attributes.Remove(attributeName);

        var act = () => RequiredMarshaller.Unmarshall(attributes);

        act.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage($"The value is null or missing, but the data member is not nullable. To allow this, make the data member nullable. (Data member '{memberName}')")
            .Which.MemberName.Should().Be(memberName);
    }

    [Theory]
    [MemberData(nameof(RequiredMembers))]
    public void Unmarshall_RequiredAttributeWithoutValue_ReportsMemberAsNull(string attributeName, string memberName)
    {
        var act = () => RequiredMarshaller.Unmarshall(new(RequiredAttributes) { [attributeName] = new() });

        act.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage("The value is null or missing*")
            .Which.MemberName.Should().Be(memberName);
    }

    [Theory]
    [MemberData(nameof(RequiredMembers))]
    public void Unmarshall_RequiredAttributeIsNull_ReportsMemberAsNull(string attributeName, string memberName)
    {
        var act = () => RequiredMarshaller.Unmarshall(new(RequiredAttributes) { [attributeName] = new() { NULL = true } });

        act.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage("The value is null or missing*")
            .Which.MemberName.Should().Be(memberName);
    }

    [Theory]
    [InlineData(null, "5", "Text")]
    [InlineData("1", null, "Renamed")]
    public void Marshall_RequiredMemberIsNull_ReportsMember(string? text, string? renamed, string memberName)
    {
        var act = () => RequiredMarshaller.Marshall(new(text!, 2, Array.Empty<int>().ToLookup(_ => ""), renamed!));

        act.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage($"The value is null or missing, but the data member is not nullable. To allow this, make the data member nullable. (Data member '{memberName}')")
            .Which.MemberName.Should().Be(memberName);
    }

    [Fact]
    public void Unmarshall_AttributeWithoutValueForNullableString_ReturnsNull() =>
        OptionalMarshaller.Unmarshall(new() { ["Text"] = new() }).Should().Be(new Optional(null));

    [Fact]
    public void Marshall_NullInMembersWithoutNullableContext_IsLeftOut() =>
        WithoutAnnotationsMarshaller
            .Marshall(new() { Text = null, Tuple = (1, null) })
            .Should()
            .BeEquivalentTo(new Dictionary<string, AttributeValue>
            {
                ["Tuple"] = new() { M = new() { ["Number"] = new() { N = "1" } } }
            });

    [Fact]
    public void Unmarshall_MissingValuesWithoutNullableContext_ReturnsNull() =>
        WithoutAnnotationsMarshaller
            .Unmarshall(new() { ["Tuple"] = new() { M = new() { ["Number"] = new() { N = "1" } } } })
            .Should()
            .BeEquivalentTo(new WithoutAnnotations { Text = null, Tuple = (1, null) });

    public sealed record Required(
        string Text,
        int Number,
        ILookup<string, int> Groups,
        [property: DynamoDBProperty("renamed")] string Renamed
    );

    public sealed record Optional(string? Text);

    public sealed class WithoutAnnotations
    {
#nullable disable
        public string Text { get; set; }
        public (int Number, string Text) Tuple { get; set; }
#nullable enable
    }
}
