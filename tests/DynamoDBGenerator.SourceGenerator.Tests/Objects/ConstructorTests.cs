using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.SourceGenerator.Tests.Support;

namespace DynamoDBGenerator.SourceGenerator.Tests.Objects;

[DynamoDBMarshaller(EntityType = typeof(UnmarkedConstructor))]
[DynamoDBMarshaller(EntityType = typeof(MarkedConstructor))]
[DynamoDBMarshaller(EntityType = typeof(OtherParameterName))]
[DynamoDBMarshaller(EntityType = typeof(FallbacksForReadOnlyMembers))]
[DynamoDBMarshaller(EntityType = typeof(TwoReadOnlyMembersFromOneParameter))]
[DynamoDBMarshaller(EntityType = typeof(OneMemberFromTwoParameters))]
[DynamoDBMarshaller(EntityType = typeof(SettableMemberFromSharedParameter))]
[DynamoDBMarshaller(EntityType = typeof(FallbackForSettableMember))]
[DynamoDBMarshaller(EntityType = typeof(OptionalParameterThatRejectsNull))]
[DynamoDBMarshaller(EntityType = typeof(StructWithUnusableConstructor))]
[DynamoDBMarshaller(EntityType = typeof(ParameterNamedAsComputedMember))]
[DynamoDBMarshaller(EntityType = typeof(RequiredMembers))]
[DynamoDBMarshaller(EntityType = typeof(AssignmentToOtherObject))]
[DynamoDBMarshaller(EntityType = typeof(IgnoredParamsParameter))]
[DynamoDBMarshaller(EntityType = typeof(Customer))]
[DynamoDBMarshaller(EntityType = typeof(Subscriber))]
[DynamoDBMarshaller(EntityType = typeof(InternalConstructor))]
[DynamoDBMarshaller(EntityType = typeof(ParametersThatAreNotStored))]
[DynamoDBMarshaller(EntityType = typeof(DerivedParameterThatIsNotStored))]
[DynamoDBMarshaller(EntityType = typeof(SecondConstructorThatDoesNotStore))]
[DynamoDBMarshaller(EntityType = typeof(ChangedParameters))]
[DynamoDBMarshaller(EntityType = typeof(ChangedBaseParameter))]
[DynamoDBMarshaller(EntityType = typeof(ChangedBySecondConstructor))]
[DynamoDBMarshaller(EntityType = typeof(ConstructorPerMember))]
[DynamoDBMarshaller(EntityType = typeof(MarkedRecord))]
[DynamoDBMarshaller(EntityType = typeof(ConstructorWithReadOnlyMember))]
[DynamoDBMarshaller(EntityType = typeof(StoredInOtherWays))]
[DynamoDBMarshaller(EntityType = typeof(AssignedAtOnce))]
public sealed partial class ConstructorTests
{
    [Fact]
    public void Unmarshall_UnmarkedConstructor_UsesEmptyConstructor() =>
        UnmarkedConstructorMarshaller
            .Unmarshall(new() { ["Name"] = new() { S = "a" } })
            .Should()
            .BeEquivalentTo(new { Name = "a" });

    [Fact]
    public void Unmarshall_MarkedAndEmptyConstructor_UsesMarkedConstructor() =>
        MarkedConstructorMarshaller
            .Unmarshall(new() { ["Name"] = new() { S = "a" } })
            .Should()
            .BeEquivalentTo(new { Name = "a" });

    [Fact]
    public void Unmarshall_ParameterNamedDifferentlyThanMember_FollowsAssignment() =>
        OtherParameterNameMarshaller
            .Unmarshall(new() { ["Id"] = new() { S = "a" }, ["Name"] = new() { S = "b" } })
            .Should()
            .BeEquivalentTo(new { Id = "a", Name = "b" });

    [Fact]
    public void Unmarshall_FallbacksForReadOnlyMembers_UsesSavedValues() =>
        FallbacksForReadOnlyMembersMarshaller
            .Unmarshall(new() { ["Id"] = new() { S = "a" }, ["Count"] = new() { N = "5" } })
            .Should()
            .BeEquivalentTo(new { Id = "a", Count = 5 });

