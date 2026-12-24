using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Extensions;

namespace DynamoDBGenerator.SourceGenerator.Tests.Expressions;

[DynamoDBMarshaller(EntityType = typeof(Pet), ArgumentType = typeof((string Id, Status Status, DateTime TimeStamp)), AccessName = "SetStatus")]
[DynamoDBMarshaller(EntityType = typeof(Pet), ArgumentType = typeof((Pet Pet, Status Adopted, Status Pending)), AccessName = "SavePet")]
public sealed partial class TupleArgumentTests
{
    [Fact]
    public void ToAttributeExpression_ElementUsedInSeveralExpressions_SharesPlaceholder()
    {
        var result = SetStatus.ToAttributeExpression(
            ("a", Status.Denied, new(2026, 12, 23, 1, 2, 3)),
            (x, y) => $"{x.Id} = {y.Id} AND {x.Status} <> {y.Status}",
            (x, y) => $"SET {x.Status} = {y.Status}, {x.Metadata.StatusSetAt} = {y.TimeStamp}"
        );

        result.Expressions.Should().Equal(
            "#Id = :p1 AND #Status <> :p2",
            "SET #Status = :p2, #Metadata.#StatusSetAt = :p3"
        );
        result.Names.Should().BeEquivalentTo(new Dictionary<string, string>
        {
            ["#Id"] = "Id",
            ["#Status"] = "Status",
            ["#Metadata"] = "Metadata",
            ["#StatusSetAt"] = "StatusSetAt"
        });
        result.Values.Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
        {
            [":p1"] = new() { S = "a" },
            [":p2"] = new() { N = "3" },
            [":p3"] = new() { S = "2026-12-23T01:02:03.0000000" }
        });
    }

    [Fact]
    public void ToAttributeExpression_EntityAndTwoElementsOfOneType_UsesOwnPlaceholders()
    {
        var result = SavePet.ToAttributeExpression(
            (new("a", Status.Denied, new(null)), Status.Adopted, Status.Pending),
            (x, y) => $"{x.Id} = {y.Pet.Id} AND ({x.Status} <> {y.Adopted} OR {x.Status} <> {y.Pending})"
        );

        result.Expressions.Should().Equal("#Id = :p1 AND (#Status <> :p2 OR #Status <> :p3)");
        result.Names.Should().BeEquivalentTo(new Dictionary<string, string> { ["#Id"] = "Id", ["#Status"] = "Status" });
        result.Values.Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
        {
            [":p1"] = new() { S = "a" },
            [":p2"] = new() { N = "1" },
            [":p3"] = new() { N = "2" }
        });
    }

    public sealed record Pet(string Id, Status Status, PetMetadata Metadata);

    public sealed record PetMetadata(DateTime? StatusSetAt);

    public enum Status
    {
        Adopted = 1,

        Pending = 2,

        Denied = 3
    }
}
