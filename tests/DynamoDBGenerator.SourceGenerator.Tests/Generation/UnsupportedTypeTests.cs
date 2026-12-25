using System.Globalization;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace DynamoDBGenerator.SourceGenerator.Tests.Generation;

public sealed class UnsupportedTypeTests
{
    private const string NoConstructor = "has no constructor that takes the values that are read and assigns them to their members. The constructor must be public or internal, and that of a class or struct also needs [DynamoDBMarshallerConstructor].";

    private const string Abstract = "cannot be created, because it is abstract or an interface. Use another type, or add a custom converter for it.";

    [Fact]
    public void RunGenerators_UnsupportedMember_ReportsErrorOnTypeName()
    {
        var diagnostic = GeneratorRun.Run("[DynamoDBMarshaller] public partial class Host { public object Value { get; set; } }")
            .Diagnostics.Should().ContainSingle().Subject;

        diagnostic.Id.Should().Be("DYNAMODBGEN001");
        diagnostic.Severity.Should().Be(DiagnosticSeverity.Error);
        diagnostic.GetMessage(CultureInfo.InvariantCulture).Should().Be("Could not generate a marshaller for 'Host': 'object' is not supported, add a custom converter for it");
        TextAt(diagnostic.Location).Should().Be("Host");
    }

    [Fact]
    public void RunGenerators_AttributeIsInAnotherFileThanFirstPart_ReportsErrorInFileWithAttribute()
    {
        var part = GeneratorRun.Parse("public partial class Host;");
        var marshaller = GeneratorRun.Parse("[DynamoDBMarshaller] public partial class Host { public object Value { get; set; } }");

        GeneratorRun.Create().Run(GeneratorRun.Compile(part, marshaller)).GetRunResult()
            .Diagnostics.Should().ContainSingle()
            .Which.Location.SourceTree.Should().BeSameAs(marshaller);
    }

    [Fact]
    public void RunGenerators_WarningsAreDisabled_ReportsUnsuppressedError() =>
        GeneratorRun.Run(
            """
            #pragma warning disable
            [DynamoDBMarshaller] internal partial class Host;
            """
        ).Diagnostics.Should().ContainSingle().Which.IsSuppressed.Should().BeFalse();

    [Fact]
    public void RunGenerators_OneTypeIsUnsupported_GeneratesTheOther() =>
        GeneratorRun.Run(
            """
            [DynamoDBMarshaller] internal partial class Unsupported;
            [DynamoDBMarshaller] public partial class Supported;
            """
        ).GeneratedTrees.Should().ContainSingle().Which.FilePath.Should().EndWith("Supported.g.cs");

    [Theory]
    [InlineData("[DynamoDBMarshaller] internal partial class Host;", "Host")]
    [InlineData("[DynamoDBMarshaller] public partial class Host<T>;", "Host<T>")]
    [InlineData("public class Outer { [DynamoDBMarshaller] public partial class Host; }", "Outer.Host")]
    public void RunGenerators_HostIsNotPublicTopLevelType_ReportsHost(string source, string host) =>
        Messages(source).Should().Equal($"Could not generate a marshaller for '{host}': Only public types that are neither nested nor generic are supported");

    [Theory]
    [InlineData("dynamic", "'dynamic' is not supported, add a custom converter for it")]
    [InlineData("System.Text.StringBuilder", "'System.Text.StringBuilder' is not supported, add a custom converter for it", Label = "Framework class with settable members")]
    [InlineData("System.Text.Json.JsonElement", "'System.Text.Json.JsonElement' is not supported, add a custom converter for it", Label = "Framework struct without members to read")]
    [InlineData("Names", "'Names' is not supported, add a custom converter for it", Label = "Class that derives from List<string>")]
    [InlineData("Page<int>", "'Page<int>' is not supported, add a custom converter for it", Label = "Generic class that derives from List<T>")]
    [InlineData("Letters", "'Letters' is not supported, add a custom converter for it", Label = "Collection without members to read")]
    [InlineData("Queue<int>", "'System.Collections.Generic.Queue<int>' is not supported, add a custom converter for it")]
    [InlineData("System.Collections.Immutable.ImmutableArray<string>", "'System.Collections.Immutable.ImmutableArray<string>' is not supported, add a custom converter for it")]
    [InlineData("System.Collections.Immutable.ImmutableHashSet<string>", "'System.Collections.Immutable.ImmutableHashSet<string>' is not supported, add a custom converter for it")]
    [InlineData("HashSet<Guid>", "'System.Collections.Generic.HashSet<System.Guid>' is not supported, its elements must be strings or numbers")]
    [InlineData("Dictionary<int, string>", "'System.Collections.Generic.Dictionary<int, string>' is not supported, its keys must be strings")]
    [InlineData("int[,]", "'int[*,*]' is not supported, use a jagged array instead")]
    [InlineData("IShape", $"'IShape' {Abstract}")]
    [InlineData("Tuple<string, int>", $"'System.Tuple<string, int>' {NoConstructor}")]
    public void RunGenerators_UnsupportedMemberType_ReportsType(string type, string reason) =>
        Messages(
            $$"""
              [DynamoDBMarshaller] public partial class Host { public {{type}} Value { get; set; } }
              public interface IShape { int Sides { get; set; } }
              public class Names : List<string>;
              public class Page<T> : List<T>;
              public class Letters : IEnumerable<char>
              {
                  public int Count => 0;
                  public IEnumerator<char> GetEnumerator() => null;
                  System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => null;
              }
              """
        ).Should().Equal($"Could not generate a marshaller for 'Host': {reason}");

