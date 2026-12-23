using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Attributes;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Deserialize;

[DynamoDBMarshaller(EntityType = typeof(ConstructorOnlyClass))]
[DynamoDBMarshaller(EntityType = typeof(ObjectInitializerOnlyClass))]
[DynamoDBMarshaller(EntityType = typeof(ObjectInitializerMixedWithConstructorClass))]
[DynamoDBMarshaller(EntityType = typeof(ConstructorClassWithMixedName))]
[DynamoDBMarshaller(EntityType = typeof(ConstructorWithFallback))]
[DynamoDBMarshaller(EntityType = typeof(ConstructorWithSharedParameter))]
[DynamoDBMarshaller(EntityType = typeof(ConstructorWithRequiredMember))]
[DynamoDBMarshaller(EntityType = typeof(ConstructorWithTwoSources))]
[DynamoDBMarshaller(EntityType = typeof(ConstructorWithOriginal))]
[DynamoDBMarshaller(EntityType = typeof(ConstructorWithRequiredFallback))]
[DynamoDBMarshaller(EntityType = typeof(ConstructorThatIsNotNeeded))]
[DynamoDBMarshaller(EntityType = typeof(ConstructorThatRejectsNull))]
[DynamoDBMarshaller(EntityType = typeof(ConstructorWithComputedMember))]
[DynamoDBMarshaller(EntityType = typeof(ConstructorWithFallbackForSettableMember))]
[DynamoDBMarshaller(EntityType = typeof(InlinedRecord))]
[DynamoDBMarshaller(EntityType = typeof(ExplicitConstructorRecord))]
[DynamoDBMarshaller(EntityType = typeof(InlineRecordWithNestedRecord))]
[DynamoDBMarshaller(EntityType = typeof(ClassWithConstructorThatObjectInitializerShouldOnlyBeUsed),
    AccessName = "InitializerOnly")]
[DynamoDBMarshaller(EntityType = typeof(ClassWithConstructorThatShouldOnlyBeUsed), AccessName = "ConstructorOnly")]
public partial class InitializationTests
{
    [Fact]
    public void ClassWithConstructorThatObjectInitializerShouldOnlyBeUsed_Deserialize_ShouldNotThrow()
    {
        var act = () => InitializerOnly.Unmarshall(new Dictionary<string, AttributeValue>
        {
            { "First", new AttributeValue { S = "ABC" } }
        });

        act.Should().NotThrow();
    }

    [Fact]
    public void ClassWithConstructorThatShouldOnlyBeUsed_Deserialize_ShouldNotThrow()
    {
        var act = () => ConstructorOnly.Unmarshall(new Dictionary<string, AttributeValue>
        {
            { "First", new AttributeValue { S = "ABC" } }
        });

        act.Should().NotThrow();
    }

    [Fact]
    public void ConstructorOnlyClass_FindCorrespondingDataMember_ShouldSucceed()
    {
        var deserializeClass = ConstructorOnlyClassMarshaller.Unmarshall(
            new Dictionary<string, AttributeValue>
            {
                {
                    "Prop1", new AttributeValue { S = "Hello" }
                }
            }
        );

        deserializeClass.Should().NotBeNull();
        deserializeClass.Prop1.Should().Be("Hello");
    }

    [Fact]
    public void ObjectInitializerOnlyClass_FindCorrespondingDataMember_ShouldSucceed()
    {
        var @class = new ObjectInitializerOnlyClass { Prop2 = "Hello" };
        var serializedClass = ObjectInitializerOnlyClassMarshaller.Marshall(@class);
        var deserializeClass = ObjectInitializerOnlyClassMarshaller.Unmarshall(serializedClass);

        deserializeClass.Should().NotBeNull();
        deserializeClass.Prop2.Should().Be(@class.Prop2);
    }

    [Fact]
    public void ObjectInitializerMixedWithConstructorClass_FindCorrespondingDataMember_ShouldSucceed()
    {
        var deserializeClass = ObjectInitializerMixedWithConstructorClassMarshaller.Unmarshall(
            new Dictionary<string, AttributeValue>
            {
                { "Prop3", new AttributeValue { S = "Hello" } },
                { "Prop4", new AttributeValue { S = "Hello2" } }
            });

        deserializeClass.Should().NotBeNull();
        deserializeClass.Prop3.Should().Be("Hello");
        deserializeClass.Prop4.Should().Be("Hello2");
    }

    [Fact]
    public void ConstructorClassWithMixedName_FindCorrespondingDataMember_ShouldSucceed()
    {
        var result = ConstructorClassWithMixedNameMarshaller.Unmarshall(new Dictionary<string, AttributeValue>
        {
            { "SomethingElse", new AttributeValue { S = "Hello" } }
        });

        result.SomethingElse.Should().Be("Hello");
    }

