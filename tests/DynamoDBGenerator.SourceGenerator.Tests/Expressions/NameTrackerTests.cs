using DynamoDBGenerator.Attributes;

namespace DynamoDBGenerator.SourceGenerator.Tests.Expressions;

[DynamoDBMarshaller(EntityType = typeof(Company))]
[DynamoDBMarshaller(EntityType = typeof(Node))]
[DynamoDBMarshaller(EntityType = typeof(Tuples))]
[DynamoDBMarshaller(EntityType = typeof(InheritedMember))]
[DynamoDBMarshaller(EntityType = typeof(RenamedKeys))]
[DynamoDBMarshaller(EntityType = typeof(OverriddenKeys))]
[DynamoDBMarshaller(EntityType = typeof(IndexKeysFirst))]
[DynamoDBMarshaller(EntityType = typeof(KeysWithSameName))]
[DynamoDBMarshaller(EntityType = typeof(MembersWithSameName))]
[DynamoDBMarshaller(EntityType = typeof(RangeKeyOnly))]
public sealed partial class NameTrackerTests
{
    [Fact]
    public void ToString_Root_ThrowsNotImplemented()
    {
        var act = () => CompanyMarshaller.AttributeExpressionNameTracker().ToString();

        act.Should().ThrowExactly<NotSupportedException>().WithMessage("The whole item cannot be used in an expression. Use its members instead.");
    }

    [Fact]
    public void AccessedNames_SameNameInSeveralPaths_ReturnsNameOnce()
    {
        var names = CompanyMarshaller.AttributeExpressionNameTracker();

        names.Owner.Name.Should().Be("#Owner.#Name");
        names.Contact.Name.Should().Be("#Contact.#Name");
        names.Contact.Home.Street.Should().Be("#Contact.#Home.#Street");

        // ToDictionary throws if a name is returned twice.
        AccessedNames(names).ToDictionary().Should().BeEquivalentTo(new Dictionary<string, string>
        {
            ["#Owner"] = "Owner",
            ["#Contact"] = "Contact",
            ["#Name"] = "Name",
            ["#Home"] = "Home",
            ["#Street"] = "Street"
        });
    }

    [Fact]
    public void AccessedNames_WholeNestedObjects_ReturnsNameAndParents()
    {
        var names = CompanyMarshaller.AttributeExpressionNameTracker();

        names.Owner.ToString().Should().Be("#Owner");
        names.Contact.Home.ToString().Should().Be("#Contact.#Home");

        AccessedNames(names).ToDictionary().Should().BeEquivalentTo(new Dictionary<string, string>
        {
            ["#Owner"] = "Owner",
            ["#Contact"] = "Contact",
            ["#Home"] = "Home"
        });
    }

    [Fact]
    public void AccessedNames_SelfReferencingType_ReturnsNameOnce()
    {
        var names = NodeMarshaller.AttributeExpressionNameTracker();

        names.Next.Next.Next.First.Should().Be("#Next.#Next.#Next.#First");
        names.Next.Next.Second.Should().Be("#Next.#Next.#Second");

        AccessedNames(names).ToDictionary().Should().BeEquivalentTo(new Dictionary<string, string>
        {
            ["#Next"] = "Next",
            ["#First"] = "First",
            ["#Second"] = "Second"
        });
    }

    [Fact]
    public void AccessedNames_CalledTwice_ReturnsSameNames()
    {
        var names = CompanyMarshaller.AttributeExpressionNameTracker();
        names.Owner.Name.Should().Be("#Owner.#Name");
        var expected = new Dictionary<string, string> { ["#Owner"] = "Owner", ["#Name"] = "Name" };

        AccessedNames(names).ToDictionary().Should().BeEquivalentTo(expected);
        AccessedNames(names).ToDictionary().Should().BeEquivalentTo(expected);
    }

    [Fact]
    public void AccessedNames_NamedAndUnnamedTuplesOfSameTypes_ReturnsBoth()
    {
        var names = TuplesMarshaller.AttributeExpressionNameTracker();

        names.Unnamed.Item1.Should().Be("#Unnamed.#Item1");
        names.Named.Item1.Should().Be("#Named.#Item1");
        names.OtherNames.Count.Should().Be("#OtherNames.#Count");

        AccessedNames(names).ToDictionary().Should().BeEquivalentTo(new Dictionary<string, string>
        {
            ["#Unnamed"] = "Unnamed",
            ["#Named"] = "Named",
            ["#Item1"] = "Item1",
            ["#OtherNames"] = "OtherNames",
            ["#Count"] = "Count"
        });
    }

    [Fact]
    public void AccessedNames_InheritedMemberWithAttributeName_ReturnsAttributeName()
    {
        var names = InheritedMemberMarshaller.AttributeExpressionNameTracker();

        names.Member.Should().Be("#Renamed");

        AccessedNames(names).ToDictionary().Should().BeEquivalentTo(new Dictionary<string, string> { ["#Renamed"] = "Renamed" });
    }

