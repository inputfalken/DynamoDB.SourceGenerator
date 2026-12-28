namespace DynamoDBGenerator.SourceGenerator.Tests.Generation;

public sealed class SupportedTypeTests
{
    [Theory]
    [InlineData("public Version Value { get; set; }", Label = "Framework type with a custom converter")]
    [InlineData("public ReadOnly Value { get; set; }", Label = "Type with only getters")]
    [InlineData("public System.Numerics.Vector3 Value { get; set; }")]
    [InlineData("public KeyValuePair<string, int> Value { get; set; }")]
    [InlineData("public System.Orders.Item Value { get; set; }", Label = "Own type in a System namespace")]
    [InlineData("public Values<int> Value { get; set; }", Label = "Collection that converts from an array")]
    [InlineData("public List<List<List<List<List<List<List<List<List<List<List<int>>>>>>>>>>> Value { get; set; }", Label = "11 nested lists")]
    [InlineData("public Box<Box<Box<Box<Box<Box<Box<Box<Box<Box<int>>>>>>>>>> Value { get; set; }", Label = "10 levels of generic types")]
    [InlineData("public A1.A2.A3.A4.A5.A6.A7.A8.A9.A10.A11 Value { get; set; }", Label = "11 nested types")]
    [InlineData("public _1st Value { get; set; }", Label = "Type name with a digit after the underscore")]
    [InlineData("[DynamoDBProperty(StoreAsEpoch = false, StoreAsEpochLong = false, Converter = null)] public DateTime Value { get; set; }", Label = "Unsupported attribute arguments that are not used")]
    [InlineData("[DynamoDBPolymorphicType(\"a\", typeof(ReadOnly))] public ReadOnly Value { get; set; }")]
    [InlineData("[DynamoDBProperty(\"pk\")] public string Id { get; set; } [DynamoDBIgnore] public string pk => Id;", Label = "Ignored member with the attribute name of another")]
    [InlineData("[DynamoDBHashKey(\"pk\")] public string Key => $\"USER#{Id}\"; public string Id { get; set; }", Label = "Computed key")]
    [InlineData("[DynamoDBHashKey] public MyEnum? Key { get; set; } [DynamoDBRangeKey] public System.IO.MemoryStream Range { get; set; }", Label = "Nullable enum and binary keys")]
    [InlineData("[DynamoDBHashKey] public Version Key { get; set; } [DynamoDBRangeKey] public bool Range { get; set; }", Label = "Keys with custom converters")]
    [InlineData("public KeyAttributes Value { get; set; }", Label = "Key attributes of a nested type")]
    [InlineData("public ObjectKey Value { get; set; }", Label = "Object as the key of a nested type")]
    [InlineData("public int Value { internal get; set; }", Label = "Internal getter")]
    [InlineData("public int Count { get; } [DynamoDBMarshallerConstructor] public Host(int? count) => Count = count ?? 1;", Label = "Nullable parameter for a member that is not")]
    [InlineData("public int Count { get; } [DynamoDBMarshallerConstructor] public Host(int number = 1) : this(number, 0) { } Host(int log, int value) => Count = value;", Label = "Optional parameter that another constructor does not store")]
    [InlineData("public int Count { get; } public string Name { get; } [DynamoDBMarshallerConstructor] public Host(int number = 1, string text = null) => (Count, Name) = (number, text);", Label = "Optional parameters that are assigned at once")]
    [InlineData("public int Count { get; set; } public Host(int number = 1) => Count = number;", Label = "Optional parameter of a settable member")]
    [InlineData("public int Count { get; } = 1; public string Name { get; set; } public Host(string text = null) => Name = text;", Label = "Read-only member that the constructor does not set")]
    [InlineData("public int Count { get; } public Host() { } public Host(int number = 1) => Count = number;", Label = "Empty constructor next to one that sets a read-only member")]
    [InlineData("public int Count { get; } [DynamoDBMarshallerConstructor] public Host(int total, int count = 0) { Count = total; }", Label = "Parameter with another name than its member")]
    [InlineData("public int Count { get; } [DynamoDBMarshallerConstructor] public Host(int count, params int[] others) { Count = count; }", Label = "Params parameter without a member")]
    public void RunGenerators_SupportedMember_Compiles(string members) =>
        GeneratorRun.Diagnose(
            $$"""
              #pragma warning disable CS0618
              [DynamoDBMarshaller, DynamoDbMarshallerOptions(Converters = typeof(Converters))] public partial class Host { {{members}} }
              public class Converters : AttributeValueConverters { public IReferenceTypeConverter<Version> Version { get; } }
              public class ReadOnly { public int Count { get; } }
              public enum MyEnum { A }
              public class KeyAttributes { [DynamoDBHashKey] public bool A { get; set; } [DynamoDBHashKey] public List<int> B { get; set; } [DynamoDBLocalSecondaryIndexRangeKey] public string C { get; set; } }
              public class ObjectKey { [DynamoDBHashKey] public ReadOnly Key { get; set; } }
              public class _1st { public int Count { get; set; } }
              public class Box<T> { public T Value { get; set; } }
              public class A1 { public class A2 { public class A3 { public class A4 { public class A5 { public class A6 { public class A7 { public class A8 { public class A9 { public class A10 { public class A11 { public int Value { get; set; } } } } } } } } } } } }
              public class Values<T> : IReadOnlyList<T>
              {
                  public static implicit operator Values<T>(T[] items) => null;
                  public T this[int index] => default;
                  public int Count => 0;
                  public IEnumerator<T> GetEnumerator() => null;
                  System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => null;
              }
              namespace System.Orders { public class Item { public int Count { get; set; } } }
              """
        ).Should().BeEmpty();