    [Theory]
    [InlineData("[DynamoDBProperty(StoreAsEpoch = true)]", "'StoreAsEpoch' on 'Value' is not supported, remove it")]
    [InlineData("[DynamoDBHashKey(\"PK\"), DynamoDBProperty(true)]", "'StoreAsEpoch' on 'Value' is not supported, remove it")]
    [InlineData("[DynamoDBHashKey(\"PK\", StoreAsEpochLong = true)]", "'StoreAsEpochLong' on 'Value' is not supported, remove it")]
    [InlineData("[DynamoDBProperty(Converter = typeof(Converter))]", "'Converter' on 'Value' is not supported, remove it")]
    [InlineData("[DynamoDBAutoGeneratedTimestamp(typeof(Converter))]", "'Converter' on 'Value' is not supported, remove it")]
    [InlineData("[DynamoDBRangeKey(\"SK\"), DynamoDBProperty(typeof(Converter))]", "'Converter' on 'Value' is not supported, remove it")]
    [InlineData("[DynamoDBProperty(typeof(Converter))]", "'Amazon.DynamoDBv2.DataModel.DynamoDBPropertyAttribute(typeof(Converter))' is not supported, pass only a non-empty name")]
    [InlineData("[DynamoDBProperty(\"a\", typeof(Converter))]", "'Amazon.DynamoDBv2.DataModel.DynamoDBPropertyAttribute(\"a\", typeof(Converter))' is not supported, pass only a non-empty name")]
    [InlineData("[DynamoDBProperty(\"\")]", "'Amazon.DynamoDBv2.DataModel.DynamoDBPropertyAttribute(\"\")' is not supported, pass only a non-empty name")]
    [InlineData("[DynamoDBProperty(\" \")]", "'Amazon.DynamoDBv2.DataModel.DynamoDBPropertyAttribute(\" \")' is not supported, pass only a non-empty name")]
    [InlineData("[DynamoDBGlobalSecondaryIndexHashKey]", "The index attribute on 'Value' has no index name")]
    [InlineData("[DynamoDBGlobalSecondaryIndexRangeKey]", "The index attribute on 'Value' has no index name")]
    public void RunGenerators_UnsupportedAttribute_ReportsAttribute(string attributes, string reason) =>
        Messages(
            $$"""
              [DynamoDBMarshaller] public partial class Host { [DynamoDBHashKey] public string Id { get; set; } {{attributes}} public DateTime? Value { get; set; } }
              public class Converter;
              """
        ).Should().Equal($"Could not generate a marshaller for 'Host': {reason}");

    [Theory]
    [InlineData("bool", "bool")]
    [InlineData("bool?", "bool?")]
    [InlineData("byte[]", "byte[]")]
    [InlineData("List<string>", "System.Collections.Generic.List<string>")]
    [InlineData("HashSet<string>", "System.Collections.Generic.HashSet<string>")]
    [InlineData("Dictionary<string, int>", "System.Collections.Generic.Dictionary<string, int>")]
    [InlineData("Address", "Address")]
    public void RunGenerators_UnsupportedKeyType_ReportsMemberAndType(string type, string reportedType)
    {
        foreach (var attribute in (string[])["DynamoDBHashKey", "DynamoDBRangeKey", "DynamoDBLocalSecondaryIndexRangeKey(\"Index\")", "DynamoDBGlobalSecondaryIndexHashKey(\"Index\")", "DynamoDBGlobalSecondaryIndexRangeKey(\"Index\")"])
            Messages($"[DynamoDBMarshaller] public partial class Host {{ [{attribute}] public {type} Value {{ get; set; }} }} public class Address {{ public string City {{ get; set; }} }}")
                .Should().Equal($"Could not generate a marshaller for 'Host': 'Value' cannot be a key, because '{reportedType}' is not stored as a string, number or binary value. Remove the key attribute, or add a custom converter if the table has this key.");
    }