    public static IEnumerable<TheoryDataRow<IAttributeExpressionNameTracker, string, string, string?, string?>> Keys =>
    [
        new(RenamedKeysMarshaller.AttributeExpressionNameTracker(), "#order_002D_id", "order-id", "#line_002D_number", "line-number") { Label = "Renamed" },
        new(OverriddenKeysMarshaller.AttributeExpressionNameTracker(), "#Id", "Id", "#Number", "Number") { Label = "Attributes on the overridden members" },
        new(IndexKeysFirstMarshaller.AttributeExpressionNameTracker(), "#Id", "Id", null, null) { Label = "After the keys of an index, without a range key" },
        new(KeysWithSameNameMarshaller.AttributeExpressionNameTracker(), "#PartitionKey", "PartitionKey", "#RangeKey", "RangeKey") { Label = "Named PartitionKey and RangeKey" }
    ];

    [Theory]
    [MemberData(nameof(Keys))]
    public void Keys_TypeWithHashKey_TracksOnlyTheKeyThatIsRead(IAttributeExpressionNameTracker names, string partitionKey, string partitionKeyName, string? rangeKey, string? rangeKeyName)
    {
        names.AccessedNames().Should().BeEmpty();

        names.PartitionKey.Should().Be(partitionKey);
        names.AccessedNames().ToDictionary().Should().BeEquivalentTo(new Dictionary<string, string> { [partitionKey] = partitionKeyName });

        names.RangeKey.Should().Be(rangeKey);
        names.AccessedNames().Select(x => x.Value).Should().BeEquivalentTo(((string?[])[partitionKeyName, rangeKeyName]).OfType<string>(), x => x.WithoutStrictOrdering());
    }

    [Fact]
    public void Keys_OtherMembersWithSameName_KeepsBoth()
    {
        var names = MembersWithSameNameMarshaller.AttributeExpressionNameTracker();

        names.PartitionKey.Street.Should().Be("#PartitionKey.#Street");
        names.RangeKey.Should().Be("#RangeKey");
        PartitionKey(names).Should().Be("#Id");
        RangeKey(names).Should().Be("#Number");
    }

    [Fact]
    public void Keys_GeneratedType_AreOnlyVisibleThroughInterface() =>
        typeof(RenamedKeysNames).GetProperties().Select(x => x.Name).Should().BeEquivalentTo(["Number", "Id"]);

    [Fact]
    public void Keys_NoHashKeyMember_ReportsType()
    {
        var names = RangeKeyOnlyMarshaller.AttributeExpressionNameTracker();

        foreach (var act in (Func<object?>[])[() => PartitionKey(names), () => RangeKey(names)])
            act.Should().ThrowExactly<InvalidOperationException>()
                .WithMessage("'DynamoDBGenerator.SourceGenerator.Tests.Expressions.NameTrackerTests.RangeKeyOnly' has no partition key. Add [DynamoDBHashKey] to the data member that is the partition key of the table.");
    }

    [Fact]
    public void Keys_TrackerWithoutImplementation_ReportsTrackerAndKey()
    {
        foreach (var (act, key) in ((Func<object?>, string)[])[(() => PartitionKey(new OlderNames()), "PartitionKey"), (() => RangeKey(new OlderNames()), "RangeKey")])
            act.Should().ThrowExactly<InvalidOperationException>()
                .WithMessage($"'DynamoDBGenerator.SourceGenerator.Tests.Expressions.NameTrackerTests+OlderNames' does not provide '{key}'. If it is generated, build its project with DynamoDBGenerator 3.1.0 or later. If it is written by hand, implement '{key}'.");
    }

    private static string? RangeKey<T>(T names) where T : IAttributeExpressionNameTracker => names.RangeKey;

    private static string PartitionKey<T>(T names) where T : IAttributeExpressionNameTracker => names.PartitionKey;

    private static IEnumerable<KeyValuePair<string, string>> AccessedNames(IAttributeExpressionNameTracker names) => names.AccessedNames();

    public sealed record Company(Company.Person Owner, Company.Person Contact)
    {
        public sealed record Person(string Name, Address Home);

        public sealed record Address(string Street);
    }

    public sealed record Node(string First, Node Next, string Second);

    public sealed record Tuples((string, int) Unnamed, (string Item1, int Item2) Named, (string Name, int Count) OtherNames);

    public class NamedMember
    {
        [DynamoDBProperty("Renamed")]
        public string? Member { get; set; }
    }

    public sealed class InheritedMember : NamedMember;

    public sealed record RenamedKeys([property: DynamoDBRangeKey("line-number")] int Number, [property: DynamoDBHashKey("order-id")] string Id);

    public class KeysBase
    {
        [DynamoDBHashKey]
        public virtual string? Id { get; set; }

        [DynamoDBRangeKey]
        public virtual int Number { get; set; }
    }

    public sealed class OverriddenKeys : KeysBase
    {
        public override string? Id { get; set; }
        public override int Number { get; set; }
    }

    public sealed record IndexKeysFirst(
        [property: DynamoDBGlobalSecondaryIndexHashKey("index")] string Status,
        [property: DynamoDBGlobalSecondaryIndexRangeKey("index")] string Date,
        [property: DynamoDBHashKey] string Id);

    public sealed record KeysWithSameName([property: DynamoDBHashKey] string PartitionKey, [property: DynamoDBRangeKey] string RangeKey);

    public sealed record MembersWithSameName([property: DynamoDBHashKey] string Id, [property: DynamoDBRangeKey] int Number, Company.Address PartitionKey, string RangeKey);

    public sealed record RangeKeyOnly([property: DynamoDBRangeKey] string Id);

    private readonly struct OlderNames : IAttributeExpressionNameTracker
    {
        public IEnumerable<KeyValuePair<string, string>> AccessedNames() => [];
    }
}
