using DynamoDBGenerator.SourceGenerator.Tests.Objects;
using DynamoDBGenerator.SourceGenerator.Tests.Support;

namespace DynamoDBGenerator.SourceGenerator.Tests.Names;

public sealed class FrameworkNameTests
{
    public static IEnumerable<TheoryDataRow<StoredCase>> Objects =>
    [
        ObjectRows.Stored(
            FrameworkNames.FrameworkNamesEntity.FrameworkNamesEntityMarshaller,
            new()
            {
                System = "a",
                Amazon = "b",
                Day = DayOfWeek.Friday,
                Children = [new() { Name = "c" }],
                Numbers = { ["d"] = 1 },
                Texts = { "e" }
            },
            new()
            {
                ["System"] = new() { S = "a" },
                ["Amazon"] = new() { S = "b" },
                ["Day"] = new() { S = "Friday" },
                ["Children"] = new() { L = [new() { M = new() { ["Name"] = new() { S = "c" } } }] },
                ["Numbers"] = new() { M = new() { ["d"] = new() { N = "1" } } },
                ["Texts"] = new() { SS = ["e"] }
            }
        )
    ];

    [Theory]
    [MemberData(nameof(Objects))]
    public void Marshall_NamespaceWithTypesNamedLikeFrameworkTypes_WritesMembers(StoredCase stored) =>
        stored.Marshall().Should().BeEquivalentTo(stored.Attributes);

    [Theory]
    [MemberData(nameof(Objects))]
    public void Unmarshall_NamespaceWithTypesNamedLikeFrameworkTypes_ReadsMembers(StoredCase stored) =>
        stored.Unmarshall().Should().BeEquivalentTo(stored.Value);
}
