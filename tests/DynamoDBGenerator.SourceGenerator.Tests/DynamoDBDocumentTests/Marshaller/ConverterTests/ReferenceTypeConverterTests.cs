using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Converters;
using DynamoDBGenerator.Options;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller.ConverterTests;

[DynamoDBMarshaller(EntityType = typeof(Links))]
[DynamoDbMarshallerOptions(Converters = typeof(LinkConverters))]
public partial class ReferenceTypeConverterTests
{
    [Fact]
    public void Marshall_ConverterInheritsInterface_UsesConverter()
    {
        var uri = new Uri("https://example.com/a");
        var attributeValues = LinksMarshaller.Marshall(new Links(uri, [uri]));

        attributeValues["Link"].S.Should().Be("https://example.com/a");
        LinksMarshaller.Unmarshall(attributeValues).Link.Should().Be(uri);
    }

    [Fact]
    public void Unmarshall_NullInList_IsReadBack()
    {
        LinksMarshaller.Unmarshall(LinksMarshaller.Marshall(new Links(null, [null]))).All.Should().Equal([null]);
    }

    [Fact]
    public void Unmarshall_NullMember_DoesNotCallConverter()
    {
        LinksMarshaller.Unmarshall(new Dictionary<string, AttributeValue> { ["Link"] = new() { NULL = true }, ["All"] = new() { L = [] } }).Link.Should().BeNull();
    }
}

public record Links(Uri? Link, List<Uri?> All);

public abstract class TextConverter<T> : IReferenceTypeConverter<T> where T : class
{
    protected abstract T Parse(string text);

    public T? Read(AttributeValue attributeValue) => Parse(attributeValue.S);

    public AttributeValue Write(T element) => new() { S = element.ToString() };
}

public class LinkConverter : TextConverter<Uri>
{
    protected override Uri Parse(string text) => new(text);
}

public class LinkConverters : AttributeValueConverters
{
    public LinkConverter LinkConverter { get; } = new();
}
