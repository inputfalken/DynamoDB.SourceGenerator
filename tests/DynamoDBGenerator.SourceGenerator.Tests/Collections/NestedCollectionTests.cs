using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Exceptions;
using DynamoDBGenerator.SourceGenerator.Tests.Support;

namespace DynamoDBGenerator.SourceGenerator.Tests.Collections;

[DynamoDBMarshaller(EntityType = typeof(Container<List<Dictionary<string, List<string>>[]>>), AccessName = "Nested")]
[DynamoDBMarshaller(EntityType = typeof(Container<List<IEnumerable<string>>>), AccessName = "Sequences")]
[DynamoDBMarshaller(EntityType = typeof(Comment))]
public sealed partial class NestedCollectionTests
{
    public static IEnumerable<TheoryDataRow<StoredCase>> Values =>
    [
        ContainerRows.Stored(
            Nested,
            [[], [new() { ["b"] = ["2", "1"], ["a"] = [] }, []]],
            new()
            {
                L =
                [
                    new() { L = [] },
                    new()
                    {
                        L =
                        [
                            new() { M = new() { ["b"] = new() { L = [new() { S = "2" }, new() { S = "1" }] }, ["a"] = new() { L = [] } } },
                            new() { M = [] }
                        ]
                    }
                ]
            }),
        ContainerRows.Stored(
            Sequences,
            [["2", "1"], []],
            new() { L = [new() { L = [new() { S = "2" }, new() { S = "1" }] }, new() { L = [] }] })
    ];

    [Theory]
    [MemberData(nameof(Values))]
    public void Marshall_NestedCollections_WritesEveryLevelInOrder(StoredCase stored) =>
        stored.Marshall().Should().BeEquivalentTo(stored.Attributes);

    [Theory]
    [MemberData(nameof(Values))]
    public void Unmarshall_NestedCollections_ReadsEveryLevelInOrder(StoredCase stored) =>
        stored.Unmarshall().Should().BeEquivalentTo(stored.Value);

    [Fact]
    public void Marshall_NullInNestedCollections_ReportsPathAndReasonOnce()
    {
        var act = () => Nested.Marshall(new([[], [[], new() { ["a"] = ["1"], ["b"] = ["2", null!] }]]));

        act.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage("The value is null or missing, but the data member is not nullable. To allow this, make the data member nullable. (Data member 'Element[1][1][b][1]')")
            .Which.MemberName.Should().Be("Element[1][1][b][1]");
    }

    [Fact]
    public void Marshall_NullInNestedSequence_ReportsPath()
    {
        var act = () => Sequences.Marshall(new([[], ["1", null!]]));

        act.Should().ThrowExactly<DynamoDBMarshallingException>().Which.MemberName.Should().Be("Element[1][1]");
    }

    [Fact]
    public void Unmarshall_UnreadableValueInNestedCollections_ReportsPathAndReasonOnce()
    {
        var act = () => Nested.Unmarshall(new()
        {
            ["Element"] = new()
            {
                L =
                [
                    new() { L = [] },
                    new() { L = [new() { M = [] }, new() { M = new() { ["a"] = new() { L = [] }, ["b"] = new() { L = [new() { S = "2" }, new() { N = "3" }] } } }] }
                ]
            }
        });

        act.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage("The stored value can not be converted to the type of the data member. Correct the stored value, or add a custom converter that can read it. (Data member 'Element[1][1][b][1]')")
            .Which.MemberName.Should().Be("Element[1][1][b][1]");
    }

    [Fact]
    public void Marshall_NullInMemberOfElement_ReportsThatMember()
    {
        var act = () => CommentMarshaller.Marshall(new() { Replies = [new(), new() { ReadText = () => null! }] });

        act.Should().ThrowExactly<DynamoDBMarshallingException>().Which.MemberName.Should().Be("Text");
    }

    [Fact]
    public void Marshall_NullInDeepReply_ConvertsReplyOnce()
    {
        var reads = 0;
        var comment = Enumerable.Range(0, 20).Aggregate(
            new Comment { ReadText = () => { reads++; return null!; } },
            (reply, _) => new() { Replies = [reply] });

        var act = () => CommentMarshaller.Marshall(comment);

        act.Should().ThrowExactly<DynamoDBMarshallingException>();
        reads.Should().Be(1);
    }

    public sealed class Comment
    {
        [DynamoDBIgnore]
        public Func<string> ReadText { get; init; } = () => "Text";

        public string Text
        {
            get => ReadText();
            init => ReadText = () => value;
        }

        public List<Comment> Replies { get; init; } = [];
    }
}
