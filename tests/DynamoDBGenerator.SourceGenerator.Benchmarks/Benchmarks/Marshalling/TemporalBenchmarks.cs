using Amazon.DynamoDBv2.Model;
using BenchmarkDotNet.Attributes;
using DynamoDBGenerator.Attributes;

namespace DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling;

[DynamoDBMarshaller(EntityType = typeof(Container<DateTime>), AccessName = "DateTimeMarshaller")]
[DynamoDBMarshaller(EntityType = typeof(Container<DateTimeOffset>), AccessName = "DateTimeOffsetMarshaller")]
[DynamoDBMarshaller(EntityType = typeof(Container<DateOnly>), AccessName = "DateOnlyMarshaller")]
[DynamoDBMarshaller(EntityType = typeof(Container<TimeOnly>), AccessName = "TimeOnlyMarshaller")]
[DynamoDBMarshaller(EntityType = typeof(Container<TimeSpan>), AccessName = "TimeSpanMarshaller")]
public partial class TemporalBenchmarks
{
    private readonly Container<DateTime> _dateTime = new(new DateTime(2026, 1, 2, 3, 4, 5, 678, DateTimeKind.Utc));
    private readonly Container<DateTimeOffset> _dateTimeOffset = new(new DateTimeOffset(2026, 1, 2, 3, 4, 5, 678, TimeSpan.FromHours(1)));
    private readonly Container<DateOnly> _dateOnly = new(new DateOnly(2026, 1, 2));
    private readonly Container<TimeOnly> _timeOnly = new(new TimeOnly(3, 4, 5, 678));
    private readonly Container<TimeSpan> _timeSpan = new(new TimeSpan(1, 2, 3, 4, 567));

    private readonly Dictionary<string, AttributeValue> _dateTimeItem;
    private readonly Dictionary<string, AttributeValue> _dateTimeOffsetItem;
    private readonly Dictionary<string, AttributeValue> _dateOnlyItem;
    private readonly Dictionary<string, AttributeValue> _timeOnlyItem;
    private readonly Dictionary<string, AttributeValue> _timeSpanItem;

    public TemporalBenchmarks()
    {
        _dateTimeItem = Marshall_DateTime();
        _dateTimeOffsetItem = Marshall_DateTimeOffset();
        _dateOnlyItem = Marshall_DateOnly();
        _timeOnlyItem = Marshall_TimeOnly();
        _timeSpanItem = Marshall_TimeSpan();
    }

    [Benchmark]
    public Container<TimeOnly> Unmarshall_TimeOnly() => TimeOnlyMarshaller.Unmarshall(_timeOnlyItem);

    [Benchmark]
    public Dictionary<string, AttributeValue> Marshall_TimeOnly() => TimeOnlyMarshaller.Marshall(_timeOnly);

    [Benchmark]
    public Container<DateOnly> Unmarshall_DateOnly() => DateOnlyMarshaller.Unmarshall(_dateOnlyItem);

    [Benchmark]
    public Dictionary<string, AttributeValue> Marshall_DateOnly() => DateOnlyMarshaller.Marshall(_dateOnly);

    [Benchmark]
    public Container<DateTimeOffset> Unmarshall_DateTimeOffset() => DateTimeOffsetMarshaller.Unmarshall(_dateTimeOffsetItem);

    [Benchmark]
    public Dictionary<string, AttributeValue> Marshall_DateTimeOffset() => DateTimeOffsetMarshaller.Marshall(_dateTimeOffset);

    [Benchmark]
    public Container<DateTime> Unmarshall_DateTime() => DateTimeMarshaller.Unmarshall(_dateTimeItem);

    [Benchmark]
    public Dictionary<string, AttributeValue> Marshall_DateTime() => DateTimeMarshaller.Marshall(_dateTime);

    [Benchmark]
    public Container<TimeSpan> Unmarshall_TimeSpan() => TimeSpanMarshaller.Unmarshall(_timeSpanItem);

    [Benchmark]
    public Dictionary<string, AttributeValue> Marshall_TimeSpan() => TimeSpanMarshaller.Marshall(_timeSpan);
}
