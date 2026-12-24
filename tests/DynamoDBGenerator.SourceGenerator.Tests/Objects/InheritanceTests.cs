using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Extensions;
using DynamoDBGenerator.SourceGenerator.Tests.Support;

namespace DynamoDBGenerator.SourceGenerator.Tests.Objects;

[DynamoDBMarshaller(EntityType = typeof(OverriddenAttributes))]
[DynamoDBMarshaller(EntityType = typeof(OverriddenWithoutSetter))]
[DynamoDBMarshaller(EntityType = typeof(OverriddenGenericMember))]
[DynamoDBMarshaller(EntityType = typeof(HidingMembers))]
[DynamoDBMarshaller(EntityType = typeof(IgnoredHidingMembers))]
[DynamoDBMarshaller(EntityType = typeof(IgnoredOverrides))]
[DynamoDBMarshaller(EntityType = typeof(HiddenMembers), ArgumentType = typeof(IOrder), AccessName = "InterfaceArgument")]
public sealed partial class InheritanceTests
{
    public static IEnumerable<TheoryDataRow<StoredCase>> Objects =>
    [
        ObjectRows.Stored(
            Dog.Marshaller,
            new() { Name = "1", Tag = new() { Id = "2" }, Breed = "3" },
            new()
            {
                ["Name"] = new() { S = "1" },
                ["Tag"] = new() { M = new() { ["Id"] = new() { S = "2" } } },
                ["Breed"] = new() { S = "3" }
            }
        ),
        ObjectRows.Stored(
            OverriddenAttributesMarshaller,
            new() { HashKey = "1", RangeKey = "2", Replaced = "3", Indexed = "4" },
            new()
            {
                ["PK"] = new() { S = "1" },
                ["SK"] = new() { S = "2" },
                ["replaced"] = new() { S = "3" },
                ["Indexed"] = new() { S = "4" }
            }
        ),
        ObjectRows.Stored(
            OverriddenWithoutSetterMarshaller,
            new() { Name = "1" },
            new() { ["Name"] = new() { S = "1" } }
        ),
        ObjectRows.Stored(
            OverriddenGenericMemberMarshaller,
            new() { Id = 1 },
            new() { ["Id"] = new() { N = "1" } }
        )
    ];

    [Theory]
    [MemberData(nameof(Objects))]
    public void Marshall_InheritedMembers_WritesThemOnce(StoredCase stored) =>
        stored.Marshall().Should().BeEquivalentTo(stored.Attributes);

    [Theory]
    [MemberData(nameof(Objects))]
    public void Unmarshall_InheritedMembers_ReadsThem(StoredCase stored) =>
        stored.Unmarshall().Should().BeEquivalentTo(stored.Value);

    [Fact]
    public void Keys_KeyAttributesOnOverriddenProperties_UsesInheritedNames() =>
        OverriddenAttributesMarshaller.PrimaryKeyMarshaller
            .Keys("1", "2")
            .Should()
            .BeEquivalentTo(new Dictionary<string, AttributeValue> { ["PK"] = new() { S = "1" }, ["SK"] = new() { S = "2" } });

    [Theory]
    [InlineData("BaseIndex")]
    [InlineData("OverrideIndex")]
    public void PartitionKey_IndexOnOverriddenPropertyAndOverride_UsesBoth(string index) =>
        OverriddenAttributesMarshaller
            .IndexKeyMarshaller(index)
            .PartitionKey("4")
            .Should()
            .BeEquivalentTo(new Dictionary<string, AttributeValue> { ["Indexed"] = new() { S = "4" } });

    [Fact]
    public void Marshall_HidingMembers_WritesMostDerivedPublicMember() =>
        HidingMembersMarshaller
            .Marshall(new() { Property = 1, Field = 2, Private = "3" })
            .Should()
            .BeEquivalentTo(new Dictionary<string, AttributeValue>
            {
                ["Property"] = new() { N = "1" },
                ["Field"] = new() { N = "2" },
                ["Private"] = new() { S = "3" }
            });

    [Fact]
    public void Unmarshall_HidingMembers_SetsMostDerivedPublicMember()
    {
        var result = HidingMembersMarshaller.Unmarshall(new()
        {
            ["Property"] = new() { N = "1" },
            ["Field"] = new() { N = "2" },
            ["Private"] = new() { S = "3" }
        });

        (result.Property, result.Field, result.Private).Should().Be((1, 2, "3"));
    }

    [Fact]
    public void Marshall_IgnoredHidingMembers_LeavesOutHiddenMembersToo() =>
        IgnoredHidingMembersMarshaller
            .Marshall(new() { Property = 1, Field = "2", Private = "3" })
            .Should()
            .BeEquivalentTo(new Dictionary<string, AttributeValue> { ["Private"] = new() { S = "3" } });

