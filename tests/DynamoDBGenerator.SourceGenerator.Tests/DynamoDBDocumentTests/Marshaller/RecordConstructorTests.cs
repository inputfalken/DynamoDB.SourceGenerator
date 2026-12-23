using DynamoDBGenerator.Attributes;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller;

public class RecordConstructorTests
{
    [Fact]
    public void Marshall_OtherParametersNamedLikeProperties_RoundTrips()
    {
        var element = new Customer("1") { Name = "2", Home = new Customer.Address("3") };

        Customer.CustomerMarshaller.Unmarshall(Customer.CustomerMarshaller.Marshall(element)).Should().Be(element);
    }

    [Fact]
    public void Marshall_ValueSetBySecondConstructor_RoundTrips()
    {
        var element = new Subscriber("1", 2);

        Subscriber.SubscriberMarshaller.Unmarshall(Subscriber.SubscriberMarshaller.Marshall(element)).Should().Be(element);
    }
}

[DynamoDBMarshaller]
public partial record Subscriber(string Id)
{
    public Subscriber(string Id, int Age) : this(Id) => this.Age = Age;

    public int Age { get; }
}

[DynamoDBMarshaller]
public partial record Customer(string Id)
{
    public string? Name { get; init; }
    public Address? Home { get; init; }

    public string Greet(string Home) => $"{Home} {Name}";

    public record Address(string Name);
}