    [Theory]
    [InlineData("[DynamoDBHashKey] public string A { get; set; } [DynamoDBHashKey] public string B { get; set; }", "A table can only have one partition key, but several members have its attribute: A, B")]
    [InlineData("[DynamoDBHashKey] public string A { get; set; } [DynamoDBRangeKey] public string B { get; set; } [DynamoDBRangeKey] public string C { get; set; }", "A table can only have one sort key, but several members have its attribute: B, C")]
    [InlineData("[DynamoDBHashKey, DynamoDBRangeKey] public string A { get; set; }", "'A' cannot be both the partition key and the sort key of the table")]
    [InlineData("[DynamoDBHashKey] public string A { get; set; } [DynamoDBGlobalSecondaryIndexHashKey(\"Index\"), DynamoDBGlobalSecondaryIndexRangeKey(\"Index\")] public string B { get; set; }", "'B' cannot be both the partition key and the sort key of the index 'Index'")]
    [InlineData("[DynamoDBHashKey, DynamoDBLocalSecondaryIndexRangeKey(\"Index\")] public string A { get; set; }", "'A' cannot be both the partition key and the sort key of the index 'Index'")]
    [InlineData("[DynamoDBHashKey] public string A { get; set; } [DynamoDBLocalSecondaryIndexRangeKey(\"Index\")] public string B { get; set; } [DynamoDBLocalSecondaryIndexRangeKey(\"Index\")] public string C { get; set; }", "Several indexes have the name 'Index'")]
    [InlineData("[DynamoDBHashKey] public string A { get; set; } [DynamoDBLocalSecondaryIndexRangeKey(\"Index\")] public string B { get; set; } [DynamoDBGlobalSecondaryIndexHashKey(\"Index\")] public string C { get; set; }", "Several indexes have the name 'Index'")]
    [InlineData("[DynamoDBHashKey, DynamoDBGlobalSecondaryIndexRangeKey(\"Index\")] public string A { get; set; }", "'A' cannot be both the partition key and the sort key of the index 'Index'")]
    [InlineData("[DynamoDBHashKey] public string A { get; set; } [DynamoDBGlobalSecondaryIndexHashKey(0, \"Index\")] public string K0 { get; set; } [DynamoDBGlobalSecondaryIndexHashKey(1, \"Index\")] public string K1 { get; set; } [DynamoDBGlobalSecondaryIndexHashKey(2, \"Index\")] public string K2 { get; set; } [DynamoDBGlobalSecondaryIndexHashKey(3, \"Index\")] public string K3 { get; set; } [DynamoDBGlobalSecondaryIndexHashKey(4, \"Index\")] public string K4 { get; set; }", "The index 'Index' has too many keys, because DynamoDB allows at most 4 partition keys and 4 sort keys")]
    [InlineData("[DynamoDBHashKey] public string A { get; set; } [DynamoDBGlobalSecondaryIndexRangeKey(0, \"Index\")] public string K0 { get; set; } [DynamoDBGlobalSecondaryIndexRangeKey(1, \"Index\")] public string K1 { get; set; } [DynamoDBGlobalSecondaryIndexRangeKey(2, \"Index\")] public string K2 { get; set; } [DynamoDBGlobalSecondaryIndexRangeKey(3, \"Index\")] public string K3 { get; set; } [DynamoDBGlobalSecondaryIndexRangeKey(4, \"Index\")] public string K4 { get; set; }", "The index 'Index' has too many keys, because DynamoDB allows at most 4 partition keys and 4 sort keys")]
    [InlineData("[DynamoDBLocalSecondaryIndexRangeKey] public string A { get; set; }", "The index attribute on 'A' has no index name")]
    public void RunGenerators_KeysThatNoTableCanHave_ReportsThem(string members, string reason) =>
        Messages($"[DynamoDBMarshaller] public partial class Host {{ {members} }}").Should().Equal($"Could not generate a marshaller for 'Host': {reason}");

