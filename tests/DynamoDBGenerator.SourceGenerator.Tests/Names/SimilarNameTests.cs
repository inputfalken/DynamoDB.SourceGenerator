using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Extensions;
using DynamoDBGenerator.SourceGenerator.Tests.Objects;
using DynamoDBGenerator.SourceGenerator.Tests.Support;

namespace DynamoDBGenerator.SourceGenerator.Tests.Names;

public sealed class SimilarNameTests
{
    private static readonly SimilarMembers SimilarMembersElement = new() { Name = "a", name = "b", _name = "c" };

    private static readonly SameTypeNames SameTypeNamesElement = new()
    {
        OrderLine = new() { Product = "a" },
        RequiredLine = new() { Product = "b" },
        InvoiceLine = new() { Text = "c" },
        NumberCursor = new() { Last = 1 },
        TextCursor = new() { Last = "d" },
        Row = new() { Value = "e" },
        Implementation = new() { Name = "f" }
    };

    public static IEnumerable<TheoryDataRow<StoredCase>> Objects =>
    [
        ObjectRows.Stored(
            SimilarMembers.SimilarMembersMarshaller,
            SimilarMembersElement,
            new() { ["Name"] = new() { S = "a" }, ["name"] = new() { S = "b" }, ["_name"] = new() { S = "c" } }
        ),
        ObjectRows.Stored(
            SameTypeNames.SameTypeNamesMarshaller,
            SameTypeNamesElement,
            new()
            {
                ["OrderLine"] = new() { M = new() { ["Product"] = new() { S = "a" } } },
                ["RequiredLine"] = new() { M = new() { ["Product"] = new() { S = "b" } } },
                ["InvoiceLine"] = new() { M = new() { ["Text"] = new() { S = "c" } } },
                ["NumberCursor"] = new() { M = new() { ["Last"] = new() { N = "1" } } },
                ["TextCursor"] = new() { M = new() { ["Last"] = new() { S = "d" } } },
                ["Row"] = new() { M = new() { ["Value"] = new() { S = "e" } } },
                ["Implementation"] = new() { M = new() { ["Name"] = new() { S = "f" } } }
            }
        ),
        ObjectRows.Stored(
            SameNameWithUnderscore.SameNameWithUnderscoreMarshaller,
            new() { First = new() { Number = 1 }, Second = new() { Text = "a" } },
            new()
            {
                ["First"] = new() { M = new() { ["Number"] = new() { N = "1" } } },
                ["Second"] = new() { M = new() { ["Text"] = new() { S = "a" } } }
            }
        ),
        ObjectRows.Stored(
            CollectionNames.CollectionNamesMarshaller,
            new() { Translation = new() { Word = "a", Meaning = 1 }, Workout = new() { Repetitions = 2, Load = 3 } },
            new()
            {
                ["Translation"] = new() { M = new() { ["Word"] = new() { S = "a" }, ["Meaning"] = new() { N = "1" } } },
                ["Workout"] = new() { M = new() { ["Repetitions"] = new() { N = "2" }, ["Load"] = new() { N = "3" } } }
            }
        )
    ];

    [Theory]
    [MemberData(nameof(Objects))]
    public void Marshall_SimilarNames_WritesEachUnderItsOwnName(StoredCase stored) =>
        stored.Marshall().Should().BeEquivalentTo(stored.Attributes);

    [Theory]
    [MemberData(nameof(Objects))]
    public void Unmarshall_SimilarNames_ReadsEachFromItsOwnName(StoredCase stored) =>
        stored.Unmarshall().Should().BeEquivalentTo(stored.Value);

