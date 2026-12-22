using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Options;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller;

public class MarshallerOptionsNameClashTests
{
    [Fact]
    public void Marshall_PropertyNamedMarshallerOptions_RoundTrips()
    {
        var element = new DeclaredMarshallerOptions { MarshallerOptions = "1" };
        var marshaller = DeclaredMarshallerOptions.DeclaredMarshallerOptionsMarshaller(
            new DeclaredMarshallerOptions.GeneratedMarshallerOptions(new DeclaredMarshallerOptions.Converters("2")));

        marshaller.Unmarshall(marshaller.Marshall(element)).Should().BeEquivalentTo(element);
    }

    [Fact]
    public void Marshall_InheritedPropertyNamedMarshallerOptions_RoundTrips()
    {
        var element = new InheritedMarshallerOptions { MarshallerOptions = "1" };
        var marshaller = InheritedMarshallerOptions.InheritedMarshallerOptionsMarshaller;

        marshaller.Unmarshall(marshaller.Marshall(element)).Should().BeEquivalentTo(element);
    }
}

[DynamoDbMarshallerOptions(Converters = typeof(Converters))]
[DynamoDBMarshaller]
public partial class DeclaredMarshallerOptions
{
    public string? MarshallerOptions { get; set; }

    public class Converters(string dependency) : AttributeValueConverters
    {
        public string Dependency { get; } = dependency;
    }
}

public class MarshallerOptionsBase
{
    public string? MarshallerOptions { get; set; }
}

[DynamoDBMarshaller]
public partial class InheritedMarshallerOptions : MarshallerOptionsBase;
