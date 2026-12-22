using DynamoDBGenerator.Attributes;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller;

[DynamoDBMarshaller]
public partial class TrackerNameClashTests
{
    public string? TrackerNameClashTestsNames { get; set; }
    public string? TrackerNameClashTestsValues { get; set; }
    public Nested? Child { get; set; }

    private static readonly TrackerNameClashTests Element = new()
    {
        TrackerNameClashTestsNames = "1",
        TrackerNameClashTestsValues = "2",
        Child = new Nested { NestedNames = "3", NestedValues = "4" }
    };

    [Fact]
    public void Marshall_PropertiesNamedLikeTrackers_RoundTrips()
    {
        var result = TrackerNameClashTestsMarshaller.Unmarshall(TrackerNameClashTestsMarshaller.Marshall(Element));

        result.Should().BeEquivalentTo(Element);
    }

    [Fact]
    public void AttributeExpressionValueTracker_PropertiesNamedLikeTrackers_TracksAccessedValues()
    {
        var tracker = TrackerNameClashTestsMarshaller.AttributeExpressionValueTracker();

        string[] accessed = [tracker.TrackerNameClashTestsNames, tracker.Child.NestedValues];

        ((IAttributeExpressionValueTracker<TrackerNameClashTests>)tracker).AccessedValues(Element)
            .ToDictionary(x => x.Key, x => x.Value.S)
            .Should().BeEquivalentTo(new Dictionary<string, string?>
            {
                [accessed[0]] = "1",
                [accessed[1]] = "4"
            });
    }

    public class Nested
    {
        public string? NestedNames { get; set; }
        public string? NestedValues { get; set; }
    }
}