    [Theory]
    [InlineData("ab")]
    [InlineData("a b")]
    [InlineData("a/b")]
    [InlineData("indéx")]
    [InlineData("index\n")]
    [InlineData("a\"b")]
    public void RunGenerators_InvalidIndexName_ReportsName(string name)
    {
        var literal = SymbolDisplay.FormatLiteral(name, true);

        Messages($"[DynamoDBMarshaller] public partial class Host {{ [DynamoDBHashKey] public string A {{ get; set; }} [DynamoDBLocalSecondaryIndexRangeKey({literal})] public string B {{ get; set; }} }}")
            .Should().Equal($"Could not generate a marshaller for 'Host': The index name '{name}' is not valid, it must have 3 to 255 characters and only letters, digits, '_', '-' and '.'");
    }

    [Theory]
    [InlineData(255, 0)]
    [InlineData(256, 1)]
    public void RunGenerators_LongIndexName_ReportsThoseAboveLimit(int length, int errors) =>
        Messages($"[DynamoDBMarshaller] public partial class Host {{ [DynamoDBHashKey] public string A {{ get; set; }} [DynamoDBGlobalSecondaryIndexHashKey(\"{new string('a', length)}\")] public string B {{ get; set; }} }}")
            .Should().HaveCount(errors);

    [Theory]
    [InlineData("public interface IArgument : ILeft, IRight;", Label = "Two properties")]
    [InlineData("public interface IArgument : ILeft, IMethod;", Label = "Property and method")]
    [InlineData("public interface IArgument : ILeft { new string Name(); }", Label = "Property hidden by a method")]
    [InlineData("public interface IArgument : IIgnored, ILeft;", Label = "One property is ignored")]
    public void RunGenerators_AmbiguousInterfaceMember_ReportsMember(string argument) =>
        Messages(
            $$"""
              [DynamoDBMarshaller(ArgumentType = typeof(IArgument))] public partial class Host;
              {{argument}}
              public interface ILeft { string Name { get; } }
              public interface IRight { string Name { get; } }
              public interface IMethod { string Name(); }
              public interface IIgnored { [DynamoDBIgnore] string Name { get; } }
              """
        ).Should().Equal("Could not generate a marshaller for 'Host': 'IArgument' has several members with the name 'Name', declare the one to use in 'IArgument' too");

    [Theory]
    [InlineData("EntityType = typeof(Hidden)", "Hidden")]
    [InlineData("ArgumentType = typeof(List<Hidden>)", "System.Collections.Generic.List<Hidden>")]
    [InlineData("ArgumentType = typeof(Hidden[])", "Hidden[]")]
    [InlineData("ArgumentType = typeof(Hidden.Nested)", "Hidden.Nested")]
    [InlineData("AccessName = \"A\"), DynamoDbMarshallerOptions(Converters = typeof(HiddenConverters)", "HiddenConverters")]
    public void RunGenerators_TypeIsNotPublic_ReportsType(string argument, string reportedType) =>
        Messages(
            $$"""
              [DynamoDBMarshaller({{argument}})] public partial class Host { public int Id { get; set; } }
              class Hidden { public int Id { get; set; } public class Nested { public int Id { get; set; } } }
              class HiddenConverters : AttributeValueConverters;
              """
        ).Should().Equal($"Could not generate a marshaller for 'Host': '{reportedType}' is not public, which the types of a public marshaller must be");

    [Theory]
    [InlineData("a b", "is not a valid name in C#")]
    [InlineData("", "is not a valid name in C#")]
    [InlineData("Id", "is already used in the class, choose another one")]
    [InlineData("Host", "is already used in the class, choose another one")]
    [InlineData("Method", "is already used in the class, choose another one")]
    [InlineData("Inherited", "is already used in the class, choose another one")]
    public void RunGenerators_UnusableAccessName_ReportsName(string name, string reason) =>
        Messages($"[DynamoDBMarshaller(AccessName = \"{name}\")] public partial class Host : Base {{ public int Id {{ get; set; }} public void Method() {{ }} }} public class Base {{ public int Inherited {{ get; set; }} }}")
            .Should().Equal($"Could not generate a marshaller for 'Host': The AccessName '{name}' {reason}");