    [Fact]
    public void Unmarshall_ParameterSetsTwoReadOnlyMembers_UsesMemberWithoutFallback() =>
        TwoReadOnlyMembersFromOneParameterMarshaller
            .Unmarshall(new() { ["Display"] = new() { S = "Unknown" } })
            .Should()
            .BeEquivalentTo(new { Display = "Unknown", Name = (string?)null });

    [Fact]
    public void Unmarshall_MemberSetFromTwoParameters_KeepsBothMembers() =>
        OneMemberFromTwoParametersMarshaller
            .Unmarshall(new() { ["Name"] = new() { S = "a" }, ["Email"] = new() { S = "b" } })
            .Should()
            .BeEquivalentTo(new { Name = "a", Email = "b" });

    [Fact]
    public void Unmarshall_ParameterSetsReadOnlyAndSettableMember_KeepsBothMembers() =>
        SettableMemberFromSharedParameterMarshaller
            .Unmarshall(new() { ["Name"] = new() { S = "b" }, ["Original"] = new() { S = "a" } })
            .Should()
            .BeEquivalentTo(new { Name = "b", Original = "a" });

    [Fact]
    public void Unmarshall_FallbackForSettableMember_KeepsSavedNull() =>
        FallbackForSettableMemberMarshaller.Unmarshall([]).Should().BeEquivalentTo(new { Name = (string?)null });

    [Fact]
    public void Unmarshall_OptionalParameterRejectsNull_SetsMemberAfterwards() =>
        OptionalParameterThatRejectsNullMarshaller
            .Unmarshall(new() { ["Count"] = new() { N = "1" } })
            .Should()
            .BeEquivalentTo(new { Count = 1, Name = (string?)null });

    [Fact]
    public void Unmarshall_StructWithUnusableConstructor_UsesDefaultConstructor() =>
        StructWithUnusableConstructorMarshaller
            .Unmarshall(new() { ["Name"] = new() { S = " a " } })
            .Should()
            .BeEquivalentTo(new { Name = " a ", Count = (int?)null });

    [Fact]
    public void Unmarshall_OptionalParameterNamedAsComputedMember_UsesSavedValues() =>
        ParameterNamedAsComputedMemberMarshaller
            .Unmarshall(new()
            {
                ["Id"] = new() { S = "a" },
                ["PaidAt"] = new() { S = "Monday" },
                ["Paid"] = new() { BOOL = true }
            })
            .Should()
            .BeEquivalentTo(new { Id = "a", PaidAt = "Monday", Paid = true });

    [Fact]
    public void Unmarshall_ConstructorSetsRequiredMembers_ReadsEveryMember() =>
        RequiredMembersMarshaller
            .Unmarshall(new() { ["Property"] = new() { S = "a" }, ["Field"] = new() { S = "b" }, ["Count"] = new() { N = "5" } })
            .Should()
            .BeEquivalentTo(new { Property = "a", Field = "b", Count = 5 });

    [Fact]
    public void Unmarshall_ConstructorAssignsSeveralMembersAtOnce_ReadsEveryMember() =>
        AssignedAtOnceMarshaller
            .Unmarshall(new() { ["Id"] = new() { S = "a" }, ["Name"] = new() { S = "b" } })
            .Should()
            .BeEquivalentTo(new { Id = "a", Name = "b" });

    [Fact]
    public void Unmarshall_ConstructorAssignsMemberOfOtherObject_UsesOwnMember() =>
        AssignmentToOtherObjectMarshaller
            .Unmarshall(new() { ["Id"] = new() { S = "a" } })
            .Should()
            .BeEquivalentTo(new { Id = "a", Child = new { Id = "x" } });

    [Fact]
    public void Unmarshall_IgnoredParamsParameter_IsLeftOut() =>
        IgnoredParamsParameterMarshaller
            .Unmarshall(new() { ["Id"] = new() { N = "1" } })
            .Should()
            .BeEquivalentTo(new IgnoredParamsParameter(1));

