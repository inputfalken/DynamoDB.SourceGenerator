using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Extensions;

namespace DynamoDBGenerator.SourceGenerator.Tests.Extensions;

/// <summary>
/// An expression value always needs an attribute value, so an empty set is written as NULL (DynamoDB cannot store
/// an empty set) and null elements are left out.
/// </summary>
[DynamoDBMarshaller(EntityType = typeof(EntityWithSetsForExpressions), ArgumentType = typeof((HashSet<int> Numbers, HashSet<string?> Tags)), AccessName = "SetSets")]
public partial class SetAttributeExpressionTests
{
    [Fact]
    public void ToAttributeExpression_EmptySet_ValueIsNull()
    {
        var result = SetSets.ToAttributeExpression(
            ([], ["a"]),
            (x, y) => $"SET {x.Numbers} = {y.Numbers}");

        result.Expressions.Should().SatisfyRespectively(x => x.Should().Be("SET #Numbers = :p1"));
        result.Values.Should().SatisfyRespectively(x =>
        {
            x.Key.Should().Be(":p1");
            x.Value.NULL.Should().BeTrue();
        });
    }

    [Fact]
    public void ToAttributeExpression_SetWithNullElements_LeavesThemOut()
    {
        var result = SetSets.ToAttributeExpression(
            ([1], ["a", null, "b"]),
            (x, y) => $"SET {x.Tags} = {y.Tags}");

        result.Values.Should().SatisfyRespectively(x =>
        {
            x.Key.Should().Be(":p1");
            x.Value.SS.Should().BeEquivalentTo("a", "b");
        });
    }
}

public class EntityWithSetsForExpressions
{
    public HashSet<int> Numbers { get; set; } = null!;
    public HashSet<string?> Tags { get; set; } = null!;
}