    [Theory]
    [InlineData("typeof((Queue<int> Jobs, System.Collections.Immutable.ImmutableArray<string> Tags))", Label = "Collections that can only be written")]
    [InlineData("typeof(Tuple<string, int>)")]
    [InlineData("typeof(Range)", Label = "Members that share an attribute name")]
    public void RunGenerators_SupportedArgumentType_Compiles(string argumentType) =>
        GeneratorRun.Diagnose(
            $"""
             [DynamoDBMarshaller(ArgumentType = {argumentType})] public partial class Host;
             public record Range([property: DynamoDBProperty("Age")] int Min, [property: DynamoDBProperty("Age")] int Max);
             """
        ).Should().BeEmpty();

    [Fact]
    public void RunGenerators_NamesDifferByCasing_GeneratesBoth() =>
        GeneratorRun.Diagnose("[DynamoDBMarshaller] public partial class Host { public int Id { get; set; } } [DynamoDBMarshaller] public partial class HOST { public int Id { get; set; } }")
            .Should().BeEmpty();

    [Fact]
    public void RunGenerators_UnusedStaticConverter_Compiles() =>
        GeneratorRun.Diagnose(
            """
            [DynamoDBMarshaller, DynamoDbMarshallerOptions(Converters = typeof(Converters))] public partial class Host { public int Id { get; set; } }
            public class Converters : AttributeValueConverters { public static IReferenceTypeConverter<Version> Shared { get; } }
            """
        ).Should().BeEmpty();

    [Fact]
    public void RunGenerators_OtherBaseConstructorTakesSameNumberOfArguments_Compiles() =>
        GeneratorRun.Diagnose(
            """
            [DynamoDBMarshaller] public partial class Host : Base { [DynamoDBMarshallerConstructor] public Host(int number = 1) : base(number) { } }
            public class Base { public string Kind { get; } = "x"; public int Count { get; set; } public Base(int count) => Count = count; public Base(string kind) => Kind = kind; }
            """
        ).Should().BeEmpty();

    [Fact]
    public void RunGenerators_ConstructorSetsRequiredMembersOfConverters_CreatesConverters() =>
        GeneratorRun.Diagnose(
            """
            [DynamoDBMarshaller, DynamoDbMarshallerOptions(Converters = typeof(Converters))] public partial class Host { public int Id { get; set; } public static object Get() => HostMarshaller.PrimaryKeyMarshaller; }
            public class Converters : AttributeValueConverters { public required int Year { get; init; } [System.Diagnostics.CodeAnalysis.SetsRequiredMembers] public Converters() { } }
            """
        ).Should().BeEmpty();

    [Theory]
    [InlineData("public abstract class Converters : AttributeValueConverters { public Converters() { } }", Label = "Abstract")]
    [InlineData("public class Converters : AttributeValueConverters { private Converters() { } public static Converters Create() => new(); }", Label = "Private constructor")]
    [InlineData("public class Converters : AttributeValueConverters { public required int Year { get; init; } }", Label = "Required member")]
    public void RunGenerators_ConvertersThatOnlyTheUserCanCreate_TakesOptions(string converters) =>
        GeneratorRun.Diagnose(
            $$"""
              [DynamoDBMarshaller, DynamoDbMarshallerOptions(Converters = typeof(Converters))] public partial class Host { public int Id { get; set; } }
              public static class Usage { public static object Marshaller(Converters converters) => Host.HostMarshaller(new Host.MarshallerOptions(converters)); }
              {{converters}}
              """
        ).Should().BeEmpty();

    [Theory]
    [InlineData("public interface IArgument : ILeft, IRight { new string Name { get; } }", Label = "Property that hides two others")]
    [InlineData("public interface IArgument : ILeft, IDerived;", Label = "Property that is hidden through another interface")]
    [InlineData("public interface IArgument : IIgnored, IMethod;", Label = "Ignored property with the name of a method")]
    public void RunGenerators_InterfaceWithMembersOfSameName_Compiles(string argument) =>
        GeneratorRun.Diagnose(
            $$"""
              [DynamoDBMarshaller(ArgumentType = typeof(IArgument))] public partial class Host;
              {{argument}}
              public interface ILeft { string Name { get; } }
              public interface IRight { string Name { get; } }
              public interface IDerived : ILeft { new int Name { get; } }
              public interface IMethod { string Name(); }
              public interface IIgnored { [DynamoDBIgnore] string Name { get; } }
              """
        ).Should().BeEmpty();

    [Theory]
    [InlineData("namespace System.Orders { [DynamoDBMarshaller] public partial class Host { public int Count { get; set; } } }", Label = "Namespace below System")]
    [InlineData("[DynamoDBMarshaller] public partial record Host(List<int> Items) : IEnumerable<int> { public IEnumerator<int> GetEnumerator() => null; System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => null; }", Label = "Enumerable record")]
    [InlineData("[DynamoDBMarshaller] public partial class Host : IEnumerable<int> { public List<int> Items { get; } [DynamoDBMarshallerConstructor] public Host(List<int> items) { Items = items; } public IEnumerator<int> GetEnumerator() => null; System.Collections.IEnumerator System.Collections.IEnumerable.GetEnumerator() => null; }", Label = "Enumerable class")]
    [InlineData("[DynamoDBMarshaller] public partial record Host(int Id, [property: DynamoDBIgnore] string Name = null, params int[] @class);", Label = "Optional and params parameters")]
    [InlineData("[DynamoDBMarshaller(AccessName = \"A\")] public partial class Host; [DynamoDBMarshaller(AccessName = \"B\")] public partial class Host;", Label = "Marshallers on several parts")]
    public void RunGenerators_SupportedHost_Compiles(string source) =>
        GeneratorRun.Diagnose(source).Should().BeEmpty();
}