    public static IEnumerable<TheoryDataRow<StoredCase>> Records =>
    [
        ObjectRows.Stored(
            CustomerMarshaller,
            new("1") { Name = "2", Home = new("3") },
            new()
            {
                ["Id"] = new() { S = "1" },
                ["Name"] = new() { S = "2" },
                ["Home"] = new() { M = new() { ["Name"] = new() { S = "3" } } }
            }
        ),
        ObjectRows.Stored(
            SubscriberMarshaller,
            new("1", 2),
            new() { ["Id"] = new() { S = "1" }, ["Age"] = new() { N = "2" } }
        ),
        ObjectRows.Stored(
            ParametersThatAreNotStoredMarshaller,
            new("1", 2, "3", "4") { Id = "1", Count = 2, Name = "3", Field = "4" },
            new() { ["Id"] = new() { S = "1" }, ["Count"] = new() { N = "2" }, ["Name"] = new() { S = "3" }, ["Field"] = new() { S = "4" } }
        ),
        ObjectRows.Stored(
            DerivedParameterThatIsNotStoredMarshaller,
            new("1") { Name = "1" },
            new() { ["Name"] = new() { S = "1" } }
        ),
        ObjectRows.Stored(
            SecondConstructorThatDoesNotStoreMarshaller,
            new("1") { Age = 2 },
            new() { ["Id"] = new() { S = "1" }, ["Age"] = new() { N = "2" } }
        ),
        ObjectRows.Stored(
            MarkedRecordMarshaller,
            new("1") { Age = 2 },
            new() { ["Id"] = new() { S = "1" }, ["Age"] = new() { N = "2" } }
        ),
        ObjectRows.Stored(
            ConstructorPerMemberMarshaller,
            new("1") { Age = 2, Name = "3" },
            new() { ["Id"] = new() { S = "1" }, ["Age"] = new() { N = "2" }, ["Name"] = new() { S = "3" } }
        ),
        ObjectRows.Stored(
            ConstructorWithReadOnlyMemberMarshaller,
            new("1", "3") { Age = 2 },
            new() { ["Id"] = new() { S = "1" }, ["Age"] = new() { N = "2" }, ["Name"] = new() { S = "3" } }
        )
    ];

    [Fact]
    public void Unmarshall_SecondConstructorChangesParameters_KeepsChangedValues()
    {
        var result = ChangedBySecondConstructorMarshaller.Unmarshall(new()
        {
            ["Id"] = new() { S = "1" },
            ["ReadOnly"] = new() { S = " 2 " },
            ["Settable"] = new() { S = " 3 " },
            ["Local"] = new() { S = " 4 " },
            ["Method"] = new() { S = " 5 " }
        });

        (result.ReadOnly, result.Settable, result.Local, result.Method).Should().Be(("2", "3", "4", "5"));
    }

    [Fact]
    public void Unmarshall_SecondConstructorFillsReadOnlyMembers_ReadsValues()
    {
        var result = StoredInOtherWaysMarshaller.Unmarshall(new()
        {
            ["Id"] = new() { S = "1" },
            ["Tags"] = new() { L = [new() { S = "a" }] },
            ["Age"] = new() { N = "2" }
        });

        result.Tags.Should().Equal("a");
        result.Age.Should().Be(2);
    }

    [Fact]
    public void Unmarshall_RecordChangesParameters_KeepsChangedValues()
    {
        var result = ChangedParametersMarshaller.Unmarshall(new()
        {
            ["Id"] = new() { S = " 1 " },
            ["Name"] = new() { S = " 2 " },
            ["Field"] = new() { S = " 3 " }
        });

        (result.Id, result.Name, result.Field).Should().Be(("1", "2", "3"));
        ChangedBaseParameterMarshaller.Unmarshall(new() { ["Name"] = new() { S = " 1 " } }).Name.Should().Be("1");
    }

    [Theory]
    [MemberData(nameof(Records))]
    public void Marshall_RecordWithOtherParameters_WritesMembers(StoredCase stored) =>
        stored.Marshall().Should().BeEquivalentTo(stored.Attributes);

    [Theory]
    [MemberData(nameof(Records))]
    public void Unmarshall_RecordWithOtherParameters_UsesConstructorThatSetsMembers(StoredCase stored) =>
        stored.Unmarshall().Should().BeEquivalentTo(stored.Value);

