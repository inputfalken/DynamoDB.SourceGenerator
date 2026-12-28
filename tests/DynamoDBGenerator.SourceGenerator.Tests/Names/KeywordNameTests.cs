using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Converters;
using DynamoDBGenerator.Extensions;
using DynamoDBGenerator.Options;
using DynamoDBGenerator.SourceGenerator.Tests.Names.@namespace;
using DynamoDBGenerator.SourceGenerator.Tests.Objects;
using DynamoDBGenerator.SourceGenerator.Tests.Support;

namespace DynamoDBGenerator.SourceGenerator.Tests.Names
{
    public sealed class KeywordNameTests
    {
        private static readonly KeywordMembers KeywordMembersElement = new()
        {
            entity = new() { Name = "a" },
            @class = new() { Name = "b" },
            @event = "c",
            Tuple = ("d", "e")
        };

        public static IEnumerable<TheoryDataRow<StoredCase>> Objects =>
        [
            ObjectRows.Stored(
                KeywordMembers.KeywordMembersMarshaller,
                KeywordMembersElement,
                new()
                {
                    ["entity"] = new() { M = new() { ["Name"] = new() { S = "a" } } },
                    ["class"] = new() { M = new() { ["Name"] = new() { S = "b" } } },
                    ["event"] = new() { S = "c" },
                    ["Tuple"] = new() { M = new() { ["new"] = new() { S = "d" }, ["other"] = new() { S = "e" } } }
                }
            ),
            ObjectRows.Stored(
                KeywordMembers.KeywordRecordMarshaller,
                new("a"),
                new() { ["event"] = new() { S = "a" } }
            ),
            ObjectRows.Stored(
                KeywordMembers.KeywordConstructorMarshaller,
                new("a"),
                new() { ["event"] = new() { S = "a" } }
            ),
            ObjectRows.Stored(
                @required.requiredMarshaller,
                new() { Child = new() { Name = "a" }, Converted = new("b") },
                new()
                {
                    ["Child"] = new() { M = new() { ["Name"] = new() { S = "a" } } },
                    ["Converted"] = new() { S = "b" }
                }
            )
        ];

        [Theory]
        [MemberData(nameof(Objects))]
        public void Marshall_KeywordNames_WritesNamesWithoutPrefix(StoredCase stored) =>
            stored.Marshall().Should().BeEquivalentTo(stored.Attributes);

        [Theory]
        [MemberData(nameof(Objects))]
        public void Unmarshall_KeywordNames_ReadsNamesWithoutPrefix(StoredCase stored) =>
            stored.Unmarshall().Should().BeEquivalentTo(stored.Value);

        [Fact]
        public void ToAttributeExpression_KeywordMembers_UsesNamesWithoutPrefix()
        {
            var result = KeywordMembers.KeywordMembersMarshaller.ToAttributeExpression(
                KeywordMembersElement,
                (x, y) => $"{x.entity.Name} = {y.entity.Name} AND {x.@class.Name} = {y.@class.Name} AND {x.@event} = {y.@event}"
            );

            result.Expressions.Should().Equal("#entity.#Name = :p1 AND #class.#Name = :p2 AND #event = :p3");
            result.Names.Should().BeEquivalentTo(new Dictionary<string, string>
            {
                ["#entity"] = "entity",
                ["#class"] = "class",
                ["#event"] = "event",
                ["#Name"] = "Name"
            });
            result.Values.Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
            {
                [":p1"] = new() { S = "a" },
                [":p2"] = new() { S = "b" },
                [":p3"] = new() { S = "c" }
            });
        }

        [Fact]
        public void ToAttributeExpression_KeywordTypes_UsesNestedNamesAndValues()
        {
            var result = @required.requiredMarshaller.ToAttributeExpression(
                new() { Child = new() { Name = "a" }, Converted = new("b") },
                (x, y) => $"{x.Child.Name} = {y.Child.Name} AND {x.Converted} = {y.Converted}"
            );

            result.Expressions.Should().Equal("#Child.#Name = :p1 AND #Converted = :p2");
            result.Values.Should().BeEquivalentTo(new Dictionary<string, AttributeValue>
            {
                [":p1"] = new() { S = "a" },
                [":p2"] = new() { S = "b" }
            });
        }
    }

    [DynamoDBMarshaller]
    [DynamoDBMarshaller(EntityType = typeof(KeywordRecord))]
    [DynamoDBMarshaller(EntityType = typeof(KeywordConstructor))]
    public sealed partial class KeywordMembers
    {
        public Nested? entity { get; set; }
        public Nested? @class { get; set; }
        [DynamoDBHashKey]
        public string? @event { get; set; }
        public (string? @new, string? other) Tuple { get; set; }

        public sealed class Nested
        {
            public string? Name { get; set; }
        }

        public sealed record KeywordRecord(string? @event);

        public sealed class KeywordConstructor
        {
            [DynamoDBMarshallerConstructor]
            public KeywordConstructor(string? @event)
            {
                this.@event = @event;
            }

            public string? @event { get; }
        }
    }
}

namespace DynamoDBGenerator.SourceGenerator.Tests.Names.@namespace
{
    [DynamoDbMarshallerOptions(Converters = typeof(@params))]
    [DynamoDBMarshaller]
    public sealed partial class @required
    {
        public @struct? Child { get; set; }
        public @event? Converted { get; set; }

        public sealed class @struct
        {
            public string? Name { get; set; }
        }
    }

    public sealed record @event(string Value);

    public sealed class @params : AttributeValueConverters
    {
        public EventConverter @default { get; } = new();
    }

    public sealed class EventConverter : IReferenceTypeConverter<@event>
    {
        public @event? Read(AttributeValue attributeValue) => new(attributeValue.S);

        public AttributeValue Write(@event element) => new() { S = element.Value };
    }
}