    [Fact]
    public void ToAttributeExpression_SimilarMembers_UsesDifferentPlaceholders()
    {
        var result = SimilarMembers.SimilarMembersMarshaller.ToAttributeExpression(
            SimilarMembersElement,
            (x, y) => $"{x.Name} = {y.Name} AND {x.name} = {y.name} AND {x._name} = {y._name}"
        );

        result.Expressions.Should().Equal("#Name = :p1 AND #name = :p2 AND #_name = :p3");
        result.Names.Should().BeEquivalentTo(new Dictionary<string, string> { ["#Name"] = "Name", ["#name"] = "name", ["#_name"] = "_name" });
        result.Values.Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
        {
            [":p1"] = new() { S = "a" },
            [":p2"] = new() { S = "b" },
            [":p3"] = new() { S = "c" }
        });
    }

    [Fact]
    public void ToAttributeExpression_TypesWithSameName_UsesMembersOfEachType()
    {
        var result = SameTypeNames.SameTypeNamesMarshaller.ToAttributeExpression(
            SameTypeNamesElement,
            (x, y) => $"{x.OrderLine.Product} = {y.OrderLine.Product} AND {x.RequiredLine.Product} = {y.RequiredLine.Product} AND {x.InvoiceLine.Text} = {y.InvoiceLine.Text}",
            (x, y) => $"{x.NumberCursor.Last} = {y.NumberCursor.Last} AND {x.TextCursor.Last} = {y.TextCursor.Last} AND {x.Row.Value} = {y.Row.Value}"
        );

        result.Expressions.Should().Equal(
            "#OrderLine.#Product = :p1 AND #RequiredLine.#Product = :p2 AND #InvoiceLine.#Text = :p3",
            "#NumberCursor.#Last = :p4 AND #TextCursor.#Last = :p5 AND #Row.#Value = :p6"
        );
        result.Values.Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
        {
            [":p1"] = new() { S = "a" },
            [":p2"] = new() { S = "b" },
            [":p3"] = new() { S = "c" },
            [":p4"] = new() { N = "1" },
            [":p5"] = new() { S = "d" },
            [":p6"] = new() { S = "e" }
        });
    }
}

[DynamoDBMarshaller]
public sealed partial class SimilarMembers
{
    public string? Name { get; set; }
    public string? name { get; set; }
    public string? _name { get; set; }
}

[DynamoDBMarshaller]
public sealed partial class SameTypeNames
{
    public Order.Line? OrderLine { get; set; }
    public Order.Line RequiredLine { get; set; } = new();
    public Invoice.Line? InvoiceLine { get; set; }
    public Page<int>.Cursor? NumberCursor { get; set; }
    public Page<string>.Cursor? TextCursor { get; set; }
    public Page<int>.Row<string>? Row { get; set; }
    public SameTypeNamesMarshallerImplementation? Implementation { get; set; }

    public sealed class Order
    {
        public sealed class Line
        {
            public string? Product { get; set; }
        }
    }

    public sealed class Invoice
    {
        public sealed class Line
        {
            public string? Text { get; set; }
        }
    }

    public sealed class Page<T>
    {
        public sealed class Cursor
        {
            public T? Last { get; set; }
        }

        public sealed class Row<TValue>
        {
            public TValue? Value { get; set; }
        }
    }
}

public sealed class SameTypeNamesMarshallerImplementation
{
    public string? Name { get; set; }
}

[DynamoDBMarshaller]
public sealed partial class SameNameWithUnderscore
{
    public A_B.C? First { get; set; }
    public A.B_C? Second { get; set; }

    public sealed class A_B
    {
        public sealed class C
        {
            public int Number { get; set; }
        }
    }

    public sealed class A
    {
        public sealed class B_C
        {
            public string? Text { get; set; }
        }
    }
}

[DynamoDBMarshaller]
public sealed partial class CollectionNames
{
    public Dictionary<string, int>? Translation { get; set; }
    public Exercise<int>? Workout { get; set; }

    public sealed class Dictionary<TWord, TMeaning>
    {
        public TWord? Word { get; set; }
        public TMeaning? Meaning { get; set; }
    }

    public interface ISet
    {
        int Repetitions { get; }
    }

    public sealed class Exercise<TLoad> : ISet
    {
        public int Repetitions { get; set; }
        public TLoad? Load { get; set; }
    }
}