    [Fact]
    public void Unmarshall_InternalConstructor_SetsReadOnlyMember() =>
        InternalConstructorMarshaller.Unmarshall(new() { ["Id"] = new() { S = "a" } }).Id.Should().Be("a");

    public sealed class UnmarkedConstructor
    {
        public UnmarkedConstructor(string name) => throw new InvalidOperationException($"Used with '{name}'");

        public UnmarkedConstructor()
        {
        }

        public string? Name { get; init; }
    }

    public sealed class MarkedConstructor
    {
        [DynamoDBMarshallerConstructor]
        public MarkedConstructor(string name) => Name = name;

        public MarkedConstructor() => throw new InvalidOperationException("Used without values");

        public string Name { get; init; }
    }

    public sealed record OtherParameterName
    {
        [DynamoDBMarshallerConstructor]
        public OtherParameterName(string first, string second)
        {
            Id = first;
            Name = second;
        }

        public string Id { get; }
        public string Name { get; }
    }

    public sealed class FallbacksForReadOnlyMembers
    {
        [DynamoDBMarshallerConstructor]
        public FallbacksForReadOnlyMembers(string id, int? count = null)
        {
            Id = id ?? throw new ArgumentNullException(nameof(id));
            Count = count ?? 1;
        }

        public string Id { get; }
        public int Count { get; }
    }

    public sealed class TwoReadOnlyMembersFromOneParameter
    {
        [DynamoDBMarshallerConstructor]
        public TwoReadOnlyMembersFromOneParameter(string? name)
        {
            Display = name ?? "Unknown";
            Name = name;
        }

        public string Display { get; }
        public string? Name { get; }
    }

    public sealed class OneMemberFromTwoParameters
    {
        [DynamoDBMarshallerConstructor]
        public OneMemberFromTwoParameters(string? name, string? email = null)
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

    public sealed class SettableMemberFromSharedParameter
    {
        [DynamoDBMarshallerConstructor]
        public SettableMemberFromSharedParameter(string name)
        {
            Name = name;
            Original = name;
        }

        public string Name { get; set; }
        public string Original { get; }
    }

    public sealed class FallbackForSettableMember
    {
        [DynamoDBMarshallerConstructor]
        public FallbackForSettableMember(string? name) => Name = name ?? "Unknown";

        public string? Name { get; set; }
    }

    public sealed class OptionalParameterThatRejectsNull
    {
        [DynamoDBMarshallerConstructor]
        public OptionalParameterThatRejectsNull(int count, string? name = "Unknown")
        {
            Count = count;
            Name = name ?? throw new ArgumentNullException(nameof(name));
        }

        public string? Name { get; set; }
        public int Count { get; }
    }

    public record struct StructWithUnusableConstructor
    {
        [DynamoDBMarshallerConstructor]
        public StructWithUnusableConstructor(string csv, int? count)
        {
            Name = csv.Trim();
            Count = count ?? 1;
        }

        public string? Name { get; set; }
        public int? Count { get; set; }
    }

    public sealed class ParameterNamedAsComputedMember
    {
        [DynamoDBMarshallerConstructor]
        public ParameterNamedAsComputedMember(string id, bool paid = false)
        {
            Id = id;
            PaidAt = paid ? "Today" : null;
        }

        public string Id { get; }
        public string? PaidAt { get; set; }
        public bool Paid => PaidAt is not null;
    }

    public sealed class RequiredMembers
    {
        [DynamoDBMarshallerConstructor]
        public RequiredMembers(string property, string field, int count)
        {
            Property = property;
            Field = field;
            Count = count;
        }

        public required string Property { get; init; }
        public required string Field;
        public int Count { get; }
    }

    public sealed class AssignmentToOtherObject
    {
        [DynamoDBMarshallerConstructor]
        public AssignmentToOtherObject(string id, string name = "x")
        {
            Child = new();
            Child.Id = name;
            Id = id;
        }

        public string Id { get; }

        [DynamoDBIgnore]
        public OtherObject Child { get; }
    }

    public sealed class OtherObject
    {
        public string? Id { get; set; }
    }

    public sealed record IgnoredParamsParameter(int Id, [property: DynamoDBIgnore] params int[] Rest);

