using DynamoDBGenerator.Attributes;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller;

[DynamoDBMarshaller]
[DynamoDBMarshaller(EntityType = typeof(KeywordRecord), AccessName = "KeywordRecordMarshaller")]
[DynamoDBMarshaller(EntityType = typeof(KeywordConstructor), AccessName = "KeywordConstructorMarshaller")]
public partial class LowercaseNameClashTests
{
    public Nested? entity { get; set; }
    public Nested? @class { get; set; }
    public string? @event { get; set; }
    public (string? @new, string? other) Tuple { get; set; }

    private static readonly LowercaseNameClashTests Element = new()
    {
        entity = new Nested { Name = "1" },
        @class = new Nested { Name = "2" },
        @event = "3",
        Tuple = ("4", "5")
    };

    [Fact]
    public void Marshall_LowercaseAndKeywordNames_RoundTrips()
    {
        var result = LowercaseNameClashTestsMarshaller.Unmarshall(LowercaseNameClashTestsMarshaller.Marshall(Element));

        result.Should().BeEquivalentTo(Element);
    }

    [Fact]
    public void Marshall_RecordWithKeywordParameter_RoundTrips()
    {
        var record = new KeywordRecord("1");

        KeywordRecordMarshaller.Unmarshall(KeywordRecordMarshaller.Marshall(record)).Should().Be(record);
    }

    [Fact]
    public void Marshall_ConstructorAssigningKeywordProperty_RoundTrips()
    {
        var result = KeywordConstructorMarshaller.Unmarshall(KeywordConstructorMarshaller.Marshall(new KeywordConstructor("1")));

        result.@event.Should().Be("1");
    }

    [Fact]
    public void AttributeExpressionValueTracker_NestedPropertyNamedEntity_TracksAccessedValues()
    {
        var tracker = LowercaseNameClashTestsMarshaller.AttributeExpressionValueTracker();

        string[] accessed = [tracker.entity.Name, tracker.@class.Name, tracker.@event];

        ((IAttributeExpressionValueTracker<LowercaseNameClashTests>)tracker).AccessedValues(Element)
            .ToDictionary(x => x.Key, x => x.Value.S)
            .Should().BeEquivalentTo(new Dictionary<string, string?>
            {
                [accessed[0]] = "1",
                [accessed[1]] = "2",
                [accessed[2]] = "3"
            });
    }

    public class Nested
    {
        public string? Name { get; set; }
    }

    public record KeywordRecord(string? @event);

    public class KeywordConstructor
    {
        [DynamoDBMarshallerConstructor]
        public KeywordConstructor(string? @event)
        {
            this.@event = @event;
        }

        public string? @event { get; }
    }
}