    [Theory]
    [InlineData("public static VersionConverter Converter { get; } = new();", "The converter 'Converter' cannot be used, because it is static or has no getter that can be used", Label = "Static property")]
    [InlineData("public static VersionConverter Converter = new();", "The converter 'Converter' cannot be used, because it is static or has no getter that can be used", Label = "Static field")]
    [InlineData("public VersionConverter Converter { set { } }", "The converter 'Converter' cannot be used, because it is static or has no getter that can be used", Label = "No getter")]
    [InlineData("public SeveralConverter Converter { get; } = new();", "The converter 'SeveralConverter' handles several types, use one converter for each", Label = "Several types")]
    [InlineData("public ImplementedConverter Converter { get; }", "The converter 'ImplementedConverter' handles several types, use one converter for each", Label = "Several types through another interface")]
    [InlineData("public DerivedConverter Converter { get; } = new();", "The converter 'DerivedConverter' handles several types, use one converter for each", Label = "Several types from a base class")]
    public void RunGenerators_UnusableConverter_ReportsConverter(string member, string reason) =>
        Messages(
            $$"""
              [DynamoDBMarshaller, DynamoDbMarshallerOptions(Converters = typeof(Converters))] public partial class Host { public Version Value { get; set; } }
              public class Converters : AttributeValueConverters { {{member}} }
              public abstract class VersionConverter : IReferenceTypeConverter<Version> { public abstract Version Read(Amazon.DynamoDBv2.Model.AttributeValue x); public abstract Amazon.DynamoDBv2.Model.AttributeValue Write(Version x); }
              public class DerivedConverter : SeveralConverter;
              public interface CombinedConverter : IReferenceTypeConverter<Uri>, IReferenceTypeConverter<Type>;
              public class ImplementedConverter : CombinedConverter;
              public class SeveralConverter : VersionConverter, IReferenceTypeConverter<Uri>, IReferenceTypeConverter<Type> { }
              """
        ).Should().Equal($"Could not generate a marshaller for 'Host': {reason}");

    [Theory]
    [InlineData("EntityType")]
    [InlineData("ArgumentType")]
    public void RunGenerators_TypeHasNoTypeArguments_ReportsType(string argument) =>
        Messages($"[DynamoDBMarshaller({argument} = typeof(List<>))] public partial class Host {{ public int Id {{ get; set; }} }}")
            .Should().Equal("Could not generate a marshaller for 'Host': 'System.Collections.Generic.List<>' cannot be used, because it has no type arguments");

    [Fact]
    public void RunGenerators_ArgumentTypeDoesNotExist_LeavesErrorToCompiler() =>
        GeneratorRun.Diagnose("[DynamoDBMarshaller(ArgumentType = typeof(List<Missing>))] public partial class Host { public int Id { get; set; } }")
            .Should().NotContain(x => x.Contains("is not public"));

    [Fact]
    public async Task RunGenerators_ConstructorsWithManyOverloads_Finishes()
    {
        var types = (string[])["int", "long", "short", "byte", "uint", "ulong", "ushort", "sbyte", "char", "float", "double", "decimal"];
        var chain = string.Concat(types.Zip(types.Skip(1), (x, y) => $"Host({x} a, int n = 1) : this(default({y}), n) {{ }} "));

        var messages = await Task.Run(
            () => Messages($"[DynamoDBMarshaller] public partial class Host {{ public int Key {{ get; }} public int Number {{ get; set; }} [DynamoDBMarshallerConstructor] public Host(int n = 1) : this(0, n) {{ }} {chain} Host(decimal a, int n = 1) => Number = n; }}").ToArray(),
            TestContext.Current.CancellationToken
        ).WaitAsync(TimeSpan.FromSeconds(30), TestContext.Current.CancellationToken);

        messages.Should().BeEmpty();
    }

    [Fact]
    public void RunGenerators_MemberNamedToString_ReportsName() =>
        Messages("[DynamoDBMarshaller] public partial class Host { public new int ToString { get; set; } }")
            .Should().Equal("Could not generate a marshaller for 'Host': A member cannot have the name 'ToString', rename it and set the attribute name with [DynamoDBProperty]");

    [Theory]
    [InlineData("int", "int")]
    [InlineData("List<string>", "System.Collections.Generic.List<string>")]
    [InlineData("Dictionary<string, string>", "System.Collections.Generic.Dictionary<string, string>")]
    [InlineData("DayOfWeek", "System.DayOfWeek")]
    public void RunGenerators_EntityTypeIsNotObject_ReportsType(string type, string reportedType) =>
        Messages($"[DynamoDBMarshaller(EntityType = typeof({type}))] public partial class Host;")
            .Should().Equal($"Could not generate a marshaller for 'Host': '{reportedType}' cannot be an entity type, only types that are stored as an object can");

