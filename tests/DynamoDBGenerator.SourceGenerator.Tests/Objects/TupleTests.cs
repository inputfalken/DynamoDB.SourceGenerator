using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Exceptions;
using DynamoDBGenerator.SourceGenerator.Tests.Support;

namespace DynamoDBGenerator.SourceGenerator.Tests.Objects;

[DynamoDBMarshaller(EntityType = typeof((string FirstName, string LastName, string? Email)), AccessName = "Person")]
[DynamoDBMarshaller(EntityType = typeof((int, int)), AccessName = "Unnamed")]
[DynamoDBMarshaller(EntityType = typeof(ValueTuple<int>), AccessName = "OneElement")]
[DynamoDBMarshaller(EntityType = typeof((string Id, (int X, int Y) Point)), AccessName = "Nested")]
[DynamoDBMarshaller(EntityType = typeof((int A, int B, int C, int D, int E, int F, int G, int H, int I)), AccessName = "NineElements")]
[DynamoDBMarshaller(EntityType = typeof(NullableTuples))]
[DynamoDBMarshaller(
    EntityType = typeof((string Name, IReadOnlyCollection<((string Street, string? ZipCode) Address, (string Email, string Phone)? Mediums)> Contacts)),
    AccessName = "Company"
)]
public sealed partial class TupleTests
{
    public static IEnumerable<TheoryDataRow<StoredCase>> Tuples =>
    [
        ObjectRows.Stored(
            Person,
            ("a", "b", "c"),
            new() { ["FirstName"] = new() { S = "a" }, ["LastName"] = new() { S = "b" }, ["Email"] = new() { S = "c" } }
        ),
        ObjectRows.Stored(
            Person,
            ("a", "b", null),
            new() { ["FirstName"] = new() { S = "a" }, ["LastName"] = new() { S = "b" } },
            "Person without Email"
        ),
        ObjectRows.Stored(
            Unnamed,
            (1, 2),
            new() { ["Item1"] = new() { N = "1" }, ["Item2"] = new() { N = "2" } }
        ),
        ObjectRows.Stored(
            OneElement,
            new ValueTuple<int>(1),
            new() { ["Item1"] = new() { N = "1" } }
        ),
        ObjectRows.Stored(
            Nested,
            ("a", (1, 2)),
            new()
            {
                ["Id"] = new() { S = "a" },
                ["Point"] = new() { M = new() { ["X"] = new() { N = "1" }, ["Y"] = new() { N = "2" } } }
            }
        ),
        ObjectRows.Stored(
            NineElements,
            (1, 2, 3, 4, 5, 6, 7, 8, 9),
            new()
            {
                ["A"] = new() { N = "1" },
                ["B"] = new() { N = "2" },
                ["C"] = new() { N = "3" },
                ["D"] = new() { N = "4" },
                ["E"] = new() { N = "5" },
                ["F"] = new() { N = "6" },
                ["G"] = new() { N = "7" },
                ["H"] = new() { N = "8" },
                ["I"] = new() { N = "9" }
            }
        ),
        ObjectRows.Stored(
            NullableTuplesMarshaller,
            new((1, 2), null),
            new() { ["Point"] = new() { M = new() { ["X"] = new() { N = "1" }, ["Y"] = new() { N = "2" } } } }
        ),
        ObjectRows.Stored(
            Company,
            ("a", [(("b", "c"), ("d", "e")), (("f", null), null)]),
            new()
            {
                ["Name"] = new() { S = "a" },
                ["Contacts"] = new()
                {
                    L =
                    [
                        new()
                        {
                            M = new()
                            {
                                ["Address"] = new() { M = new() { ["Street"] = new() { S = "b" }, ["ZipCode"] = new() { S = "c" } } },
                                ["Mediums"] = new() { M = new() { ["Email"] = new() { S = "d" }, ["Phone"] = new() { S = "e" } } }
                            }
                        },
                        new() { M = new() { ["Address"] = new() { M = new() { ["Street"] = new() { S = "f" } } } } }
                    ]
                }
            }
        )
    ];

    public static IEnumerable<TheoryDataRow<Action, string>> TuplesWithNull =>
    [
        new(() => Person.Marshall((null!, "b", null)), "FirstName") { Label = "First element" },
        new(() => Person.Marshall(("a", null!, null)), "LastName") { Label = "Second element" },
        new(() => Company.Marshall(("a", [((null!, "c"), null)])), "Street") { Label = "Element of nested tuple" },
        new(() => Company.Marshall(("a", [(("b", "c"), (null!, "e"))])), "Email") { Label = "First element of nullable tuple" },
        new(() => Company.Marshall(("a", [(("b", "c"), ("d", null!))])), "Phone") { Label = "Second element of nullable tuple" }
    ];

    public static IEnumerable<TheoryDataRow<Action, string>> AttributesWithoutElement =>
    [
        new(() => Person.Unmarshall(new() { ["LastName"] = new() { S = "b" } }), "FirstName") { Label = "First element" },
        new(() => Person.Unmarshall(new() { ["FirstName"] = new() { S = "a" } }), "LastName") { Label = "Second element" },
        new(
            () => Company.Unmarshall(new()
            {
                ["Name"] = new() { S = "a" },
                ["Contacts"] = new() { L = [new() { M = new() { ["Address"] = new() { M = new() { ["ZipCode"] = new() { S = "c" } } } } }] }
            }),
            "Street"
        ) { Label = "Element of nested tuple" },
        new(
            () => Company.Unmarshall(new()
            {
                ["Name"] = new() { S = "a" },
                ["Contacts"] = new()
                {
                    L =
                    [
                        new()
                        {
                            M = new()
                            {
                                ["Address"] = new() { M = new() { ["Street"] = new() { S = "b" } } },
                                ["Mediums"] = new() { M = new() { ["Email"] = new() { S = "d" } } }
                            }
                        }
                    ]
                }
            }),
            "Phone"
        ) { Label = "Element of nullable tuple" }
    ];

    [Theory]
    [MemberData(nameof(Tuples))]
    public void Marshall_Tuple_WritesElementNames(StoredCase stored) =>
        stored.Marshall().Should().BeEquivalentTo(stored.Attributes);

    [Theory]
    [MemberData(nameof(Tuples))]
    public void Unmarshall_ElementNames_ReadsTuple(StoredCase stored) =>
        stored.Unmarshall().Should().BeEquivalentTo(stored.Value);

    [Theory]
    [MemberData(nameof(TuplesWithNull))]
    public void Marshall_NullInRequiredElement_ReportsElement(Action marshall, string element) =>
        marshall.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage($"The value is null or missing, but the data member is not nullable. To allow this, make the data member nullable. (Data member '{element}')")
            .Which.MemberName.Should().Be(element);

    [Theory]
    [MemberData(nameof(AttributesWithoutElement))]
    public void Unmarshall_RequiredElementIsMissing_ReportsElement(Action unmarshall, string element) =>
        unmarshall.Should().ThrowExactly<DynamoDBMarshallingException>()
            .WithMessage($"The value is null or missing, but the data member is not nullable. To allow this, make the data member nullable. (Data member '{element}')")
            .Which.MemberName.Should().Be(element);

    public sealed record NullableTuples((int X, int Y)? Point, (int X, int Y, int Z)? Space);
}
