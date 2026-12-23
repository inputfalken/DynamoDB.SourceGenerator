using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Options;
using DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller.Asserters;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller.ConverterTests;

[DynamoDbMarshallerOptions(Converters = typeof(Converters))]
[DynamoDBMarshaller(EntityType = typeof(Container<DateTime>))]
public partial class HideDefaultConverterTests : RecordMarshalAsserter<DateTime>
{
    public HideDefaultConverterTests() :
        base(new[] { new DateTime(2023, 12, 31, 0, 0, 0, DateTimeKind.Utc), new DateTime(2023, 12, 30, 0, 0, 0, DateTimeKind.Utc) },
            OverrideDefaultConverterTests.UnixEpochDateTimeConverter.WriteImplementation)
    {
    }

    protected override Container<DateTime> UnmarshallImplementation(Dictionary<string, AttributeValue> attributeValues)
    {
        return ContainerMarshaller.Unmarshall(attributeValues);
    }

    protected override Dictionary<string, AttributeValue> MarshallImplementation(Container<DateTime> element)
    {
        return ContainerMarshaller.Marshall(element);
    }

    public class Converters : AttributeValueConverters
    {
        public new OverrideDefaultConverterTests.UnixEpochDateTimeConverter DateTimeConverter { get; } = new();
    }
}