    public sealed record Subscriber(string Id)
    {
        public Subscriber(string Id, int Age) : this(Id) => this.Age = Age;

        public int Age { get; }
    }

    public sealed record ParametersThatAreNotStored(string Id, int Count, string Name, string Field)
    {
        public string Id { get; set; } = "x";
        public int Count { get; init; }
        public string Field = "";
        private string _name = "";

        public string Name
        {
            get => _name;
            init => _name = value;
        }

        [DynamoDBIgnore]
        public string Original { get; } = $"{Id} {Count} {Name} {Field}";
    }

    public record Named(string Name)
    {
        public string Name { get; set; } = Name.Trim();
    }

    public sealed record DerivedParameterThatIsNotStored(string Name) : Named("x")
    {
        [DynamoDBIgnore]
        public string Original { get; } = Name;
    }

    public sealed record ChangedBaseParameter(string Name) : Named(Name);

    public sealed record SecondConstructorThatDoesNotStore(string Id)
    {
        public SecondConstructorThatDoesNotStore(string Id, int Age) : this(Id) => ArgumentOutOfRangeException.ThrowIfNegative(Age);

        public int Age { get; set; }
    }

    [method: DynamoDBMarshallerConstructor]
    public sealed record MarkedRecord(string Id)
    {
        public MarkedRecord(string Id, int Age) : this(Id) => throw new InvalidOperationException("Is not marked");

        public int Age { get; set; }
    }

    public sealed record ConstructorPerMember(string Id)
    {
        public ConstructorPerMember(string Id, int Age) : this(Id) => this.Age = Age;
        public ConstructorPerMember(string Id, string Name) : this(Id) => this.Name = Name;

        public int Age { get; set; }
        public string Name { get; set; } = "";
    }

    public sealed record ConstructorWithReadOnlyMember(string Id)
    {
        public ConstructorWithReadOnlyMember(string Id, int Age) : this(Id) => this.Age = Age;
        public ConstructorWithReadOnlyMember(string Id, string Name) : this(Id) => this.Name = Name;

        public int Age { get; set; }
        public string Name { get; } = "";
    }

    public sealed record StoredInOtherWays(string Id)
    {
        private readonly List<string> _tags = [];
        private int _age;

        public StoredInOtherWays(string Id, IReadOnlyList<string> Tags, int Age) : this(Id)
        {
            _tags.AddRange(Tags);
            Set(ref _age, Age);
        }

        public IReadOnlyList<string> Tags => _tags;
        public int Age => _age;

        private static void Set(ref int field, int value) => field = value;
    }

    public sealed record ChangedBySecondConstructor(string Id)
    {
        private readonly string _readOnly = "";
        private readonly string _settable = "";

        public ChangedBySecondConstructor(string Id, string ReadOnly, string Settable, string Local, string Method) : this(Id)
        {
            var local = Local.Trim();

            _readOnly = ReadOnly.Trim();
            _settable = Settable.Trim();
            this.Local = local;
            SetMethod(Method);
        }

        public string ReadOnly => _readOnly;

        public string Settable
        {
            get => _settable;
            init => _settable = value;
        }

        public string Local { get; } = "";
        public string Method { get; private set; } = "";

        private void SetMethod(string value) => Method = value.Trim();
    }

    public sealed record ChangedParameters(string Id, string Name, string Field)
    {
        public string Id { get; set; } = Id.Trim();
        public string Field = Field.Trim();
        private readonly string _name = Name.Trim();

        public string Name
        {
            get => _name;
            init => _name = value;
        }
    }

    public sealed record Customer(string Id)
    {
        public string? Name { get; init; }
        public Address? Home { get; init; }

        public string Greet(string Home) => $"{Home} {Name}";

        public sealed record Address(string Name);
    }

    public sealed class InternalConstructor
    {
        [DynamoDBMarshallerConstructor]
        internal InternalConstructor(string id) => Id = id;

        public string Id { get; }
    }

    public sealed class AssignedAtOnce
    {
        [DynamoDBMarshallerConstructor]
        public AssignedAtOnce(string id, string name) => (Id, Name) = (id, name);

        public string Id { get; }
        public string Name { get; }
    }
}