    [Fact]
    public void Unmarshall_ConstructorWithFallback_UsesSavedValues()
    {
        var result = ConstructorWithFallbackMarshaller.Unmarshall(ConstructorWithFallbackMarshaller.Marshall(new ConstructorWithFallback("a", 5)));

        result.Id.Should().Be("a");
        result.Count.Should().Be(5);
    }

    [Fact]
    public void Unmarshall_ParameterThatSetsTwoMembers_UsesDirectAssignment()
    {
        var result = ConstructorWithSharedParameterMarshaller.Unmarshall(ConstructorWithSharedParameterMarshaller.Marshall(new ConstructorWithSharedParameter(null)));

        result.Name.Should().BeNull();
        result.Display.Should().Be("Unknown");
    }

    [Fact]
    public void Unmarshall_MemberSetFromTwoParameters_KeepsBothMembers()
    {
        var result = ConstructorWithTwoSourcesMarshaller.Unmarshall(ConstructorWithTwoSourcesMarshaller.Marshall(new ConstructorWithTwoSources("a", "b")));

        result.Name.Should().Be("a");
        result.Email.Should().Be("b");
    }

    [Fact]
    public void Unmarshall_ParameterSetsReadOnlyAndSettableMember_KeepsBothMembers()
    {
        var result = ConstructorWithOriginalMarshaller.Unmarshall(ConstructorWithOriginalMarshaller.Marshall(new ConstructorWithOriginal("a") { Name = "b" }));

        result.Name.Should().Be("b");
        result.Original.Should().Be("a");
    }

    [Fact]
    public void Unmarshall_FallbackForRequiredParameter_KeepsSavedNull()
    {
        ConstructorWithRequiredFallbackMarshaller.Unmarshall(ConstructorWithRequiredFallbackMarshaller.Marshall(new ConstructorWithRequiredFallback("a") { Name = null })).Name.Should().BeNull();
    }

    [Fact]
    public void Unmarshall_FallbackAndOtherConstructor_UsesOtherConstructor()
    {
        var element = new ConstructorThatIsNotNeeded { Name = "a", Count = null };

        ConstructorThatIsNotNeededMarshaller.Unmarshall(ConstructorThatIsNotNeededMarshaller.Marshall(element)).Should().Be(element);
    }

    [Fact]
    public void Unmarshall_OptionalParameterRejectsNull_SetsMemberAfterwards()
    {
        ConstructorThatRejectsNullMarshaller.Unmarshall(ConstructorThatRejectsNullMarshaller.Marshall(new ConstructorThatRejectsNull(1) { Name = null })).Name.Should().BeNull();
    }

    [Fact]
    public void Unmarshall_OptionalParameterNamedAsComputedMember_UsesSavedValues()
    {
        var result = ConstructorWithComputedMemberMarshaller.Unmarshall(ConstructorWithComputedMemberMarshaller.Marshall(new ConstructorWithComputedMember("a", true)));

        result.Id.Should().Be("a");
        result.Paid.Should().BeTrue();
    }

    [Fact]
    public void Unmarshall_ConstructorSetsRequiredMember_UsesSavedValues()
    {
        var result = ConstructorWithRequiredMemberMarshaller.Unmarshall(ConstructorWithRequiredMemberMarshaller.Marshall(new ConstructorWithRequiredMember("a", 5) { Name = "a" }));

        result.Name.Should().Be("a");
        result.Count.Should().Be(5);
    }

    [Fact]
    public void Unmarshall_FallbackForSettableMember_KeepsSavedNull()
    {
        var attributeValues = ConstructorWithFallbackForSettableMemberMarshaller.Marshall(new ConstructorWithFallbackForSettableMember { Name = null });

        ConstructorWithFallbackForSettableMemberMarshaller.Unmarshall(attributeValues).Name.Should().BeNull();
    }

    [Fact]
    public void InlineRecord_FindingCorrespondingDataMembers_ShouldSucceed()
    {
        var inlinedRecord = InlinedRecordMarshaller.Unmarshall(new Dictionary<string, AttributeValue>
        {
            { "FirstProperty", new AttributeValue { S = "Hello" } },
            { "SecondProperty", new AttributeValue { S = "World" } }
        });

        inlinedRecord.FirstProperty.Should().Be("Hello");
        inlinedRecord.SecondProperty.Should().Be("World");
    }

    [Fact]
    public void ExplicitConstructorRecord_FindingCorrespondingDataMembers_ShouldSucceed()
    {
        var inlinedRecord = ExplicitConstructorRecordMarshaller.Unmarshall(new Dictionary<string, AttributeValue>
        {
            { "FirstProperty", new AttributeValue { S = "Hello" } },
            { "SecondProperty", new AttributeValue { S = "World" } }
        });

        inlinedRecord.FirstProperty.Should().Be("Hello");
        inlinedRecord.SecondProperty.Should().Be("World");
    }
}

public record InlineRecordWithNestedRecord(string One, InlineRecordWithNestedRecord.InlinedNestedRecord Test)
{
    public record InlinedNestedRecord(string Two);
}

