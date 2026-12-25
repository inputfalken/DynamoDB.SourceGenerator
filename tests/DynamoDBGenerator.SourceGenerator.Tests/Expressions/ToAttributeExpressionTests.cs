using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Exceptions;
using DynamoDBGenerator.Extensions;

namespace DynamoDBGenerator.SourceGenerator.Tests.Expressions;

[DynamoDBMarshaller(EntityType = typeof(Order))]
[DynamoDBMarshaller(EntityType = typeof(Sets))]
public sealed partial class ToAttributeExpressionTests
{
    [Fact]
    public void ToAttributeExpression_SeveralBuilders_KeepsOrderAndSharesPlaceholders()
    {
        var result = OrderMarshaller.ToAttributeExpression(
            new("1", 2.5m, new("3", "Rob")),
            (x, y) => $"{x.Id} <> {y.Id}",
            (x, y) => $"SET {x.Price} = {y.Price}, {x.Id} = {y.Id}"
        );

        result.Expressions.Should().Equal("#Id <> :p1", "SET #Price = :p2, #Id = :p1");
        result.Names.Should().BeEquivalentTo(new Dictionary<string, string>
        {
            ["#Id"] = "Id",
            ["#Price"] = "Price"
        });
        result.Values.Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
        {
            [":p1"] = new() { S = "1" },
            [":p2"] = new() { N = "2.5" }
        });
    }

    [Fact]
    public void ToAttributeExpression_NestedObjectWithAttributeName_IsMapUnderThatName()
    {
        var result = OrderMarshaller.ToAttributeExpression(new("1", 2.5m, new("3", "Rob")), (x, y) => $"SET {x.Buyer} = {y.Buyer}");

        result.Expressions.Should().Equal("SET #User = :p1");
        result.Names.Should().BeEquivalentTo(new Dictionary<string, string> { ["#User"] = "User" });
        result.Values.Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
        {
            [":p1"] = new()
            {
                M = new()
                {
                    ["Id"] = new() { S = "3" },
                    ["DisplayName"] = new() { S = "Rob" }
                }
            }
        });
    }

    [Fact]
    public void ToAttributeExpression_SameNameInSeveralPaths_ContainsNameOnce()
    {
        var result = OrderMarshaller.ToAttributeExpression(new("1", 2.5m, new("3", "Rob")), (x, y) => $"{x.Id} = {y.Id} AND {x.Buyer.Id} = {y.Buyer.Id}");

        result.Expressions.Should().Equal("#Id = :p1 AND #User.#Id = :p2");
        result.Names.Should().BeEquivalentTo(new Dictionary<string, string>
        {
            ["#Id"] = "Id",
            ["#User"] = "User"
        });
    }

    public static IEnumerable<TheoryDataRow<Sets, string>> InvalidSets =>
    [
        new(new([], ["a"]), "Numbers") { Label = "empty set" },
        new(new([1], ["a", null]), "Tags[UNKNOWN]") { Label = "null in set" }
    ];

    [Theory]
    [MemberData(nameof(InvalidSets))]
    public void ToAttributeExpression_InvalidSet_ReportsMember(Sets sets, string memberName)
    {
        var act = () => SetsMarshaller.ToAttributeExpression(sets, (x, y) => $"SET {x.Numbers} = {y.Numbers}, {x.Tags} = {y.Tags}");

        act.Should().ThrowExactly<DynamoDBMarshallingException>().Which.MemberName.Should().Be(memberName);
    }

    public sealed record Order(string Id, decimal Price, [property: DynamoDBProperty("User")] Order.User Buyer)
    {
        public sealed record User(string Id, string DisplayName);
    }

    public sealed record Sets(HashSet<int> Numbers, HashSet<string?> Tags);
}