    [Theory]
    [InlineData("[DynamoDBMarshaller(EntityType = typeof(A.Item)), DynamoDBMarshaller(EntityType = typeof(B.Item))]", "ItemMarshaller", Label = "Entity types with the same name")]
    [InlineData("[DynamoDBMarshaller(AccessName = \"Same\"), DynamoDBMarshaller(AccessName = \"@Same\", ArgumentType = typeof(int))]", "Same", Label = "Same access name")]
    public void RunGenerators_MarshallersShareName_ReportsName(string attributes, string name) =>
        Messages($"{attributes} public partial class Host {{ public int Id {{ get; set; }} }} public class A {{ public class Item {{ public int Id {{ get; set; }} }} }} public class B {{ public class Item {{ public int Id {{ get; set; }} }} }}")
            .Should().Equal($"Could not generate a marshaller for 'Host': Several marshallers have the name '{name}', set an AccessName of their own");

    [Theory]
    [InlineData("set { }")]
    [InlineData("private get; set;")]
    [InlineData("protected get; set;")]
    public void RunGenerators_PropertyWithoutUsableGetter_ReportsMember(string accessors) =>
        Messages($"[DynamoDBMarshaller] public partial class Host {{ public int Value {{ {accessors} }} }}")
            .Should().Equal("Could not generate a marshaller for 'Host': 'Value' in 'Host' has no getter that can be used, add one or ignore the member");

    [Fact]
    public void RunGenerators_AbstractMemberTypeWithPublicConstructor_ReportsAbstractType() =>
        Messages("[DynamoDBMarshaller] public partial class Host { public Animal Value { get; set; } } public abstract class Animal { public string Name { get; set; } public Animal() { } }")
            .Should().Equal($"Could not generate a marshaller for 'Host': 'Animal' {Abstract}");

    [Theory]
    [InlineData("public partial record Host([property: DynamoDBIgnore] string Name);", Label = "Parameter of an ignored property")]
    [InlineData("public partial record Host(string Id, int Count) { public int Count { get; } }", Label = "Record parameter that a read-only member does not store")]
    [InlineData("public partial record Host(string Id, int Count = 1) { public int Count { get; private set; } }", Label = "Optional record parameter that a member with a private setter does not store")]
    [InlineData("public partial record Host(string Id) : Base(\"x\"); public record Base { public string Id { get; } public Base(string id) => Id = id; }", Label = "Record parameter that is not passed to the base type")]
    [InlineData("public partial class Host { public int Count { get; } [DynamoDBMarshallerConstructor] public Host(int count = 1) { Count = Math.Abs(count); } }", Label = "Changed value in a class")]
    [InlineData("public partial class Host { public int Count { get; } [DynamoDBMarshallerConstructor] public Host(int count = 1) { Count = count + 1; } }", Label = "Calculated value")]
    [InlineData("public partial struct Host { public string Name { get; } public int Count { get; } [DynamoDBMarshallerConstructor] public Host(string name, int count = 1) { Name = name; Count = Math.Abs(count); } }", Label = "Changed value in a struct")]
    [InlineData("public partial class Host { public string Id { get; } [DynamoDBMarshallerConstructor] private Host(string id) { Id = id; } }", Label = "Private constructor")]
    [InlineData("public partial class Host { public int[] Values { get; } [DynamoDBMarshallerConstructor] public Host(params int[] values) { } }", Label = "Params parameter that is not assigned")]
    [InlineData("public partial class Host { public string Id { get; } public Host(string id) { Id = id; } }", Label = "Constructor without the attribute")]
    [InlineData("public partial class Host { public int Count { get; } public Host(int number = 1) => Count = number; }", Label = "Optional parameter without the attribute")]
    [InlineData("public partial struct Host { public string Id { get; } public Host(string id) { Id = id; } }", Label = "Struct constructor without the attribute")]
    [InlineData("public partial struct Host { public string Id { get; } public string Name { get; set; } public Host(string id) { Id = id; } }", Label = "Struct constructor without the attribute next to a settable member")]
    [InlineData("public readonly partial struct Host(string id) { public readonly string Id = id; }", Label = "Primary constructor of a struct without the attribute")]
    [InlineData("public partial class Host { public int Count { get; private set; } public Host(int number = 1) { this.Count = Math.Abs(number); } }", Label = "Private setter and changed value without the attribute")]
    [InlineData("public partial class Host { public int Count { get; } public string Name { get; } public Host(int number = 1, string text = null) => (Count, Name) = (number, text); }", Label = "Optional parameters assigned at once without the attribute")]
    [InlineData("public partial class Host : Base { [DynamoDBMarshallerConstructor] public Host(int number = 1) : base(number) { } } public class Base { public int Count { get; } public Base(int value) => Count = value; }", Label = "Optional parameter passed to the base type")]
    [InlineData("public partial class Host { public int Count { get; } [DynamoDBMarshallerConstructor] public Host(int number = 1) : this(text: \"\", value: number) { } Host(int value, string text) => Count = value; }", Label = "Optional parameter passed by name to another constructor")]
    [InlineData("public partial class Host(int number = 1) : Base(number); public class Base { public int Count { get; } public Base(int value) => Count = value; }", Label = "Optional parameter passed on by a primary constructor")]
    [InlineData("public partial class Host { public long Count { get; } [DynamoDBMarshallerConstructor] public Host(int count) => Count = count; }", Label = "Parameter that the value does not fit in")]
    [InlineData("public partial class Host(int number = 1); public partial class Host { public int Count { get; } = number; }", Label = "Property initialized in another part by a primary constructor")]
    [InlineData("public partial class Host(int number = 1) { public int Count { get; } = number; }", Label = "Property initialized by a primary constructor")]
    [InlineData("public partial class Host(int number = 1) { public readonly int Count = number; }", Label = "Field initialized by a primary constructor")]
    public void RunGenerators_ConstructorCanNotSetReadValues_ReportsMissingConstructor(string host) =>
        Messages($"[DynamoDBMarshaller] {host}").Should().Equal($"Could not generate a marshaller for 'Host': 'Host' {NoConstructor}");

