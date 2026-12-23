using AutoFixture;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Exceptions;
using DynamoDBGenerator.Extensions;

namespace DynamoDBGenerator.SourceGenerator.Tests.Extensions;

[DynamoDBMarshaller(EntityType = typeof(OrderAttributeExpressionTests))]
[DynamoDBMarshaller(EntityType = typeof(NullableNode))]
[DynamoDBMarshaller(EntityType = typeof(Boxes))]
[DynamoDBMarshaller(EntityType = typeof(OptionalParent))]
[DynamoDBMarshaller(EntityType = typeof(OptionalParent.Child))]
public partial class ToAttributeExpressionTests
{
    private readonly Fixture _fixture = new();

    [Fact]
    public void ToAttributeExpression_Single_ObjectAssignmentExpression()
    {
        var order = _fixture.Create<OrderAttributeExpressionTests>();
        var result = OrderAttributeExpressionTestsMarshaller
            .ToAttributeExpression(order, (x, y) => $"SET {x.UserEntity} = {y.UserEntity}");

        result.Values
            .Should()
            .SatisfyRespectively(x =>
            {
                x.Key.Should().Be(":p1");
                x.Value.M.Should().SatisfyRespectively(
                    y =>
                    {
                        y.Key.Should().Be(nameof(OrderAttributeExpressionTests.UserEntity.Id));
                        y.Value.S.Should().Be(order.UserEntity.Id);
                    }, y =>
                    {
                        y.Key.Should().Be(nameof(OrderAttributeExpressionTests.UserEntity.DisplayName));
                        y.Value.S.Should().Be(order.UserEntity.DisplayName);
                    });
            });

        result.Names.Should().SatisfyRespectively(x =>
        {
            x.Key.Should().Be("#User");
            x.Value.Should().Be("User");
        });
        result.Expressions.Should().SatisfyRespectively(x => x.Should().Be("SET #User = :p1"));
    }

    [Fact]
    public void ToAttributeExpression_Double_ObjectAssignmentExpression()
    {
        var order = _fixture.Create<OrderAttributeExpressionTests>();
        var result = OrderAttributeExpressionTestsMarshaller
            .ToAttributeExpression(order, (x, y) => $"SET {x.UserEntity} = {y.UserEntity}",
                (x, y) => $"{x.Id} = {y.Id}");

        // Order of Values and Names do not match the access pattern in the expression.
        // Their order is based on the order of the yield returns of AccessedValues and AccessedNames.
        result.Values
            .Should()
            .SatisfyRespectively(
                x =>
                {
                    x.Key.Should().Be(":p2");
                    x.Value.S.Should().Be(order.Id);
                },
                x =>
                {
                    x.Key.Should().Be(":p1");
                    x.Value.M.Should().SatisfyRespectively(
                        y =>
                        {
                            y.Key.Should().Be(nameof(OrderAttributeExpressionTests.UserEntity.Id));
                            y.Value.S.Should().Be(order.UserEntity.Id);
                        }, y =>
                        {
                            y.Key.Should().Be(nameof(OrderAttributeExpressionTests.UserEntity.DisplayName));
                            y.Value.S.Should().Be(order.UserEntity.DisplayName);
                        });
                }
            );

        result.Names
            .Should()
            .SatisfyRespectively(
                x =>
                {
                    x.Key.Should().Be("#Id");
                    x.Value.Should().Be("Id");
                },
                x =>
                {
                    x.Key.Should().Be("#User");
                    x.Value.Should().Be("User");
                }
            );
        result.Expressions.Should()
            .SatisfyRespectively(x => x.Should().Be("SET #User = :p1"), x => x.Should().Be("#Id = :p2"));
    }

    [Fact]
    public void ToAttributeExpression_Single_Expression()
    {
        var order = _fixture.Create<OrderAttributeExpressionTests>();
        var result = OrderAttributeExpressionTestsMarshaller
            .ToAttributeExpression(order, (x, y) => $"{x.Id} <> {y.Id}");

        result.Expressions
            .Should()
            .SatisfyRespectively(x => x.Should().Be("#Id <> :p1"));
        result.Names
            .Should()
            .SatisfyRespectively(x =>
            {
                x.Key.Should().Be("#Id");
                x.Value.Should().Be("Id");
            });
        result.Values
            .Should()
            .SatisfyRespectively(x =>
            {
                x.Key.Should().Be(":p1");
                x.Value.S.Should().Be(order.Id);
            });
    }

    [Fact]
    public void ToAttributeExpression_Double_Expressions()
    {
        var order = _fixture.Create<OrderAttributeExpressionTests>();
        var result = OrderAttributeExpressionTestsMarshaller
            .ToAttributeExpression(
                order,
                (x, y) => $"{x.Id} <> {y.Id}",
                (x, y) => $"SET {x.Id} = {y.Id}"
            );

        result.Expressions
            .Should()
            .SatisfyRespectively(
                x => x.Should().Be("#Id <> :p1"),
                x => x.Should().Be("SET #Id = :p1")
            );
        result.Names
            .Should()
            .SatisfyRespectively(x =>
            {
                x.Key.Should().Be("#Id");
                x.Value.Should().Be("Id");
            });

        result.Values
            .Should()
            .SatisfyRespectively(x =>
            {
                x.Key.Should().Be(":p1");
                x.Value.S.Should().Be(order.Id);
            });
    }

