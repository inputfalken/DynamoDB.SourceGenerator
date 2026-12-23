using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Exceptions;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller.Generics.Collections;

[DynamoDBMarshaller(EntityType = typeof(NestedCollections))]
[DynamoDBMarshaller(EntityType = typeof(Comment))]
public partial class ElementNameTests
{
    [Fact]
    public void Marshall_NullInNestedCollections_ReportsPosition()
    {
        var act = () => NestedCollectionsMarshaller.Marshall(new NestedCollections([[], [new() { ["a"] = ["1"], ["b"] = ["2", null!] }]], []));

        act.Should().Throw<DynamoDBMarshallingException>().Which.MemberName.Should().Be("Values[1][0][b][1]");
    }

    [Fact]
    public void Marshall_NullInDeepReplies_ConvertsEachReplyOnce()
    {
        var reads = 0;
        var comment = Enumerable.Range(0, 20).Aggregate(new Comment { ReadText = () => { reads++; return null!; } }, (x, _) => new Comment { Replies = [x] });

        var act = () => CommentMarshaller.Marshall(comment);

        act.Should().Throw<DynamoDBMarshallingException>().Which.MemberName.Should().Be("Text");
        reads.Should().Be(1);
    }

    [Fact]
    public void Unmarshall_NumberInNestedCollections_ReportsPosition()
    {
        var attributeValues = NestedCollectionsMarshaller.Marshall(new NestedCollections([[], [new() { ["a"] = ["1"], ["b"] = ["2", "3"] }]], []));
        attributeValues["Values"].L[1].L[0].M["b"].L[1] = new AttributeValue { N = "3" };

        var act = () => NestedCollectionsMarshaller.Unmarshall(attributeValues);

        act.Should().Throw<DynamoDBMarshallingException>().Which.MemberName.Should().Be("Values[1][0][b][1]");
    }

    [Fact]
    public void Marshall_NullInSequenceThatCanOnlyBeReadOnce_ReportsPosition()
    {
        var elements = new Queue<string>(["1", null!]);

        var act = () => NestedCollectionsMarshaller.Marshall(new NestedCollections([], [ReadOnce()]));

        act.Should().Throw<DynamoDBMarshallingException>().Which.MemberName.Should().Be("Sequences[0][1]");

        IEnumerable<string> ReadOnce()
        {
            while (elements.TryDequeue(out var element))
                yield return element;
        }
    }
}

public record NestedCollections(List<Dictionary<string, List<string>>[]> Values, List<IEnumerable<string>> Sequences);

public class Comment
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
