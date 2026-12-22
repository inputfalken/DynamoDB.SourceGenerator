using DynamoDBGenerator.Attributes;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller;

[DynamoDBMarshaller]
public partial class PropertyNameClashTests
{
    public string? Options { get; set; }
    public string? This { get; set; }
    public string? Set { get; set; }
    public string? Event { get; set; }
    public string? Class { get; set; }
    public string? Entity { get; set; }
    public string? DataMember { get; set; }
    public string? AttributeValues { get; set; }
    public string? ___AttributeValueMarshaller___ { get; set; }
    public string? ___AttributeValueUnmarshaller___ { get; set; }
    public string ExceptionHelper { get; set; } = string.Empty;
    public string? MarshallHelper { get; set; }

    private static readonly PropertyNameClashTests Element = new()
    {
        Options = "1",
        This = "2",
        Set = "3",
        Event = "4",
        Class = "5",
        Entity = "6",
        DataMember = "7",
        AttributeValues = "8",
        ___AttributeValueMarshaller___ = "9",
        ___AttributeValueUnmarshaller___ = "10",
        ExceptionHelper = "11",
        MarshallHelper = "12"
    };

    [Fact]
    public void Marshall_PropertiesNamedLikeGeneratedCode_RoundTrips()
    {
        var result = PropertyNameClashTestsMarshaller.Unmarshall(PropertyNameClashTestsMarshaller.Marshall(Element));

        result.Should().BeEquivalentTo(Element);
    }

    [Fact]
    public void AttributeExpressionNameTracker_PropertiesNamedLikeGeneratedCode_TracksAccessedNames()
    {
        var tracker = PropertyNameClashTestsMarshaller.AttributeExpressionNameTracker();

        string[] accessed = [tracker.Options, tracker.This, tracker.Set, tracker.Event];

        ((IAttributeExpressionNameTracker)tracker).AccessedNames().Should().BeEquivalentTo(new Dictionary<string, string>
        {
            [accessed[0]] = nameof(Options),
            [accessed[1]] = nameof(This),
            [accessed[2]] = nameof(Set),
            [accessed[3]] = nameof(Event)
        });
    }

    [Fact]
    public void AttributeExpressionValueTracker_PropertiesNamedLikeGeneratedCode_TracksAccessedValues()
    {
        var tracker = PropertyNameClashTestsMarshaller.AttributeExpressionValueTracker();

        string[] accessed =
        [
            tracker.Options, tracker.This, tracker.Set, tracker.Event, tracker.ExceptionHelper, tracker.MarshallHelper
        ];

        ((IAttributeExpressionValueTracker<PropertyNameClashTests>)tracker).AccessedValues(Element)
            .ToDictionary(x => x.Key, x => x.Value.S)
            .Should().BeEquivalentTo(new Dictionary<string, string?>
            {
                [accessed[0]] = Element.Options,
                [accessed[1]] = Element.This,
                [accessed[2]] = Element.Set,
                [accessed[3]] = Element.Event,
                [accessed[4]] = Element.ExceptionHelper,
                [accessed[5]] = Element.MarshallHelper
            });
    }
}