    [Theory]
    [InlineData("[DynamoDBProperty(AttributeName = \"N\")] public string First { get; set; } [DynamoDBProperty(\"N\")] public string Second { get; set; }", Label = "Settable members")]
    [InlineData("[DynamoDBProperty(\"N\")] public string First { get; } [DynamoDBProperty(\"N\")] public string Second { get; } [DynamoDBMarshallerConstructor] public Host(string first, string second) { First = first; Second = second; }", Label = "Members set by the constructor")]
    [InlineData("[DynamoDBProperty(\"N\")] public string First { get; set; } [DynamoDBProperty(\"N\")] public string Second => First.ToLowerInvariant();", Label = "Settable and computed member")]
    public void RunGenerators_MembersShareAttributeName_ReportsMembers(string members) =>
        Messages($"[DynamoDBMarshaller] public partial class Host {{ {members} }}")
            .Should().Equal("Could not generate a marshaller for 'Host': 'Host' has several members with the attribute name 'N': First, Second");

    [Fact]
    public void RunGenerators_InheritedMemberSharesAttributeName_ReportsMembers() =>
        Messages(
            """
            [DynamoDBMarshaller] public partial class Host : Base { [DynamoDBProperty("pk")] public string Id { get; set; } }
            public class Base { public string pk => "a"; }
            """
        ).Should().Equal("Could not generate a marshaller for 'Host': 'Host' has several members with the attribute name 'pk': Id, pk");

    [Fact]
    public void RunGenerators_TypeHasSeveralConverters_ReportsConverters() =>
        Messages(
            """
            [DynamoDBMarshaller, DynamoDbMarshallerOptions(Converters = typeof(Converters))] public partial class Host;
            public class Converters : AttributeValueConverters { public IValueTypeConverter<DateTime> UnixTime { get; } }
            """
        ).Should().Equal("Could not generate a marshaller for 'Host': 'System.DateTime' has several converters: UnixTime, DateTimeConverter. Keep only one. To replace a default converter, assign its property in the constructor instead of adding another converter.");

    [Theory]
    [InlineData("public class Converters : AttributeValueConverters { private IReferenceTypeConverter<Version> Version { get; } }", "Version", "System.Version", Label = "Private converter")]
    [InlineData("public class Converters { public IValueTypeConverter<int> Int { get; } }", "string", "string", Label = "Converters without the default ones")]
    public void RunGenerators_TypeWithoutUsableConverter_ReportsType(string converters, string memberType, string reportedType) =>
        Messages(
            $$"""
              [DynamoDBMarshaller, DynamoDbMarshallerOptions(Converters = typeof(Converters))] public partial class Host { public {{memberType}} Value { get; set; } }
              {{converters}}
              """
        ).Should().Equal($"Could not generate a marshaller for 'Host': '{reportedType}' is not supported, add a custom converter for it");

