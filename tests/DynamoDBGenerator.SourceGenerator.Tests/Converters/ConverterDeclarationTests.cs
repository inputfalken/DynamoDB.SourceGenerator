using Amazon.DynamoDBv2.DocumentModel;
using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Converters;
using DynamoDBGenerator.Options;
using DynamoDBGenerator.SourceGenerator.Tests.Support;

namespace DynamoDBGenerator.SourceGenerator.Tests.Converters;

public sealed class ConverterDeclarationTests
{
    public static IEnumerable<TheoryDataRow<StoredCase>> Values =>
    [
        ContainerRows.Stored(DeclaredConverter.InheritedInterface, new Uri("https://example.com/a"), new() { S = "https://example.com/a" }),
        ContainerRows.Stored(DeclaredConverter.OwnInterfaceNextToInherited, new Version(1, 2), new() { S = "1.2" }),
        ContainerRows.Stored(DeclaredConverter.HiddenExplicitInterface, new Title("a"), new() { S = "a" }),
        ContainerRows.Stored(DeclaredConverter.HiddenPublicMethods, new Code("a"), new() { S = "a" }),
        ContainerRows.Stored(DeclaredConverter.TypeWithUnsupportedMember, new Email("a@example.com"), new() { S = "a@example.com" }),
        ContainerRows.Stored(DeclaredConverter.NullableElements, [null, new Uri("https://example.com/a")], new() { L = [new() { NULL = true }, new() { S = "https://example.com/a" }] }),
        ContainerRows.Stored(ConverterMember.Field, new Uri("https://example.com/a"), new() { S = "https://example.com/a" }),
        ContainerRows.Stored(ConverterMember.InternalProperty, new Title("a"), new() { S = "a" })
    ];

    [Theory]
    [MemberData(nameof(Values))]
    public void Marshall_ValueWithConverter_WritesAttributeOfConverter(StoredCase stored) =>
        stored.Marshall().Should().BeEquivalentTo(stored.Attributes);

    [Theory]
    [MemberData(nameof(Values))]
    public void Unmarshall_AttributeOfConverter_ReadsValue(StoredCase stored) =>
        stored.Unmarshall().Should().BeEquivalentTo(stored.Value);

    [Fact]
    public void Unmarshall_NullStored_DoesNotCallConverter() =>
        DeclaredConverter.NullableLink.Unmarshall(new() { ["Element"] = new() { NULL = true } }).Element.Should().BeNull();

    public sealed record Title(string Text);

    public sealed record Code(string Text);

    public sealed record Email([property: DynamoDBProperty(typeof(EmailConverter))] string Value);

    public abstract class TextConverter<T> : IReferenceTypeConverter<T> where T : class
    {
        public T? Read(AttributeValue attributeValue) => Parse(attributeValue.S);

        public AttributeValue Write(T element) => new() { S = element.ToString() };

        protected abstract T Parse(string text);
    }

    public class LinkConverter : TextConverter<Uri>
    {
        protected override Uri Parse(string text) => new(text);
    }

    public sealed class VersionConverter : LinkConverter, IReferenceTypeConverter<Version>
    {
        public new Version? Read(AttributeValue attributeValue) => Version.Parse(attributeValue.S);

        public AttributeValue Write(Version element) => new() { S = element.ToString() };
    }

    public abstract class ExplicitTitleConverter : IReferenceTypeConverter<Title>
    {
        Title? IReferenceTypeConverter<Title>.Read(AttributeValue attributeValue) => new(attributeValue.S);

        AttributeValue IReferenceTypeConverter<Title>.Write(Title element) => new() { S = element.Text };
    }

    public sealed class HidingTitleConverter : ExplicitTitleConverter
    {
        public string Read(AttributeValue _) => "Hidden";

        public AttributeValue Write(object _) => new() { S = "Hidden" };
    }

    public class CodeConverter : IReferenceTypeConverter<Code>
    {
        public Code? Read(AttributeValue attributeValue) => new(attributeValue.S);

        public AttributeValue Write(Code element) => new() { S = element.Text };
    }

    public sealed class HidingCodeConverter : CodeConverter
    {
        public new Code Read(AttributeValue _) => new("Hidden");

        public new AttributeValue Write(Code _) => new() { S = "Hidden" };
    }

    public sealed class EmailConverter : IReferenceTypeConverter<Email>, IPropertyConverter
    {
        public Email? Read(AttributeValue attributeValue) => new(attributeValue.S);

        public AttributeValue Write(Email element) => new() { S = element.Value };

        public DynamoDBEntry ToEntry(object value) => new Primitive((string)value);

        public object FromEntry(DynamoDBEntry entry) => entry.AsString();
    }

    public sealed class GridConverter : IReferenceTypeConverter<int[,]>
    {
        int[,]? IReferenceTypeConverter<int[,]>.Read(AttributeValue attributeValue) => null;

        AttributeValue IReferenceTypeConverter<int[,]>.Write(int[,] element) => new();
    }

    public sealed class DeclaredConverters : AttributeValueConverters
    {
        public LinkConverter LinkConverter { get; } = new();
        public VersionConverter VersionConverter { get; } = new();
        public HidingTitleConverter TitleConverter { get; } = new();
        public HidingCodeConverter CodeConverter { get; } = new();
        public EmailConverter EmailConverter { get; } = new();
        public GridConverter UnusedConverterOfUnsupportedType { get; } = new();
    }

    public sealed class MemberConverters
    {
        public readonly LinkConverter LinkConverter = new();
        internal HidingTitleConverter TitleConverter { get; } = new();
    }
}

[DynamoDbMarshallerOptions(Converters = typeof(ConverterDeclarationTests.DeclaredConverters))]
[DynamoDBMarshaller(EntityType = typeof(Container<Uri>), AccessName = "InheritedInterface")]
[DynamoDBMarshaller(EntityType = typeof(Container<Version>), AccessName = "OwnInterfaceNextToInherited")]
[DynamoDBMarshaller(EntityType = typeof(Container<ConverterDeclarationTests.Title>), AccessName = "HiddenExplicitInterface")]
[DynamoDBMarshaller(EntityType = typeof(Container<ConverterDeclarationTests.Code>), AccessName = "HiddenPublicMethods")]
[DynamoDBMarshaller(EntityType = typeof(Container<ConverterDeclarationTests.Email>), AccessName = "TypeWithUnsupportedMember")]
[DynamoDBMarshaller(EntityType = typeof(Container<List<Uri?>>), AccessName = "NullableElements")]
[DynamoDBMarshaller(EntityType = typeof(Container<Uri?>), AccessName = "NullableLink")]
public static partial class DeclaredConverter;

[DynamoDbMarshallerOptions(Converters = typeof(ConverterDeclarationTests.MemberConverters))]
[DynamoDBMarshaller(EntityType = typeof(Container<Uri>), AccessName = "Field")]
[DynamoDBMarshaller(EntityType = typeof(Container<ConverterDeclarationTests.Title>), AccessName = "InternalProperty")]
public static partial class ConverterMember;
