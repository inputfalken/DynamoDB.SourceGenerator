using DynamoDBGenerator.Attributes;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller.Generics;

[DynamoDBMarshaller]
public partial class NullableTypeParameterTests
{
    public Versioned<int> Number { get; set; } = new();
    public Versioned<string> Text { get; set; } = new();
    public Versioned<int?> OptionalNumber { get; set; } = new();

    [Fact]
    public void Marshall_NullableTypeParameter_RoundTrips()
    {
        var element = new NullableTypeParameterTests
        {
            Number = new Versioned<int> { Value = 1, Previous = [2, 3] },
            Text = new Versioned<string> { Value = "4", Previous = ["5", null] },
            OptionalNumber = new Versioned<int?> { Previous = [6, null] }
        };

        NullableTypeParameterTestsMarshaller
            .Unmarshall(NullableTypeParameterTestsMarshaller.Marshall(element))
            .Should()
            .BeEquivalentTo(element);
    }

    public class Versioned<T>
    {
        public T? Value { get; set; }
        public List<T?> Previous { get; set; } = [];
        public List<T>? Next { get; set; }
    }
}
