using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;

namespace DynamoDBGenerator.SourceGenerator.Tests.Collections;

[DynamoDBMarshaller(EntityType = typeof(Revisions))]
public sealed partial class TypeParameterTests
{
    private static Revisions Value() => new(
        Number: new() { Value = 1, Previous = [3, 2], Next = [4] },
        Text: new() { Value = "b", Previous = ["c", null], Next = ["a"] },
        OptionalNumber: new() { Value = null, Previous = [6, null], Next = [null, 5] });

    private static Dictionary<string, AttributeValue> Attributes() => new()
    {
        ["Number"] = new()
        {
            M = new()
            {
                ["Value"] = new() { N = "1" },
                ["Previous"] = new() { L = [new() { N = "3" }, new() { N = "2" }] },
                ["Next"] = new() { L = [new() { N = "4" }] }
            }
        },
        ["Text"] = new()
        {
            M = new()
            {
                ["Value"] = new() { S = "b" },
                ["Previous"] = new() { L = [new() { S = "c" }, new() { NULL = true }] },
                ["Next"] = new() { L = [new() { S = "a" }] }
            }
        },
        ["OptionalNumber"] = new()
        {
            M = new()
            {
                ["Previous"] = new() { L = [new() { N = "6" }, new() { NULL = true }] },
                ["Next"] = new() { L = [new() { NULL = true }, new() { N = "5" }] }
            }
        }
    };

    [Fact]
    public void Marshall_NullableTypeParameter_WritesNullElements() =>
        RevisionsMarshaller.Marshall(Value()).Should().BeEquivalentTo(Attributes());

    [Fact]
    public void Unmarshall_NullableTypeParameter_ReadsNullElements() =>
        RevisionsMarshaller.Unmarshall(Attributes()).Should().BeEquivalentTo(Value());

    public sealed record Revisions(Versioned<int> Number, Versioned<string> Text, Versioned<int?> OptionalNumber);

    public sealed class Versioned<T>
    {
        public T? Value { get; set; }
        public List<T?> Previous { get; set; } = [];
        public List<T>? Next { get; set; }
    }
}
