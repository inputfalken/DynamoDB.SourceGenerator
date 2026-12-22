using DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller.@namespace;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller;

public class KeywordNameTests
{
    [Fact]
    public void Marshall_TypesNamedLikeKeywords_RoundTrips()
    {
        var element = new @required { Child = new @required.@struct { Name = "1" }, Converted = new @event("2") };

        @required.requiredMarshaller.Unmarshall(@required.requiredMarshaller.Marshall(element)).Should().BeEquivalentTo(element);
    }

    [Fact]
    public void AttributeExpressionNameTracker_TypesNamedLikeKeywords_TracksAccessedNames()
    {
        var tracker = @required.requiredMarshaller.AttributeExpressionNameTracker();

        tracker.Child.Name.Should().Be("#Child.#Name");
    }
}
