using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;

namespace DynamoDBGenerator.SourceGenerator.Tests.Expressions;

[DynamoDBMarshaller(EntityType = typeof(Person))]
[DynamoDBMarshaller(EntityType = typeof(Node))]
[DynamoDBMarshaller(EntityType = typeof(Tuples))]
public sealed partial class ValueTrackerTests
{
    [Fact]
    public void Placeholder_MembersReadInOtherOrder_IsNumberedByFirstRead()
    {
        var values = PersonMarshaller.AttributeExpressionValueTracker();

        values.Home.Street.Should().Be(":p1");
        values.Age.Should().Be(":p2");
        values.Name.Should().Be(":p3");
        values.Home.Street.Should().Be(":p1");
    }

    [Fact]
    public void Placeholder_ManyValues_StaysUnique()
    {
        var placeholders = new List<string>();

        for (var node = NodeMarshaller.AttributeExpressionValueTracker(); placeholders.Count < 300; node = node.Next)
            placeholders.Add(node.First);

        placeholders.Should().Equal(Enumerable.Range(1, 300).Select(x => $":p{x}"));
    }

    [Fact]
    public void AccessedValues_SomeMembersRead_ReturnsTheirValues()
    {
        var values = PersonMarshaller.AttributeExpressionValueTracker();
        string[] placeholders = [values.Home.Street, values.Name];

        placeholders.Should().Equal(":p1", ":p2");
        AccessedValues(values, new Person("Rob", 40, new("Main", "Lund"))).Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
        {
            [":p1"] = new() { S = "Main" },
            [":p2"] = new() { S = "Rob" }
        });
    }

    [Fact]
    public void AccessedValues_SelfReferencingType_ReturnsValuesOfEachLevel()
    {
        var values = NodeMarshaller.AttributeExpressionValueTracker();

        values.Next.Next.First.Should().Be(":p1");
        values.Second.Should().Be(":p2");

        AccessedValues(values, new Node("a", new("b", new("c", null, "d"), "e"), "f")).Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
        {
            [":p1"] = new() { S = "c" },
            [":p2"] = new() { S = "f" }
        });
    }

    [Fact]
    public void AccessedValues_NamedAndUnnamedTuplesOfSameTypes_ReturnsBoth()
    {
        var values = TuplesMarshaller.AttributeExpressionValueTracker();

        values.Unnamed.Item1.Should().Be(":p1");
        values.Named.Item1.Should().Be(":p2");
        values.OtherNames.Count.Should().Be(":p3");

        AccessedValues(values, new Tuples(("a", 1), ("b", 2), ("c", 3))).Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
        {
            [":p1"] = new() { S = "a" },
            [":p2"] = new() { S = "b" },
            [":p3"] = new() { N = "3" }
        });
    }

    private static Dictionary<string, AttributeValue> AccessedValues<T>(IAttributeExpressionValueTracker<T> values, T argument) =>
        values.AccessedValues(argument).ToDictionary();

    public sealed record Person(string Name, int Age, Person.Address Home)
    {
        public sealed record Address(string Street, string City);
    }

    public sealed record Node(string First, Node? Next, string Second);

    public sealed record Tuples((string, int) Unnamed, (string Item1, int Item2) Named, (string Name, int Count) OtherNames);
}
