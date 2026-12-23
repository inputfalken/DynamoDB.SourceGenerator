using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;

namespace DynamoDBGenerator.SourceGenerator.Tests.Objects;

[DynamoDBMarshaller(EntityType = typeof(PropertiesAndFields))]
[DynamoDBMarshaller(EntityType = typeof(OtherKindsOfMembers))]
[DynamoDBMarshaller(EntityType = typeof(NotSettable))]
[DynamoDBMarshaller(EntityType = typeof(NoMembers))]
[DynamoDBMarshaller(EntityType = typeof(ForeignAttributes))]
public sealed partial class MemberTests
{
    [Fact]
    public void Marshall_PropertiesAndFields_LeavesOutIgnored() =>
        PropertiesAndFieldsMarshaller
            .Marshall(new()
            {
                Property = "1",
                MarkedProperty = "2",
                IgnoredProperty = "3",
                Field = "4",
                MarkedField = "5",
                IgnoredField = "6",
                Number = 7
            })
            .Should()
            .BeEquivalentTo(new Dictionary<string, AttributeValue>
            {
                ["Property"] = new() { S = "1" },
                ["MarkedProperty"] = new() { S = "2" },
                ["Field"] = new() { S = "4" },
                ["MarkedField"] = new() { S = "5" },
                ["Number"] = new() { N = "7" }
            });

    [Fact]
    public void Unmarshall_PropertiesAndFields_ReadsAllButIgnored() =>
        PropertiesAndFieldsMarshaller
            .Unmarshall(new()
            {
                ["Property"] = new() { S = "1" },
                ["MarkedProperty"] = new() { S = "2" },
                ["IgnoredProperty"] = new() { S = "3" },
                ["Field"] = new() { S = "4" },
                ["MarkedField"] = new() { S = "5" },
                ["IgnoredField"] = new() { S = "6" },
                ["Number"] = new() { N = "7" }
            })
            .Should()
            .BeEquivalentTo(new PropertiesAndFields
            {
                Property = "1",
                MarkedProperty = "2",
                Field = "4",
                MarkedField = "5",
                Number = 7
            });

    [Fact]
    public void Marshall_MembersWithoutValue_LeavesOutNullAndWritesZero() =>
        PropertiesAndFieldsMarshaller
            .Marshall(new())
            .Should()
            .BeEquivalentTo(new Dictionary<string, AttributeValue> { ["Number"] = new() { N = "0" } });

    [Fact]
    public void Marshall_IndexerStaticAndNonPublicMembers_LeavesThemOut() =>
        OtherKindsOfMembersMarshaller
            .Marshall(new() { Included = 1 })
            .Should()
            .BeEquivalentTo(new Dictionary<string, AttributeValue> { ["Included"] = new() { N = "1" } });

    [Fact]
    public void Marshall_MembersThatCanNotBeSet_WritesValues() =>
        NotSettableMarshaller
            .Marshall(new())
            .Should()
            .BeEquivalentTo(new Dictionary<string, AttributeValue>
            {
                ["ReadOnlyField"] = new() { N = "6" },
                ["GetOnly"] = new() { N = "7" },
                ["PrivateSetter"] = new() { N = "8" },
                ["ProtectedSetter"] = new() { N = "9" },
                ["InternalSetter"] = new() { N = "10" }
            });

    [Fact]
    public void Unmarshall_MembersThatCanNotBeSet_KeepsDefaults() =>
        NotSettableMarshaller
            .Unmarshall(new()
            {
                ["ReadOnlyField"] = new() { N = "1" },
                ["GetOnly"] = new() { N = "1" },
                ["PrivateSetter"] = new() { N = "1" },
                ["ProtectedSetter"] = new() { N = "1" },
                ["InternalSetter"] = new() { N = "1" }
            })
            .Should()
            .BeEquivalentTo(new { ReadOnlyField = 6, GetOnly = 7, PrivateSetter = 8, ProtectedSetter = 9, InternalSetter = 10 });

    [Fact]
    public void Marshall_TypeWithoutMembers_WritesNothing() =>
        NoMembersMarshaller.Marshall(new()).Should().BeEmpty();

    [Fact]
    public void Marshall_AttributesOfOtherLibraryWithSameNames_IgnoresAttributes() =>
        ForeignAttributesMarshaller.Marshall(new() { A = 1, B = 2 }).Should().BeEquivalentTo(
            new Dictionary<string, AttributeValue> { ["A"] = new() { N = "1" }, ["B"] = new() { N = "2" } }
        );

    public sealed class PropertiesAndFields
    {
        public string? Property { get; set; }

        [DynamoDBProperty]
        public string? MarkedProperty { get; set; }

        [DynamoDBIgnore]
        public string? IgnoredProperty { get; set; }

        public string? Field;

        [DynamoDBProperty]
        public string? MarkedField;

        [DynamoDBIgnore]
        public string? IgnoredField;

        public int Number { get; set; }
    }

    public sealed class OtherKindsOfMembers
    {
        public const int Constant = 2;

        public int Included { get; set; }
        public int this[int index] => index;
        public static int Static { get; set; } = 3;
        internal int Internal { get; set; } = 4;
        private int Private { get; set; } = 5;
    }

    public class NotSettable
    {
        public readonly int ReadOnlyField = 6;
        public int GetOnly { get; } = 7;
        public int PrivateSetter { get; private set; } = 8;
        public int ProtectedSetter { get; protected set; } = 9;
        public int InternalSetter { get; internal set; } = 10;
    }

    public sealed class NoMembers;

    public sealed class ForeignAttributes
    {
        [Foreign.DynamoDBIgnore]
        public int A { get; set; }

        [Foreign.DynamoDBHashKey("x")]
        public int B { get; set; }
    }

    private static class Foreign
    {
        [AttributeUsage(AttributeTargets.Property)]
        public sealed class DynamoDBIgnoreAttribute : Attribute;

        [AttributeUsage(AttributeTargets.Property)]
        public sealed class DynamoDBHashKeyAttribute(string name) : Attribute
        {
            public string Name => name;
        }
    }
}
