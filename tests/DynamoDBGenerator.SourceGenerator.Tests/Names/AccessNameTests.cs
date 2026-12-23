using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Options;
using DynamoDBGenerator.SourceGenerator.Tests.Support;

namespace DynamoDBGenerator.SourceGenerator.Tests.Names;

[DynamoDBMarshaller(EntityType = typeof(Named), AccessName = "event")]
[DynamoDBMarshaller(EntityType = typeof(Named), AccessName = "@class")]
[DynamoDBMarshaller(EntityType = typeof(Named), AccessName = "@First")]
[DynamoDBMarshaller(EntityType = typeof(Named), AccessName = " Second ")]
public sealed partial class AccessNameTests
{
    [Fact]
    public void AccessName_KeywordEscapedOrWithSpaces_NamesProperty() =>
        GetType().GetProperties().Select(x => x.Name).Should().BeEquivalentTo(
            ["event", "class", "First", "Second"],
            x => x.WithoutStrictOrdering()
        );

    [Fact]
    public void DefaultName_GenericTypeOrTuple_LeavesOutTypeArguments() =>
        typeof(DefaultNames).GetProperties().Select(x => x.Name).Should().BeEquivalentTo(
            ["ContainerMarshaller", "ValueTupleMarshaller"],
            x => x.WithoutStrictOrdering()
        );

    [Fact]
    public void DefaultName_SameAsHost_GetsPrefix() =>
        NamedMarshaller.GeneratedNamedMarshaller
            .Marshall(new("a"))
            .Should()
            .BeEquivalentTo(new Dictionary<string, AttributeValue> { ["Name"] = new() { S = "a" } });

    [Fact]
    public void DefaultName_HostHasOverload_KeepsName() =>
        NamedRepository.NamedMarshaller("dependency")
            .Marshall(new("a"))
            .Should()
            .BeEquivalentTo(new Dictionary<string, AttributeValue> { ["Name"] = new() { S = "a" } });
}

public sealed record Named(string? Name);

[DynamoDBMarshaller(EntityType = typeof(Container<int>))]
[DynamoDBMarshaller(EntityType = typeof((string Name, int Count)))]
public sealed partial class DefaultNames;

[DynamoDBMarshaller(EntityType = typeof(Named))]
public sealed partial class NamedMarshaller;

[DynamoDbMarshallerOptions(Converters = typeof(Converters))]
[DynamoDBMarshaller(EntityType = typeof(Named))]
public sealed partial class NamedRepository
{
    public static IDynamoDBMarshaller<Named, Named, NamedNames, NamedValues> NamedMarshaller(string dependency) =>
        NamedMarshaller(new MarshallerOptions(new Converters(dependency)));

    public sealed class Converters(string dependency) : AttributeValueConverters
    {
        public string Dependency { get; } = dependency;
    }
}
