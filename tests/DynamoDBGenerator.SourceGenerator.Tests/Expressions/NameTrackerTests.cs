using DynamoDBGenerator.Attributes;

namespace DynamoDBGenerator.SourceGenerator.Tests.Expressions;

[DynamoDBMarshaller(EntityType = typeof(Company))]
[DynamoDBMarshaller(EntityType = typeof(Node))]
[DynamoDBMarshaller(EntityType = typeof(Tuples))]
[DynamoDBMarshaller(EntityType = typeof(InheritedMember))]
public sealed partial class NameTrackerTests
{
    [Fact]
    public void ToString_Root_ThrowsNotImplemented()
    {
        var act = () => CompanyMarshaller.AttributeExpressionNameTracker().ToString();

        act.Should().ThrowExactly<NotImplementedException>().WithMessage("The whole item can not be used in an expression, use its members instead.");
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
}