    [Fact]
    public void ToAttributeExpression_NullMembers_SendsNull()
    {
        var result = NullableNodeMarshaller.ToAttributeExpression(
            new NullableNode(null, null, null, new NullableNode.Location("Lund", new NullableNode.Region("Skane")), null),
            (x, y) => $"SET {x.Name} = {y.Name}, {x.Age} = {y.Age}, {x.Next} = {y.Next}, {x.Shipping} = {y.Shipping}"
        );

        result.Expressions.Should().Equal("SET #Name = :p1, #Age = :p2, #Next = :p3, #Shipping = :p4");
        result.Values.Keys.Should().BeEquivalentTo(":p1", ":p2", ":p3", ":p4");
        result.Values.Values.Should().OnlyContain(x => x.NULL == true);
    }

    [Fact]
    public void ToAttributeExpression_MembersOfNullObjects_ShouldThrow()
    {
        ShouldThrow("Next", y => $"{y.Next.Name}");
        ShouldThrow("Next", y => $"{y.Next.Next.Name}");
        ShouldThrow("Next", y => $"{y.Next.Billing.City}");
        ShouldThrow("Next", y => $"{y.Next} {y.Next.Name}");
        ShouldThrow("Shipping", y => $"{y.Shipping.Region}");

        static void ShouldThrow(string member, Func<NullableNodeValues, string> expression)
        {
            var act = () => NullableNodeMarshaller.ToAttributeExpression(
                new NullableNode("Rob", 1, null, new NullableNode.Location("Lund", new NullableNode.Region("Skane")), null),
                (_, y) => expression(y)
            );

            act.Should().Throw<DynamoDBMarshallingException>().Which.MemberName.Should().Be(member);
        }
    }

    [Fact]
    public void ToAttributeExpression_MemberOfNullObjectIsNotUsed_ShouldNotThrow()
    {
        var node = new NullableNode("Rob", 1, null, new NullableNode.Location("Lund", new NullableNode.Region("Skane")), null);

        var result = NullableNodeMarshaller.ToAttributeExpression(node, (x, y) =>
        {
            var region = y.Shipping.Region;
            return node.Shipping is null ? $"REMOVE {x.Shipping}" : $"SET {x.Shipping.Region} = {region}";
        });

        result.Expressions.Should().Equal("REMOVE #Shipping");
        result.Values.Should().BeEmpty();
    }

    [Fact]
    public void ToAttributeExpression_RequiredObjectIsNull_ShouldThrow()
    {
        var act = () => NullableNodeMarshaller.ToAttributeExpression(
            new NullableNode(null, null, null, null!, null),
            (_, y) => $"{y.Billing.City}"
        );

        act.Should().Throw<DynamoDBMarshallingException>();
    }

    [Fact]
    public void ToAttributeExpression_NullableTypeArgumentIsNull_SendsNull()
    {
        var result = BoxesMarshaller.ToAttributeExpression(
            new Boxes(new Boxes.Box<string>("a"), new Boxes.Box<string?>(null)),
            (x, y) => $"SET {x.Required.Value} = {y.Required.Value}, {x.Optional.Value} = {y.Optional.Value}"
        );

        result.Expressions.Should().Equal("SET #Required.#Value = :p1, #Optional.#Value = :p2");
        result.Values[":p1"].S.Should().Be("a");
        result.Values[":p2"].NULL.Should().BeTrue();
    }

    [Fact]
    public void ToAttributeExpression_ArgumentIsNullableMemberElsewhere_ShouldThrowOnNull()
    {
        var act = () => ChildMarshaller.ToAttributeExpression(null!, (_, y) => $"{y.City}");

        act.Should().Throw<DynamoDBMarshallingException>();
    }
}

public record Boxes(Boxes.Box<string> Required, Boxes.Box<string?> Optional)
{
    public record Box<T>(T Value);
}

public record OptionalParent(OptionalParent.Child? Optional)
{
    public record Child(string City);
}

public record NullableNode(string? Name, int? Age, NullableNode? Next, NullableNode.Location Billing, NullableNode.Location? Shipping)
{
    public record Location(string City, Region Region);

    public record Region(string Name);
}

public class OrderAttributeExpressionTests
{
    public string Id { get; set; } = null!;

    public decimal TotalPrice { get; set; }
    public string ClientId { get; set; } = null!;

    [DynamoDBProperty("User")]
    public User UserEntity { get; set; } = null!;

    public class User
    {
        public string Id { get; set; } = null!;
        public string DisplayName { get; set; } = null!;
    }
}