using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Exceptions;
using DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller.Asserters;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller.Types;

[DynamoDBMarshaller(EntityType = typeof(Container<char>))]
public partial class CharTests : RecordMarshalAsserter<char>
{
    public CharTests() : base(new[] { 'A', 'C', 'D' }, x => new AttributeValue { S = x.ToString() })
    {
    }

    [Fact]
    public void Unmarshall_EmptyString_ShouldThrow()
    {
        var act = () => ContainerMarshaller.Unmarshall(new Dictionary<string, AttributeValue>
            { { nameof(Container<bool>.Element), new AttributeValue { S = "" } } });
        act.Should().Throw<DynamoDBMarshallingException>();
    }

    [Fact]
    public void Unmarshall_SeveralCharacters_ShouldThrow()
    {
        var act = () => ContainerMarshaller.Unmarshall(new Dictionary<string, AttributeValue> { ["Element"] = new() { S = "AB" } });
        act.Should().Throw<DynamoDBMarshallingException>();
    }

    [Fact]
    public void Unmarshall_Number_ShouldThrow()
    {
        var act = () => ContainerMarshaller.Unmarshall(new Dictionary<string, AttributeValue> { ["Element"] = new() { N = "1" } });
        act.Should().Throw<DynamoDBMarshallingException>();
    }

    protected override Container<char> UnmarshallImplementation(Dictionary<string, AttributeValue> attributeValues)
    {
        return ContainerMarshaller.Unmarshall(attributeValues);
    }

    protected override Dictionary<string, AttributeValue> MarshallImplementation(Container<char> element)
    {
        return ContainerMarshaller.Marshall(element);
    }
}

[DynamoDBMarshaller(EntityType = typeof(Container<char?>))]
public partial class NullableCharTests : RecordMarshalAsserter<char?>
{
    public NullableCharTests() : base(new[] { 'A', 'C', 'D' }.Cast<char?>().Append(null),
        x => x is null ? null : new AttributeValue { S = x.ToString() })
    {
    }

    [Fact]
    public void Unmarshall_EmptyString_ShouldThrow()
    {
        var act = () => ContainerMarshaller.Unmarshall(new Dictionary<string, AttributeValue>
            { { nameof(Container<bool>.Element), new AttributeValue { S = "" } } });
        act.Should().Throw<DynamoDBMarshallingException>();
    }

    [Fact]
    public void Unmarshall_SeveralCharacters_ShouldThrow()
    {
        var act = () => ContainerMarshaller.Unmarshall(new Dictionary<string, AttributeValue> { ["Element"] = new() { S = "AB" } });
        act.Should().Throw<DynamoDBMarshallingException>();
    }

    [Fact]
    public void Unmarshall_Number_ShouldThrow()
    {
        var act = () => ContainerMarshaller.Unmarshall(new Dictionary<string, AttributeValue> { ["Element"] = new() { N = "1" } });
        act.Should().Throw<DynamoDBMarshallingException>();
    }

    protected override Container<char?> UnmarshallImplementation(Dictionary<string, AttributeValue> attributeValues)
    {
        return ContainerMarshaller.Unmarshall(attributeValues);
    }

    protected override Dictionary<string, AttributeValue> MarshallImplementation(Container<char?> element)
    {
        return ContainerMarshaller.Marshall(element);
    }
}