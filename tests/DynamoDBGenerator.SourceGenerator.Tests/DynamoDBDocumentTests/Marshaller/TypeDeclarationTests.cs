using DynamoDBGenerator.Attributes;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller;

public class TypeDeclarationTests
{
    [Fact]
    public void Marshall_RecordStructIsNotReadOnly_RoundTrips()
    {
        var element = new RecordStruct("1") { Count = 2 };
        var marshaller = RecordStruct.RecordStructMarshaller;

        marshaller.Unmarshall(marshaller.Marshall(element)).Should().Be(element);
    }

    [Fact]
    public void Marshall_AttributesOnSeveralParts_GeneratesAllMarshallers()
    {
        var element = new SeveralParts { Name = "1" };

        SeveralParts.First.Marshall(element).Should().BeEquivalentTo(SeveralParts.Second.Marshall(element));
    }
}

[DynamoDBMarshaller]
public partial record struct RecordStruct(string Id)
{
    public int Count { get; set; }
}

[DynamoDBMarshaller(AccessName = "First")]
public partial class SeveralParts
{
    public string? Name { get; set; }
}

[DynamoDBMarshaller(AccessName = "Second")]
public partial class SeveralParts;