public record InlinedRecord(string FirstProperty, string SecondProperty);

public class ClassWithConstructorThatObjectInitializerShouldOnlyBeUsed
{
    public ClassWithConstructorThatObjectInitializerShouldOnlyBeUsed(string first)
    {
        throw new Exception("PARAMETERIZED CTOR SHOULD NOT BE ACCESSED");
    }

    public ClassWithConstructorThatObjectInitializerShouldOnlyBeUsed()
    {
    }

    public string? First { get; init; }
}

public class ClassWithConstructorThatShouldOnlyBeUsed
{
    [DynamoDBMarshallerConstructor]
    public ClassWithConstructorThatShouldOnlyBeUsed(string first)
    {
        First = first;
    }

    public ClassWithConstructorThatShouldOnlyBeUsed()
    {
        throw new Exception("EMPTY CTOR SHOULD NOT BE ACCESSED");
    }

    public string First { get; init; }
}

public record ExplicitConstructorRecord
{
    [DynamoDBMarshallerConstructor]
    public ExplicitConstructorRecord(string first, string second)
    {
        FirstProperty = first;
        SecondProperty = second;
    }

    public string FirstProperty { get; }
    public string SecondProperty { get; }
}

public class ConstructorOnlyClass
{
    [DynamoDBMarshallerConstructor]
    public ConstructorOnlyClass(string prop1)
    {
        Prop1 = prop1;
    }

    public string Prop1 { get; }
}

public class ObjectInitializerOnlyClass
{
    public string? Prop2 { get; init; }
}

public class ObjectInitializerMixedWithConstructorClass
{
    [DynamoDBMarshallerConstructor]
    public ObjectInitializerMixedWithConstructorClass(string prop3)
    {
        Prop3 = prop3;
    }

    public string Prop3 { get; }
    public string? Prop4 { get; init; }
}

public class ConstructorClassWithMixedName
{
    [DynamoDBMarshallerConstructor]
    public ConstructorClassWithMixedName(string something)
    {
        SomethingElse = something;
    }

    public string SomethingElse { get; }
}

public class ConstructorWithFallback
{
    [DynamoDBMarshallerConstructor]
    public ConstructorWithFallback(string id, int? count = null)
    {
        Id = id ?? throw new ArgumentNullException(nameof(id));
        Count = count ?? 1;
    }

    public string Id { get; }
    public int Count { get; }
}

public class ConstructorWithSharedParameter
{
    [DynamoDBMarshallerConstructor]
    public ConstructorWithSharedParameter(string? name)
    {
        Display = name ?? "Unknown";
        Name = name;
    }

    public string Display { get; }
    public string? Name { get; }
}

public class ConstructorWithTwoSources
{
    [DynamoDBMarshallerConstructor]
    public ConstructorWithTwoSources(string? name, string? email = null)
    {
        if (name is not null)
            Name = name;
        else
            Name = email;
        Email = email;
    }

    public string? Name { get; }
    public string? Email { get; }
}

public class ConstructorWithOriginal
{
    [DynamoDBMarshallerConstructor]
    public ConstructorWithOriginal(string name)
    {
        Name = name;
        Original = name;
    }

    public string Name { get; set; }
    public string Original { get; }
}

public class ConstructorWithRequiredFallback
{
    [DynamoDBMarshallerConstructor]
    public ConstructorWithRequiredFallback(string? name)
    {
        Name = name ?? "Unknown";
    }

    public string? Name { get; set; }
}

public record struct ConstructorThatIsNotNeeded
{
    [DynamoDBMarshallerConstructor]
    public ConstructorThatIsNotNeeded(string csv, int? count)
    {
        Name = csv.Trim();
        Count = count ?? 1;
    }

    public string? Name { get; set; }
    public int? Count { get; set; }
}

public class ConstructorThatRejectsNull
{
    [DynamoDBMarshallerConstructor]
    public ConstructorThatRejectsNull(int count, string? name = "Unknown")
    {
        Count = count;
        Name = name ?? throw new ArgumentNullException(nameof(name));
    }

    public string? Name { get; set; }
    public int Count { get; }
}

public class ConstructorWithComputedMember
{
    [DynamoDBMarshallerConstructor]
    public ConstructorWithComputedMember(string id, bool paid = false)
    {
        Id = id;
        PaidAt = paid ? "Today" : null;
    }

    public string Id { get; }
    public string? PaidAt { get; set; }
    public bool Paid => PaidAt is not null;
}

public class ConstructorWithRequiredMember
{
    [DynamoDBMarshallerConstructor]
    public ConstructorWithRequiredMember(string name, int count)
    {
        Name = name;
        Count = count;
    }

    public required string Name { get; init; }
    public int Count { get; }
}

public class ConstructorWithFallbackForSettableMember
{
    [DynamoDBMarshallerConstructor]
    public ConstructorWithFallbackForSettableMember(string? name = null)
    {
        Name = name ?? "Unknown";
    }

    public string? Name { get; set; }
}