    [Theory]
    [InlineData("EntityType = typeof(int[])", "The value of 'EntityType' is not a type that can be used")]
    [InlineData("EntityType = null", "The value of 'EntityType' is not a type that can be used")]
    [InlineData("ArgumentType = null", "The value of 'ArgumentType' is not a type that can be used")]
    [InlineData("ArgumentType = typeof(int[,])", "'int[*,*]' is not supported, use a jagged array instead")]
    public void RunGenerators_UnsupportedMarshallerArgument_ReportsArgument(string argument, string reason) =>
        Messages($"[DynamoDBMarshaller({argument})] public partial class Host;")
            .Should().Equal($"Could not generate a marshaller for 'Host': {reason}");

    [Theory(Timeout = 30_000)]
    [InlineData("public class Node<T> { public Node<List<T>> Next { get; set; } }", Label = "Type argument")]
    [InlineData("public class Node<T> { public List<Node<T[]>> Next { get; set; } }", Label = "Array element")]
    [InlineData("public class Node<T> { public Node<T>.Inner Next { get; set; } public class Inner { public Node<Inner> Next { get; set; } } }", Label = "Containing type")]
    [InlineData("public class Node<T> { public Box<Box<Box<Box<Box<Box<Box<Box<Box<Box<Box<Node<T>>>>>>>>>>>> Next { get; set; } } public class Box<T> { public T Value { get; set; } }", Label = "More than 10 levels")]
    public async Task RunGenerators_DeeplyNestedGenericType_ReportsDepth(string node)
    {
        var messages = await Task.Run(() => Messages($"[DynamoDBMarshaller] public partial class Host {{ public Node<int> Node {{ get; set; }} }} {node}"), TestContext.Current.CancellationToken);

        messages.Should().ContainSingle().Which.Should()
            .Match("Could not generate a marshaller for 'Host': '*Node<*' is nested too deeply, only 10 levels of generic types are supported");
    }

    [Fact(Timeout = 30_000)]
    public async Task RunGenerators_ExpandingTuple_ReportsLength()
    {
        const string source = "[DynamoDBMarshaller] public partial class Host { public Node<int> Node { get; set; } } public class Node<T> { public Node<(T, T, T, T, T)> Next { get; set; } }";

        var messages = await Task.Run(() => Messages(source), TestContext.Current.CancellationToken);

        messages.Should().ContainSingle().Which.Should()
            .Match("Could not generate a marshaller for 'Host': The name of '*(int, int, int, int, int)*' is too long, use a record or a shorter tuple instead");
    }

    [Fact]
    public void RunGenerators_TupleMemberWithLongTypeNames_ReportsLength()
    {
        var name = new string('N', 100);
        var elements = string.Join(", ", Enumerable.Range(1, 12).Select(x => $"{name} Value{x}"));

        Messages($"[DynamoDBMarshaller] public partial class Host {{ public ({elements}) Value {{ get; set; }} }} public class {name};")
            .Should().Equal($"Could not generate a marshaller for 'Host': The name of '({elements})' is too long, use a record or a shorter tuple instead");
    }

    [Theory]
    [InlineData(60, "int")]
    [InlineData(59, "LongClassNames")]
    public void RunGenerators_TupleArgumentAboveLimit_ReportsLength(int count, string firstType) =>
        Messages(TupleArgument(count, firstType)).Should().ContainSingle().Which.Should()
            .Match($"Could not generate a marshaller for 'Host': The name of '({firstType} A1, *, int A{count})' is too long, use a record or a shorter tuple instead");

    [Fact]
    public void RunGenerators_TupleArgumentAtLimit_Compiles() =>
        GeneratorRun.Diagnose(TupleArgument(59, "LongClassName")).Should().BeEmpty();

    private static string TupleArgument(int count, string firstType) =>
        $"[DynamoDBMarshaller(ArgumentType = typeof(({firstType} A1, {string.Join(", ", Enumerable.Range(2, count - 1).Select(x => $"int A{x}"))})))] public partial class Host; public class LongClassName; public class LongClassNames;";

    private static IEnumerable<string> Messages(string source) =>
        GeneratorRun.Run(source).Diagnostics.Select(x => x.GetMessage(CultureInfo.InvariantCulture));

    private static string? TextAt(Location location) =>
        location.SourceTree?.GetText(TestContext.Current.CancellationToken).ToString(location.SourceSpan);
}
