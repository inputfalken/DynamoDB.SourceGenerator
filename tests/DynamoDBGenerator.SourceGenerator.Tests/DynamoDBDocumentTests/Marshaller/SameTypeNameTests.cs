using DynamoDBGenerator.Attributes;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller;

[DynamoDBMarshaller]
public partial class SameTypeNameTests
{
    public Order.Line? OrderLine { get; set; }
    public Order.Line RequiredLine { get; set; } = new();
    public Invoice.Line? InvoiceLine { get; set; }
    public Page<int>.Cursor? NumberCursor { get; set; }
    public Page<string>.Cursor? TextCursor { get; set; }
    public Page<int>.Row<string>? Row { get; set; }
    public SameTypeNameTestsMarshallerImplementation? Implementation { get; set; }

    private static readonly SameTypeNameTests Element = new()
    {
        OrderLine = new Order.Line { Product = "1" },
        InvoiceLine = new Invoice.Line { Text = "2" },
        NumberCursor = new Page<int>.Cursor { Last = 3 },
        TextCursor = new Page<string>.Cursor { Last = "4" },
        Row = new Page<int>.Row<string> { Value = "6" },
        Implementation = new SameTypeNameTestsMarshallerImplementation { Name = "5" }
    };

    [Fact]
    public void Marshall_TypesWithSameName_RoundTrips()
    {
        var result = SameTypeNameTestsMarshaller.Unmarshall(SameTypeNameTestsMarshaller.Marshall(Element));

        result.Should().BeEquivalentTo(Element);
    }

    [Fact]
    public void AttributeExpressionValueTracker_TypesWithSameName_TracksAccessedValues()
    {
        var tracker = SameTypeNameTestsMarshaller.AttributeExpressionValueTracker();

        string[] accessed = [tracker.OrderLine.Product, tracker.InvoiceLine.Text, tracker.TextCursor.Last];

        ((IAttributeExpressionValueTracker<SameTypeNameTests>)tracker).AccessedValues(Element)
            .ToDictionary(x => x.Key, x => x.Value.S)
            .Should().BeEquivalentTo(new Dictionary<string, string?>
            {
                [accessed[0]] = "1",
                [accessed[1]] = "2",
                [accessed[2]] = "4"
            });
    }

    public class Order
    {
        public class Line
        {
            public string? Product { get; set; }
        }
    }

    public class Invoice
    {
        public class Line
        {
            public string? Text { get; set; }
        }
    }

    public class Page<T>
    {
        public class Cursor
        {
            public T? Last { get; set; }
        }

        public class Row<TValue>
        {
            public TValue? Value { get; set; }
        }
    }
}

public class SameTypeNameTestsMarshallerImplementation
{
    public string? Name { get; set; }
}
