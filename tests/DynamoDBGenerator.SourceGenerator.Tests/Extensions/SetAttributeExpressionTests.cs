using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Exceptions;
using DynamoDBGenerator.Extensions;

namespace DynamoDBGenerator.SourceGenerator.Tests.Extensions;

/// <summary>
/// DynamoDB rejects an empty set or a set containing null as an expression value too, so building the expression throws.
/// </summary>
[DynamoDBMarshaller(EntityType = typeof(EntityWithSetsForExpressions), ArgumentType = typeof((HashSet<int> Numbers, HashSet<string?> Tags)), AccessName = "SetSets")]
public partial class SetAttributeExpressionTests
{
    [Fact]
    public void ToAttributeExpression_EmptySet_ShouldThrow()
    {
        var act = () => SetSets.ToAttributeExpression(
            ([], ["a"]),
            (x, y) => $"SET {x.Numbers} = {y.Numbers}");

        act.Should().Throw<DynamoDBMarshallingException>()
            .Which.MemberName.Should().Be(nameof(EntityWithSetsForExpressions.Numbers));
    }

    [Fact]
    public void ToAttributeExpression_SetWithNullElement_ShouldThrow()
    {
        var act = () => SetSets.ToAttributeExpression(
            ([1], ["a", null]),
            (x, y) => $"SET {x.Tags} = {y.Tags}");

        act.Should().Throw<DynamoDBMarshallingException>()
            .Which.MemberName.Should().Be($"{nameof(EntityWithSetsForExpressions.Tags)}[UNKNOWN]");
    }
}

public class EntityWithSetsForExpressions
{
    public HashSet<int> Numbers { get; set; } = null!;
    public HashSet<string?> Tags { get; set; } = null!;
}
