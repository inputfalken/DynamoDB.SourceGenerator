using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Exceptions;
using DynamoDBGenerator.Extensions;

namespace DynamoDBGenerator.SourceGenerator.Tests.Expressions;

[DynamoDBMarshaller(EntityType = typeof(Node))]
[DynamoDBMarshaller(EntityType = typeof(Customer))]
[DynamoDBMarshaller(EntityType = typeof(OptionalParent))]
[DynamoDBMarshaller(EntityType = typeof(Child))]
[DynamoDBMarshaller(EntityType = typeof(Boxes))]
[DynamoDBMarshaller(EntityType = typeof(Points))]
public sealed partial class NullInExpressionTests
{
    private static readonly Node NodeWithNulls = new(null, null, null, new("Lund", new("Skane")), null);

    [Fact]
    public void ToAttributeExpression_NullMembers_SendsNull()
    {
        var result = NodeMarshaller.ToAttributeExpression(
            NodeWithNulls,
            (x, y) => $"SET {x.Name} = {y.Name}, {x.Age} = {y.Age}, {x.Next} = {y.Next}, {x.Shipping} = {y.Shipping}"
        );

        result.Expressions.Should().Equal("SET #Name = :p1, #Age = :p2, #Next = :p3, #Shipping = :p4");
        result.Values.Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
        {
            [":p1"] = new() { NULL = true },
            [":p2"] = new() { NULL = true },
            [":p3"] = new() { NULL = true },
            [":p4"] = new() { NULL = true }
        });
    }

    public static IEnumerable<TheoryDataRow<Func<NodeValues, string>, string>> MembersOfNullObjects =>
    [
        new(y => y.Next.Name, "Next") { Label = "Next.Name" },
        new(y => y.Next.Billing.City, "Next") { Label = "Next.Billing.City" },
        new(y => $"{y.Next} {y.Next.Name}", "Next") { Label = "Next and Next.Name" },
        new(y => $"{y.Shipping.Region}", "Shipping") { Label = "Shipping.Region" }
    ];

    [Theory]
    [MemberData(nameof(MembersOfNullObjects))]
    public void ToAttributeExpression_MemberOfNullObject_ReportsNullObject(Func<NodeValues, string> readValue, string memberName)
    {
        var act = () => NodeMarshaller.ToAttributeExpression(NodeWithNulls, (_, y) => readValue(y));

        act.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage($"The data member is null, so its members can not be used in an expression. (Data member '{memberName}')")
            .Which.MemberName.Should().Be(memberName);
    }

    [Fact]
    public void ToAttributeExpression_MemberOfNullObjectIsNotInExpression_AddsNoValue()
    {
        var result = NodeMarshaller.ToAttributeExpression(NodeWithNulls, (x, y) =>
        {
            _ = y.Shipping.Region;
            return $"REMOVE {x.Shipping}";
        });

        result.Expressions.Should().Equal("REMOVE #Shipping");
        result.Names.Should().BeEquivalentTo(new Dictionary<string, string> { ["#Shipping"] = "Shipping" });
        result.Values.Should().BeEmpty();
    }

    public static IEnumerable<TheoryDataRow<Customer, string>> NullsInRequiredMembers =>
    [
        new(new(null!, new("Lund", new("Skane"))), "Name") { Label = "Name" },
        new(new("Rob", null!), "Billing") { Label = "Billing" },
        new(new("Rob", new(null!, new("Skane"))), "City") { Label = "Billing.City" }
    ];

    [Theory]
    [MemberData(nameof(NullsInRequiredMembers))]
    public void ToAttributeExpression_NullInRequiredMember_ReportsMember(Customer customer, string memberName)
    {
        var act = () => CustomerMarshaller.ToAttributeExpression(customer, (_, y) => $"{y.Name} {y.Billing.City}");

        act.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage("The data member is not supposed to be null*")
            .Which.MemberName.Should().Be(memberName);
    }

    // The generated type is shared with the nullable member of OptionalParent, where null is allowed.
    [Fact]
    public void ToAttributeExpression_NullArgumentOfTypeNullableElsewhere_ThrowsNotSupposedToBeNull()
    {
        var act = () => ChildMarshaller.ToAttributeExpression(null!, (_, y) => y.City);

        act.Should().ThrowExactly<DynamoDBMarshallingException>().WithMessage("The data member is not supposed to be null*");
    }

    [Fact]
    public void ToAttributeExpression_NullableAndRequiredTypeArgument_SendsNullForNullable()
    {
        var result = BoxesMarshaller.ToAttributeExpression(
            new(new("a"), new(null)),
            (x, y) => $"SET {x.Required.Value} = {y.Required.Value}, {x.Optional.Value} = {y.Optional.Value}"
        );

        result.Expressions.Should().Equal("SET #Required.#Value = :p1, #Optional.#Value = :p2");
        result.Values.Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
        {
            [":p1"] = new() { S = "a" },
            [":p2"] = new() { NULL = true }
        });
    }

    [Fact]
    public void ToAttributeExpression_NullInRequiredTypeArgument_ReportsMember()
    {
        var act = () => BoxesMarshaller.ToAttributeExpression(new(new(null!), new(null)), (_, y) => y.Required.Value);

        act.Should().ThrowExactly<DynamoDBMarshallingException>().Which.MemberName.Should().Be("Value");
    }

    [Fact]
    public void ToAttributeExpression_Structs_SendsMembersAndNulls()
    {
        var result = PointsMarshaller.ToAttributeExpression(
            new(null, new(1, null)),
            (_, y) => $"{y.Optional} {y.Required.Y} {y.Required} {y.Required.X}"
        );

        result.Expressions.Should().Equal(":p1 :p2 :p3 :p4");
        result.Values.Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
        {
            [":p1"] = new() { NULL = true },
            [":p2"] = new() { NULL = true },
            [":p3"] = new() { M = new() { ["X"] = new() { N = "1" } } },
            [":p4"] = new() { N = "1" }
        });
    }

    public sealed record Node(string? Name, int? Age, Node? Next, Location Billing, Location? Shipping);

    public sealed record Customer(string Name, Location Billing);

    public sealed record Location(string City, Region Region);

    public sealed record Region(string Name);

    public sealed record OptionalParent(Child? Optional);

    public sealed record Child(string City);

    public sealed record Boxes(Box<string> Required, Box<string?> Optional);

    public sealed record Box<T>(T Value);

    public sealed record Points(Point? Optional, Point Required);

    public readonly record struct Point(int X, string? Y);
}
