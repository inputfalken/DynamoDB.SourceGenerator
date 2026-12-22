using DynamoDBGenerator.Attributes;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller;

public class InheritedMarshallerTests
{
    [Fact]
    public void Marshall_BaseTypeHasMarshaller_RoundTrips()
    {
        var element = new Dog { Name = "1", Tag = new AnimalTag { Id = "2" }, Breed = "3" };

        Dog.Marshaller.Unmarshall(Dog.Marshaller.Marshall(element)).Should().BeEquivalentTo(element);
    }
}

[DynamoDBMarshaller(AccessName = "Marshaller")]
public partial class Animal
{
    public string? Name { get; set; }
    public AnimalTag? Tag { get; set; }
}

[DynamoDBMarshaller(AccessName = "Marshaller")]
public partial class Dog : Animal
{
    public string? Breed { get; set; }
}

public class AnimalTag
{
    public string? Id { get; set; }
}
