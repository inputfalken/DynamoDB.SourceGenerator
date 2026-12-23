using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Options;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller;

public class StructOptionsTests
{
    [Fact]
    public void Marshall_StructWithOptions_UsesOptions()
    {
        var element = new StructWithOptions(DayOfWeek.Friday);
        var attributeValues = StructWithOptions.StructWithOptionsMarshaller.Marshall(element);

        attributeValues["Day"].S.Should().Be("Friday");
        StructWithOptions.StructWithOptionsMarshaller.Unmarshall(attributeValues).Should().Be(element);
    }
}

[DynamoDBMarshaller]
[DynamoDbMarshallerOptions(EnumConversion = EnumConversion.Name)]
public readonly partial record struct StructWithOptions(DayOfWeek Day);