    [Fact]
    public void Marshall_IgnoredOverrides_LeavesOutOnlyThoseIgnoredOnBothSides() =>
        IgnoredOverridesMarshaller
            .Marshall(new() { IgnoredOnBase = "1", IgnoredOnOverride = "2", IgnoredOnBoth = "3" })
            .Should()
            .BeEquivalentTo(new Dictionary<string, AttributeValue>
            {
                ["IgnoredOnBase"] = new() { S = "1" },
                ["IgnoredOnOverride"] = new() { S = "2" }
            });

    [Fact]
    public void ToAttributeExpression_InheritedInterfaceMembers_WritesThem()
    {
        var order = new Order { Id = "1", Total = 2, Customer = new Order { Id = "3", Total = 4 } };

        var result = InterfaceArgument.ToAttributeExpression(order, (_, x) => $"{x.Id} {x.Total} {x.Customer}");

        result.Values.Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
        {
            [":p1"] = new() { S = "1" },
            [":p2"] = new() { N = "2" },
            [":p3"] = new() { M = new() { ["Id"] = new() { S = "3" } } }
        });
    }

    public interface IEntity
    {
        string Id { get; }
    }

    public interface ICustomer : IEntity;

    public interface IOrder : ICustomer
    {
        int Total { get; }
        ICustomer? Customer { get; }
    }

    public sealed class Order : IOrder
    {
        public required string Id { get; init; }
        public int Total { get; init; }
        public ICustomer? Customer { get; init; }
    }

    public abstract class AttributesBase
    {
        [DynamoDBHashKey("PK")]
        public virtual string HashKey { get; set; } = "";

        [DynamoDBRangeKey("SK")]
        public virtual string RangeKey { get; set; } = "";

        [DynamoDBProperty("inherited")]
        public virtual string Replaced { get; set; } = "";

        [DynamoDBGlobalSecondaryIndexHashKey("BaseIndex")]
        public virtual string Indexed { get; set; } = "";
    }

    public abstract class IgnoredHashKey : AttributesBase
    {
        [DynamoDBIgnore]
        public override string HashKey { get; set; } = "";
    }

    public sealed class OverriddenAttributes : IgnoredHashKey
    {
        public override string HashKey { get; set; } = "";

        [DynamoDBProperty("unused")]
        public override string RangeKey { get; set; } = "";

        [DynamoDBProperty("replaced")]
        public override string Replaced { get; set; } = "";

        [DynamoDBGlobalSecondaryIndexHashKey("OverrideIndex")]
        public override string Indexed { get; set; } = "";
    }

    public class SetterBase
    {
        public virtual string Name { get; set; } = "";
    }

    public class WithoutSetter : SetterBase
    {
        public override string Name => base.Name;
    }

    public sealed class OverriddenWithoutSetter : WithoutSetter
    {
        public override string Name => base.Name;
    }

    public abstract class GenericMemberBase<T>
    {
        public abstract T Id { get; set; }
    }

    public sealed class OverriddenGenericMember : GenericMemberBase<int>
    {
        public override int Id { get; set; }
    }

    public class HiddenMembers
    {
        public string Property { get; set; } = "";
        public string Field { get; set; } = "";
        public string Private { get; set; } = "";
    }

    public sealed class HidingMembers : HiddenMembers
    {
        public new int Property { get; set; }
        public new int Field;
        private new int Private { get; set; }
    }

    public sealed class IgnoredHidingMembers : HiddenMembers
    {
        [DynamoDBIgnore]
        public new int Property { get; set; }

        [DynamoDBIgnore]
        public new string Field { get; set; } = "";
    }

    public abstract class IgnoredOverridesBase
    {
        [DynamoDBIgnore]
        [DynamoDBProperty("unused")]
        public virtual string IgnoredOnBase { get; set; } = "";

        public virtual string IgnoredOnOverride { get; set; } = "";

        [DynamoDBIgnore]
        public virtual string IgnoredOnBoth { get; set; } = "";
    }

    public sealed class IgnoredOverrides : IgnoredOverridesBase
    {
        public override string IgnoredOnBase { get; set; } = "";

        [DynamoDBIgnore]
        public override string IgnoredOnOverride { get; set; } = "";

        [DynamoDBIgnore]
        public override string IgnoredOnBoth { get; set; } = "";
    }
}

[DynamoDBMarshaller(AccessName = "Marshaller")]
public partial class Animal
{
    public string? Name { get; set; }
    public AnimalTag? Tag { get; set; }
}

[DynamoDBMarshaller(AccessName = "Marshaller")]
public sealed partial class Dog : Animal
{
    public string? Breed { get; set; }
}

public sealed class AnimalTag
{
    public string? Id { get; set; }
}
