using System.Text;
using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Converters;
using DynamoDBGenerator.Options;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller.ConverterTests;

[DynamoDBMarshaller(EntityType = typeof(Links))]
[DynamoDBMarshaller(EntityType = typeof(VersionedLink))]
[DynamoDBMarshaller(EntityType = typeof(Title))]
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
    public void Marshall_ConverterExtendsOtherConverter_UsesItsOwnInterface()
    {
        var element = new VersionedLink(new Version(1, 2), new Uri("https://example.com/a"));
        var attributeValues = VersionedLinkMarshaller.Marshall(element);

        attributeValues["Version"].S.Should().Be("1.2");
        VersionedLinkMarshaller.Unmarshall(attributeValues).Should().Be(element);
    }

    [Fact]
    public void Marshall_ConverterInheritsExplicitInterface_UsesConverter()
    {
        var element = new Title(new StringBuilder("a"));
        var attributeValues = TitleMarshaller.Marshall(element);

        attributeValues["Text"].S.Should().Be("a");
        TitleMarshaller.Unmarshall(attributeValues).Text.ToString().Should().Be("a");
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

public record VersionedLink(Version Version, Uri Link);

public record Title(StringBuilder Text);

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

public class VersionConverter : LinkConverter, IReferenceTypeConverter<Version>
{
    public new Version? Read(AttributeValue attributeValue) => Version.Parse(attributeValue.S);

    public AttributeValue Write(Version element) => new() { S = element.ToString() };
}

public abstract class ExplicitConverter : IReferenceTypeConverter<StringBuilder>
{
    StringBuilder? IReferenceTypeConverter<StringBuilder>.Read(AttributeValue attributeValue) => new(attributeValue.S);

    AttributeValue IReferenceTypeConverter<StringBuilder>.Write(StringBuilder element) => new() { S = element.ToString() };
}

public class TextBuilderConverter : ExplicitConverter
{
    public string Read(AttributeValue _) => "Hidden";

    public AttributeValue Write(object _) => new() { S = "Hidden" };
}

public class UnusedConverter : IReferenceTypeConverter<int[,]>
{
    int[,]? IReferenceTypeConverter<int[,]>.Read(AttributeValue attributeValue) => null;

    AttributeValue IReferenceTypeConverter<int[,]>.Write(int[,] element) => new();
}

public class LinkConverters : AttributeValueConverters
{
    public LinkConverter LinkConverter { get; } = new();
    public VersionConverter VersionConverter { get; } = new();
    public TextBuilderConverter TextBuilderConverter { get; } = new();
    public UnusedConverter UnusedConverter { get; } = new();
}
