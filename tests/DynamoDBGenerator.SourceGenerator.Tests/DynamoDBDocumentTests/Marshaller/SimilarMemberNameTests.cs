using DynamoDBGenerator.Attributes;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller;

[DynamoDBMarshaller]
public partial class SimilarMemberNameTests
{
    public string? Name { get; set; }
    public string? name { get; set; }
    public string? _name { get; set; }

    private static readonly SimilarMemberNameTests Element = new() { Name = "1", name = "2", _name = "3" };

    [Fact]
    public void Marshall_SimilarMemberNames_RoundTrips()
    {
        var result = SimilarMemberNameTestsMarshaller.Unmarshall(SimilarMemberNameTestsMarshaller.Marshall(Element));

        result.Should().BeEquivalentTo(Element);
    }

    [Fact]
    public void AttributeExpressionValueTracker_SimilarMemberNames_TracksAccessedValues()
    {
        var tracker = SimilarMemberNameTestsMarshaller.AttributeExpressionValueTracker();

        string[] accessed = [tracker.Name, tracker.name, tracker._name];

        ((IAttributeExpressionValueTracker<SimilarMemberNameTests>)tracker).AccessedValues(Element)
            .ToDictionary(x => x.Key, x => x.Value.S)
            .Should().BeEquivalentTo(new Dictionary<string, string?>
            {
                [accessed[0]] = "1",
                [accessed[1]] = "2",
                [accessed[2]] = "3"
            });
    }
}
