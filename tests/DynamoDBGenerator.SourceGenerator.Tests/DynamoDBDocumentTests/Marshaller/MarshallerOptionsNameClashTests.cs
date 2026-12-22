using Amazon.DynamoDBv2.DataModel;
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

    [Fact]
    public void Marshall_FallbackNameIsTaken_RoundTrips()
    {
        var element = new TakenFallbackName { MarshallerOptions = "1", GeneratedMarshallerOptions = "2" };
        var marshaller = TakenFallbackName.TakenFallbackNameMarshaller;

        marshaller.Unmarshall(marshaller.Marshall(element)).Should().BeEquivalentTo(element);
    }

    [Theory]
    [InlineData(typeof(IgnoredMarshallerOptions), "IgnoredMarshallerOptionsNames")]
    [InlineData(typeof(MarshallerHost), "HostedNames")]
    public void GeneratedTypes_InheritedMemberIsNotMarshalled_KeepNames(Type type, string trackerName)
    {
        type.GetNestedTypes().Select(x => x.Name).Should().Contain(["MarshallerOptions", trackerName]);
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

[DynamoDBMarshaller]
public partial class TakenFallbackName
{
    public string? MarshallerOptions { get; set; }
    public string? GeneratedMarshallerOptions { get; set; }
}

public class IgnoredMarshallerOptionsBase
{
    [DynamoDBIgnore]
    public string? MarshallerOptions { get; set; }

    [DynamoDBIgnore]
    public string? IgnoredMarshallerOptionsNames { get; set; }
}

[DynamoDBMarshaller]
public partial class IgnoredMarshallerOptions : IgnoredMarshallerOptionsBase;

public class Hosted
{
    public string? Name { get; set; }
}

public class MarshallerHostBase
{
    public string? MarshallerOptions { get; set; }
    public string? HostedNames { get; set; }
}

[DynamoDBMarshaller(EntityType = typeof(Hosted))]
public partial class MarshallerHost : MarshallerHostBase;
