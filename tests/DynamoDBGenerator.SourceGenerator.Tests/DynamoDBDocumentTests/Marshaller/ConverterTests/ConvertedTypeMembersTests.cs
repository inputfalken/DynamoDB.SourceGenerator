using Amazon.DynamoDBv2.DocumentModel;
using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Converters;
using DynamoDBGenerator.Options;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller.ConverterTests;

[DynamoDbMarshallerOptions(Converters = typeof(Converters))]
[DynamoDBMarshaller]
public partial class ConvertedTypeMembersTests
{
    public Email Address { get; set; } = new("");

    [Fact]
    public void Marshall_MemberOfConvertedTypeIsNotSupported_UsesConverter()
    {
        var element = new ConvertedTypeMembersTests { Address = new Email("1") };

        ConvertedTypeMembersTestsMarshaller.Marshall(element)[nameof(Address)].S.Should().Be("1");
    }

    public class Converters : AttributeValueConverters
    {
        public EmailConverter EmailConverter { get; } = new();
    }

    public class EmailConverter : IReferenceTypeConverter<Email>, IPropertyConverter
    {
        public Email? Read(AttributeValue attributeValue) => new(attributeValue.S);

        public AttributeValue Write(Email element) => new() { S = element.Value };

        public DynamoDBEntry ToEntry(object value) => new Primitive((string)value);

        public object FromEntry(DynamoDBEntry entry) => entry.AsString();
    }

    public class Email(string value)
    {
        [DynamoDBProperty(typeof(EmailConverter))]
        public string Value { get; } = value;
    }
}
