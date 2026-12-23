using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests;

[DynamoDBMarshaller(EntityType = typeof(OverriddenAttributes))]
[DynamoDBMarshaller(EntityType = typeof(OverriddenAccessors))]
[DynamoDBMarshaller(EntityType = typeof(OverriddenGenericMember))]
[DynamoDBMarshaller(EntityType = typeof(HiddenMembers))]
[DynamoDBMarshaller(EntityType = typeof(IgnoredOnOneSide))]
[DynamoDBMarshaller(EntityType = typeof(IgnoredHidingMembers))]
public partial class OverriddenPropertyTests
{
    [Fact]
    public void Marshall_OverriddenProperties_InheritsAttributes()
    {
        OverriddenAttributesMarshaller
            .Marshall(new OverriddenAttributes())
            .Should()
            .BeEquivalentTo(new Dictionary<string, AttributeValue>
            {
                ["PK"] = new() { S = "1" },
                ["SK"] = new() { S = "2" },
                ["replaced"] = new() { S = "3" },
                [nameof(OverriddenAttributes.Indexed)] = new() { S = "4" }
            });
    }

    [Fact]
    public void Keys_OverriddenProperties_InheritsAttributes()
    {
        OverriddenAttributesMarshaller.PrimaryKeyMarshaller.Keys("1", "2").Keys.Should().Equal("PK", "SK");
    }

    [Theory]
    [InlineData("BaseIndex")]
    [InlineData("OverrideIndex")]
    public void PartitionKey_IndexOnBothProperties_KeyAccess(string index)
    {
        OverriddenAttributesMarshaller.IndexKeyMarshaller(index).PartitionKey("4").Keys
            .Should()
            .Equal(nameof(OverriddenAttributes.Indexed));
    }

    [Fact]
    public void Unmarshall_OverrideWithoutSetter_ReadsValue()
    {
        var element = new OverriddenAccessors { Name = "1" };

        OverriddenAccessorsMarshaller.Unmarshall(OverriddenAccessorsMarshaller.Marshall(element)).Name.Should().Be("1");
    }

    [Fact]
    public void Marshall_OverriddenGenericMember_RoundTrips()
    {
        var element = new OverriddenGenericMember { Id = 1 };

        OverriddenGenericMemberMarshaller.Unmarshall(OverriddenGenericMemberMarshaller.Marshall(element)).Id.Should().Be(1);
    }

    [Fact]
    public void Marshall_HiddenMembers_UsesAccessibleMember()
    {
        HiddenMembersMarshaller
            .Marshall(new HiddenMembers { Property = 1, Field = 2, Private = "3" })
            .Should()
            .BeEquivalentTo(new Dictionary<string, AttributeValue>
            {
                [nameof(HiddenMembers.Property)] = new() { N = "1" },
                [nameof(HiddenMembers.Field)] = new() { N = "2" },
                [nameof(HiddenMembers.Private)] = new() { S = "3" }
            });
    }

    [Fact]
    public void Marshall_IgnoredHidingMembers_LeavesOutBoth()
    {
        IgnoredHidingMembersMarshaller
            .Marshall(new IgnoredHidingMembers { Property = 1, Field = "2", Private = "3" })
            .Keys
            .Should()
            .Equal(nameof(HiddenMembersBase.Private));
    }

    [Fact]
    public void Marshall_IgnoredOnOneSide_KeepsValue()
    {
        var element = new IgnoredOnOneSide { IgnoredOnBase = "1", IgnoredOnOverride = "2", IgnoredOnBoth = "3" };

        IgnoredOnOneSideMarshaller
            .Marshall(element)
            .Should()
            .BeEquivalentTo(new Dictionary<string, AttributeValue>
            {
                [nameof(IgnoredOnOneSide.IgnoredOnBase)] = new() { S = "1" },
                [nameof(IgnoredOnOneSide.IgnoredOnOverride)] = new() { S = "2" }
            });
    }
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

public class OverriddenAttributes : IgnoredHashKey
{
    public override string HashKey { get; set; } = "1";

    [DynamoDBProperty("unused")]
    public override string RangeKey { get; set; } = "2";

    [DynamoDBProperty("replaced")]
    public override string Replaced { get; set; } = "3";

    [DynamoDBGlobalSecondaryIndexHashKey("OverrideIndex")]
    public override string Indexed { get; set; } = "4";
}

public class AccessorsBase
{
    public virtual string Name { get; set; } = "";
}

public class AccessorsOverride : AccessorsBase
{
    public override string Name => base.Name;
}

public class OverriddenAccessors : AccessorsOverride
{
    public override string Name => base.Name;
}

public abstract class GenericMemberBase<T>
{
    public abstract T Id { get; set; }
}

public class OverriddenGenericMember : GenericMemberBase<int>
{
    public override int Id { get; set; }
}

public class HiddenMembersBase
{
    public string Property { get; set; } = "";
    public string Field { get; set; } = "";
    public string Private { get; set; } = "";
}

public class HiddenMembers : HiddenMembersBase
{
    public new int Property { get; set; }
    public new int Field;
    private new int Private { get; set; }
}

public class IgnoredHidingMembers : HiddenMembersBase
{
    [DynamoDBIgnore]
    public new int Property { get; set; }

    [DynamoDBIgnore]
    public new string Field { get; set; } = "";
}

public abstract class IgnoredOnOneSideBase
{
    [DynamoDBIgnore]
    [DynamoDBProperty("unused")]
    public virtual string IgnoredOnBase { get; set; } = "";

    public virtual string IgnoredOnOverride { get; set; } = "";

    [DynamoDBIgnore]
    public virtual string IgnoredOnBoth { get; set; } = "";
}

public class IgnoredOnOneSide : IgnoredOnOneSideBase
{
    public override string IgnoredOnBase { get; set; } = "";

    [DynamoDBIgnore]
    public override string IgnoredOnOverride { get; set; } = "";

    [DynamoDBIgnore]
    public override string IgnoredOnBoth { get; set; } = "";
}
