using System.Runtime.CompilerServices;
using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Extensions;

namespace DynamoDBGenerator.SourceGenerator.Tests.Expressions;

[DynamoDBMarshaller(EntityType = typeof(Item), ArgumentType = typeof(string), AccessName = "String")]
[DynamoDBMarshaller(EntityType = typeof(Item), ArgumentType = typeof(int), AccessName = "Int")]
[DynamoDBMarshaller(EntityType = typeof(Item), ArgumentType = typeof(int?), AccessName = "NullableInt")]
[DynamoDBMarshaller(EntityType = typeof(Item), ArgumentType = typeof(Guid), AccessName = "Guid")]
[DynamoDBMarshaller(EntityType = typeof(Item), ArgumentType = typeof(List<string>), AccessName = "List")]
[DynamoDBMarshaller(EntityType = typeof(Item), ArgumentType = typeof(string[]), AccessName = "Array")]
[DynamoDBMarshaller(EntityType = typeof(Item), ArgumentType = typeof(HashSet<int>), AccessName = "Set")]
[DynamoDBMarshaller(EntityType = typeof(Item), ArgumentType = typeof(Dictionary<string, int>), AccessName = "Dictionary")]
[DynamoDBMarshaller(EntityType = typeof(Item), ArgumentType = typeof(ValueTuple), AccessName = "EmptyTuple")]
[DynamoDBMarshaller(EntityType = typeof(Item), ArgumentType = typeof((string Name, int Count)), AccessName = "Tuple")]
[DynamoDBMarshaller(EntityType = typeof(Item))]
public sealed partial class WholeArgumentTests
{
    public static IEnumerable<TheoryDataRow<Func<IAttributeExpression>, AttributeValue>> Arguments =>
    [
        Row(String, "a", new() { S = "a" }),
        Row(Int, 2, new() { N = "2" }),
        Row(NullableInt, 2, new() { N = "2" }),
        Row(NullableInt, null, new() { NULL = true }),
        Row(Guid, new("6f9619ff-8b86-d011-b42d-00c04fc964ff"), new() { S = "6f9619ff-8b86-d011-b42d-00c04fc964ff" }),
        Row(List, ["b", "a"], new() { L = [new() { S = "b" }, new() { S = "a" }] }),
        Row(Array, ["b", "a"], new() { L = [new() { S = "b" }, new() { S = "a" }] }),
        Row(Set, [1], new() { NS = ["1"] }),
        Row(Dictionary, new() { ["a"] = 1 }, new() { M = new() { ["a"] = new() { N = "1" } } }),
        Row(EmptyTuple, default, new() { M = [] }),
        Row(Tuple, ("a", 1), new() { M = new() { ["Name"] = new() { S = "a" }, ["Count"] = new() { N = "1" } } }),
        Row(ItemMarshaller, new("a", 1), new() { M = new() { ["Id"] = new() { S = "a" }, ["Count"] = new() { N = "1" } } })
    ];

    [Theory]
    [MemberData(nameof(Arguments))]
    public void ToAttributeExpression_WholeArgument_IsOneValue(Func<IAttributeExpression> createExpression, AttributeValue value)
    {
        var expression = createExpression();

        expression.Expressions.Should().Equal("#Id = :p1");
        expression.Values.Should().BeEquivalentTo(new Dictionary<string, AttributeValue> { [":p1"] = value });
    }

    private static TheoryDataRow<Func<IAttributeExpression>, AttributeValue> Row<TArgument, TNames, TValues>(
        IDynamoDBMarshaller<Item, TArgument, TNames, TValues> marshaller,
        TArgument argument,
        AttributeValue value,
        [CallerArgumentExpression(nameof(marshaller))] string marshallerText = "",
        [CallerArgumentExpression(nameof(argument))] string argumentText = ""
    )
        where TNames : IAttributeExpressionNameTracker
        where TValues : IAttributeExpressionValueTracker<TArgument> =>
        new(() => marshaller.ToAttributeExpression(argument, (_, y) => $"#Id = {y}"), value) { Label = $"{marshallerText}: {argumentText}" };

    public sealed record Item(string Id, int Count);
}
