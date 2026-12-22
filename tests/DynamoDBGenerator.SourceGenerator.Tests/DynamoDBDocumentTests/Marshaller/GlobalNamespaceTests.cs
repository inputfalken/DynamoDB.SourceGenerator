using DynamoDBGenerator.Attributes;

[DynamoDBMarshaller]
public partial class GlobalNamespaceTests
{
    public string? Name { get; set; }

    [Fact]
    public void Marshall_TypeWithoutNamespace_RoundTrips()
    {
        var element = new GlobalNamespaceTests { Name = "1" };

        GlobalNamespaceTestsMarshaller.Unmarshall(GlobalNamespaceTestsMarshaller.Marshall(element)).Should().BeEquivalentTo(element);
    }
}
