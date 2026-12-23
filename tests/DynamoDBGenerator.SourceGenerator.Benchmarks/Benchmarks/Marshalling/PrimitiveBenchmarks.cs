using Amazon.DynamoDBv2.Model;
using BenchmarkDotNet.Attributes;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Options;

namespace DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling;

[DynamoDbMarshallerOptions(EnumConversion = EnumConversion.Name)]
[DynamoDBMarshaller(EntityType = typeof(Container<bool>), AccessName = "BooleanMarshaller")]
[DynamoDBMarshaller(EntityType = typeof(Container<int>), AccessName = "Int32Marshaller")]
[DynamoDBMarshaller(EntityType = typeof(Container<double>), AccessName = "DoubleMarshaller")]
[DynamoDBMarshaller(EntityType = typeof(Container<decimal>), AccessName = "DecimalMarshaller")]
[DynamoDBMarshaller(EntityType = typeof(Container<string>), AccessName = "StringMarshaller")]
[DynamoDBMarshaller(EntityType = typeof(Container<Guid>), AccessName = "GuidMarshaller")]
[DynamoDBMarshaller(EntityType = typeof(Container<DayOfWeek>), AccessName = "EnumNameMarshaller")]
public partial class PrimitiveBenchmarks
{
    private readonly Container<bool> _bool = new(true);
    private readonly Container<int> _int = new(123);
    private readonly Container<double> _double = new(1234.5678);
    private readonly Container<decimal> _decimal = new(1234.56m);
    private readonly Container<string> _string = new("Value8f6c1f0e-3b0c-4a59-9a43-5f6d2c1b7e90");
    private readonly Container<Guid> _guid = new(new Guid("8f6c1f0e-3b0c-4a59-9a43-5f6d2c1b7e90"));
    private readonly Container<DayOfWeek> _enumName = new(DayOfWeek.Wednesday);

    private readonly Dictionary<string, AttributeValue> _boolItem;
    private readonly Dictionary<string, AttributeValue> _intItem;
    private readonly Dictionary<string, AttributeValue> _doubleItem;
    private readonly Dictionary<string, AttributeValue> _decimalItem;
    private readonly Dictionary<string, AttributeValue> _stringItem;
    private readonly Dictionary<string, AttributeValue> _guidItem;
    private readonly Dictionary<string, AttributeValue> _enumNameItem;

    public PrimitiveBenchmarks()
    {
        _boolItem = Marshall_Bool();
        _intItem = Marshall_Int();
        _doubleItem = Marshall_Double();
        _decimalItem = Marshall_Decimal();
        _stringItem = Marshall_String();
        _guidItem = Marshall_Guid();
        _enumNameItem = Marshall_EnumName();
    }

    [Benchmark]
    public Container<bool> Unmarshall_Bool() => BooleanMarshaller.Unmarshall(_boolItem);

    [Benchmark]
    public Dictionary<string, AttributeValue> Marshall_Bool() => BooleanMarshaller.Marshall(_bool);

    [Benchmark]
    public Container<int> Unmarshall_Int32() => Int32Marshaller.Unmarshall(_intItem);

    [Benchmark]
    public Dictionary<string, AttributeValue> Marshall_Int() => Int32Marshaller.Marshall(_int);

    [Benchmark]
    public Container<double> Unmarshall_Double() => DoubleMarshaller.Unmarshall(_doubleItem);

    [Benchmark]
    public Dictionary<string, AttributeValue> Marshall_Double() => DoubleMarshaller.Marshall(_double);

    [Benchmark]
    public Container<decimal> Unmarshall_Decimal() => DecimalMarshaller.Unmarshall(_decimalItem);

    [Benchmark]
    public Dictionary<string, AttributeValue> Marshall_Decimal() => DecimalMarshaller.Marshall(_decimal);

    [Benchmark]
    public Container<string> Unmarshall_String() => StringMarshaller.Unmarshall(_stringItem);

    [Benchmark]
    public Dictionary<string, AttributeValue> Marshall_String() => StringMarshaller.Marshall(_string);

    [Benchmark]
    public Container<Guid> Unmarshall_Guid() => GuidMarshaller.Unmarshall(_guidItem);

    [Benchmark]
    public Dictionary<string, AttributeValue> Marshall_Guid() => GuidMarshaller.Marshall(_guid);

    [Benchmark]
    public Container<DayOfWeek> Unmarshall_EnumName() => EnumNameMarshaller.Unmarshall(_enumNameItem);

    [Benchmark]
    public Dictionary<string, AttributeValue> Marshall_EnumName() => EnumNameMarshaller.Marshall(_enumName);
}
