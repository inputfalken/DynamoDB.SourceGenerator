using DynamoDBGenerator.Attributes;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller;

public class TypeNameClashTests
{
    [Fact]
    public void Marshall_TypesNamedLikeMarshallers_RoundTrips()
    {
        var element = new AttributeValueMarshaller { Child = new AttributeValueUnmarshaller { Name = "1" } };
        var marshaller = AttributeValueMarshaller.AttributeValueMarshallerMarshaller;

        marshaller.Unmarshall(marshaller.Marshall(element)).Should().BeEquivalentTo(element);
    }
}

[DynamoDBMarshaller]
public partial class AttributeValueMarshaller
{
    public AttributeValueUnmarshaller? Child { get; set; }
}

public class AttributeValueUnmarshaller
{
    public string? Name { get; set; }
}
