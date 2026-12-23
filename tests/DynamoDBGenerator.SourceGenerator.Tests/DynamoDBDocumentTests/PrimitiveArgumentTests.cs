using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests;

[DynamoDBMarshaller(EntityType = typeof((Guid, Guid)), AccessName = "STRING", ArgumentType = typeof(string))]
[DynamoDBMarshaller(EntityType = typeof((Guid, Guid)), AccessName = "GUID", ArgumentType = typeof(Guid))]
[DynamoDBMarshaller(EntityType = typeof((Guid, Guid)), AccessName = "INT", ArgumentType = typeof(int))]
[DynamoDBMarshaller(EntityType = typeof((Guid, Guid)), AccessName = "EMPTY", ArgumentType = typeof(ValueTuple))]
[DynamoDBMarshaller(EntityType = typeof((Guid, Guid)), AccessName = "NULLABLE", ArgumentType = typeof(int?))]
[DynamoDBMarshaller(EntityType = typeof((Guid, Guid)), AccessName = "LIST", ArgumentType = typeof(List<string>))]
[DynamoDBMarshaller(EntityType = typeof((Guid, Guid)), AccessName = "ARRAY", ArgumentType = typeof(string[]))]
[DynamoDBMarshaller(EntityType = typeof((Guid, Guid)), AccessName = "SET", ArgumentType = typeof(HashSet<int>))]
[DynamoDBMarshaller(EntityType = typeof((Guid, Guid)), AccessName = "DICTIONARY", ArgumentType = typeof(Dictionary<string, int>))]
public partial class PrimitiveArgumentTests
{
    [Fact]
    public void ExpressionValueTracker_Collections_AreOneValue()
    {
        AssertOneValue(LIST.AttributeExpressionValueTracker(), ["a", "b"], new AttributeValue { L = [new() { S = "a" }, new() { S = "b" }] });
        AssertOneValue(ARRAY.AttributeExpressionValueTracker(), ["a"], new AttributeValue { L = [new() { S = "a" }] });
        AssertOneValue(SET.AttributeExpressionValueTracker(), [1], new AttributeValue { NS = ["1"] });
        AssertOneValue(DICTIONARY.AttributeExpressionValueTracker(), new Dictionary<string, int> { ["a"] = 1 }, new AttributeValue { M = new() { ["a"] = new() { N = "1" } } });
    }

    [Fact]
    public void ExpressionValueTracker_NULLABLE_SendsNull()
    {
        AssertOneValue(NULLABLE.AttributeExpressionValueTracker(), 1, new AttributeValue { N = "1" });
        AssertOneValue(NULLABLE.AttributeExpressionValueTracker(), null, new AttributeValue { NULL = true });
    }

    private static void AssertOneValue<T>(IAttributeExpressionValueTracker<T> valueTracker, T argument, AttributeValue expected)
    {
        valueTracker.ToString().Should().Be(":p1");
        valueTracker.AccessedValues(argument).Should().BeEquivalentTo(new Dictionary<string, AttributeValue> { [":p1"] = expected });
    }

    [Fact]
    public void ExpressionValueTracker_STRING_ShouldBeExpandedCorrectly()
    {
        IAttributeExpressionValueTracker<string> valueTracker = STRING.AttributeExpressionValueTracker();
        valueTracker.ToString().Should().Be(":p1");

        valueTracker.AccessedValues("hello").Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
        {
            { ":p1", new AttributeValue { S = "hello" } }
        });
    }

    [Fact]
    public void ExpressionValueTracker_INT_ShouldBeExpandedCorrectly()
    {
        IAttributeExpressionValueTracker<int> valueTracker = INT.AttributeExpressionValueTracker();
        valueTracker.ToString().Should().Be(":p1");

        valueTracker.AccessedValues(2).Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
        {
            { ":p1", new AttributeValue { N = "2" } }
        });
    }

    [Fact]
    public void ExpressionValueTracker_GUID_ShouldBeExpandedCorrectly()
    {
        IAttributeExpressionValueTracker<Guid> valueTracker = GUID.AttributeExpressionValueTracker();
        valueTracker.ToString().Should().Be(":p1");

        var guid = Guid.NewGuid();
        valueTracker.AccessedValues(guid).Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
        {
            { ":p1", new AttributeValue { S = guid.ToString() } }
        });
    }

    [Fact]
    public void ExpressionValueTracker_EMPTY_ShouldBeExpandedCorrectly()
    {
        IAttributeExpressionValueTracker<ValueTuple> valueTracker = EMPTY.AttributeExpressionValueTracker();
        valueTracker.ToString().Should().Be(":p1");

        valueTracker.AccessedValues(default).Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
        {
            { ":p1", new AttributeValue { M = [] } }
        });
    }
}