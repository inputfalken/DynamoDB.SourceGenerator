using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Options;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller;

[DynamoDBMarshaller(EntityType = typeof(Named), AccessName = "event")]
[DynamoDBMarshaller(EntityType = typeof(Named), AccessName = "@class")]
[DynamoDBMarshaller(EntityType = typeof(Named), AccessName = "@First")]
[DynamoDBMarshaller(EntityType = typeof(Named), AccessName = " Second ")]
public partial class AccessNameTests
{
    [Fact]
    public void AccessName_NotAPlainIdentifier_NamesProperty()
    {
        GetType().GetProperties().Select(x => x.Name).Should().Equal("event", "class", "First", "Second");
    }

    [Fact]
    public void DefaultName_SameAsHost_GetsPrefix()
    {
        NamedMarshaller.GeneratedNamedMarshaller.Marshall(new Named { Name = "1" })["Name"].S.Should().Be("1");
    }

    [Fact]
    public void DefaultName_HostHasOverload_KeepsName()
    {
        NamedRepository.NamedMarshaller("1").Marshall(new Named { Name = "2" })["Name"].S.Should().Be("2");
    }
}

public class Named
{
    public string? Name { get; set; }
}

[DynamoDBMarshaller(EntityType = typeof(Named))]
public partial class NamedMarshaller;

[DynamoDbMarshallerOptions(Converters = typeof(Converters))]
[DynamoDBMarshaller(EntityType = typeof(Named))]
public partial class NamedRepository
{
    public static IDynamoDBMarshaller<Named, Named, NamedNames, NamedValues> NamedMarshaller(string dependency) =>
        NamedMarshaller(new MarshallerOptions(new Converters(dependency)));

    public class Converters(string dependency) : AttributeValueConverters
    {
        public string Dependency { get; } = dependency;
    }
}
