using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Converters;
using DynamoDBGenerator.Options;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller.@namespace;

[DynamoDbMarshallerOptions(Converters = typeof(@params))]
[DynamoDBMarshaller]
public partial class @required
{
    public @struct? Child { get; set; }
    public @event? Converted { get; set; }

    public class @struct
    {
        public string? Name { get; set; }
    }
}

public record @event(string Value);

public class @params : AttributeValueConverters
{
    public EventConverter @default { get; } = new();
}

public class EventConverter : IReferenceTypeConverter<@event>
{
    public @event? Read(AttributeValue attributeValue) => new(attributeValue.S);

    public AttributeValue Write(@event element) => new() { S = element.Value };
}
