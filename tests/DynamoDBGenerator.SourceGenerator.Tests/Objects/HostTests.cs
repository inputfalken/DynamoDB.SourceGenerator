using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Options;
using DynamoDBGenerator.SourceGenerator.Tests.Support;

namespace DynamoDBGenerator.SourceGenerator.Tests.Objects
{
    public sealed class HostTests
    {
        public static IEnumerable<TheoryDataRow<StoredCase>> Hosts =>
        [
            ObjectRows.Stored(
                RecordHost.RecordHostMarshaller,
                new() { Name = "a" },
                new() { ["Name"] = new() { S = "a" } }
            ),
            ObjectRows.Stored(
                StructHost.StructHostMarshaller,
                new() { Id = "a", Count = 1 },
                new() { ["Id"] = new() { S = "a" }, ["Count"] = new() { N = "1" } }
            ),
            ObjectRows.Stored(
                RecordStructHost.RecordStructHostMarshaller,
                new("a") { Count = 1 },
                new() { ["Id"] = new() { S = "a" }, ["Count"] = new() { N = "1" } }
            ),
            ObjectRows.Stored(
                ReadOnlyRecordStructHost.ReadOnlyRecordStructHostMarshaller,
                new(DayOfWeek.Friday),
                new() { ["Day"] = new() { S = "Friday" } }
            ),
            ObjectRows.Stored(
                HostInSeveralParts.First,
                new() { Name = "a" },
                new() { ["Name"] = new() { S = "a" } }
            ),
            ObjectRows.Stored(
                HostInSeveralParts.Second,
                new() { Name = "a" },
                new() { ["Name"] = new() { S = "a" } }
            ),
            ObjectRows.Stored(
                HostNamespaceA.Host.HostMarshaller,
                new(new(1)),
                new() { ["PropertyA"] = new() { M = new() { ["Number"] = new() { N = "1" } } } }
            ),
            ObjectRows.Stored(
                HostNamespaceB.Host.HostMarshaller,
                new(new(2)),
                new() { ["PropertyB"] = new() { M = new() { ["Number"] = new() { N = "2" } } } }
            ),
            ObjectRows.Stored(
                GlobalNamespaceHost.GlobalNamespaceHostMarshaller,
                new() { Name = "a" },
                new() { ["Name"] = new() { S = "a" } }
            )
        ];

        [Theory]
        [MemberData(nameof(Hosts))]
        public void Marshall_TypeWithMarshaller_WritesItsMembers(StoredCase stored) =>
            stored.Marshall().Should().BeEquivalentTo(stored.Attributes);

        [Theory]
        [MemberData(nameof(Hosts))]
        public void Unmarshall_TypeWithMarshaller_ReadsItsMembers(StoredCase stored) =>
            stored.Unmarshall().Should().BeEquivalentTo(stored.Value);

        [Fact]
        public void Marshaller_UsedByStaticFieldOfHost_IsInitialized() =>
            HostWithStaticField.Key.Should().BeEquivalentTo(new Dictionary<string, AttributeValue> { ["Id"] = new() { S = "a" } });

        [Fact]
        public void Marshaller_ReadTwice_IsSameInstance() =>
            RecordHost.RecordHostMarshaller.Should().BeSameAs(RecordHost.RecordHostMarshaller);

        [Theory]
        [InlineData(typeof(HostNamespaceA.Host))]
        [InlineData(typeof(HostNamespaceB.Host))]
        public void GeneratedTypes_NestedMember_AreNamedAfterMemberType(Type host) =>
            host.GetNestedTypes().Select(x => x.Name).Should().Contain(["HostNames", "HostValues", "SharedMemberNames", "SharedMemberValues"]);
    }

    [DynamoDBMarshaller]
    public sealed partial record RecordHost
    {
        public string? Name { get; set; }
    }

    [DynamoDBMarshaller]
    public partial struct StructHost
    {
        public string Id { get; set; }
        public int Count { get; set; }
    }

    [DynamoDBMarshaller]
    public partial record struct RecordStructHost(string Id)
    {
        public int Count { get; set; }
    }

    [DynamoDBMarshaller]
    [DynamoDbMarshallerOptions(EnumConversion = EnumConversion.Name)]
    public readonly partial record struct ReadOnlyRecordStructHost(DayOfWeek Day);

    [DynamoDBMarshaller(AccessName = "First")]
    public sealed partial class HostInSeveralParts
    {
        public string? Name { get; set; }
    }

    [DynamoDBMarshaller(AccessName = "Second")]
    public sealed partial class HostInSeveralParts;

    [DynamoDBMarshaller]
    public sealed partial record HostWithStaticField([property: DynamoDBHashKey] string Id)
    {
        public static readonly Dictionary<string, AttributeValue> Key = HostWithStaticFieldMarshaller.PrimaryKeyMarshaller.PartitionKey("a");
    }

    public sealed record SharedMember(int Number);
}

namespace DynamoDBGenerator.SourceGenerator.Tests.Objects.HostNamespaceA
{
    [DynamoDBMarshaller]
    public sealed partial record Host(SharedMember PropertyA);
}

namespace DynamoDBGenerator.SourceGenerator.Tests.Objects.HostNamespaceB
{
    [DynamoDBMarshaller]
    public sealed partial record Host(SharedMember PropertyB);
}

[DynamoDBMarshaller]
public sealed partial class GlobalNamespaceHost
{
    public string? Name { get; set; }
}
