using Amazon.DynamoDBv2.Model;
using BenchmarkDotNet.Attributes;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Extensions;
using DynamoDBGenerator.SourceGenerator.Benchmarks.Models;

namespace DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling;

[DynamoDBMarshaller(EntityType = typeof(Order))]
[DynamoDBMarshaller(EntityType = typeof(Order), AccessName = "Ship", ArgumentType = typeof((OrderStatus Status, OrderStatus Expected)))]
[DynamoDBMarshaller(EntityType = typeof(Order), AccessName = "ByCustomer", ArgumentType = typeof((string CustomerId, DateTime From)))]
public partial class RequestBenchmarks
{
    private readonly (OrderStatus, OrderStatus) _ship = (OrderStatus.Shipped, OrderStatus.Paid);
    private readonly (string, DateTime) _byCustomer = ("Customer1", new DateTime(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc));

    [Benchmark]
    public IAttributeExpression Expression_Update() => Ship.ToAttributeExpression(
        _ship,
        (db, arg) => $"SET {db.Status} = {arg.Status}",
        (db, arg) => $"{db.Status} = {arg.Expected}"
    );

    [Benchmark]
    public IAttributeExpression Expression_Query() => ByCustomer.ToAttributeExpression(
        _byCustomer,
        (db, arg) => $"{db.CustomerId} = {arg.CustomerId} AND {db.Created} >= {arg.From}"
    );

    [Benchmark]
    public Dictionary<string, AttributeValue> Key_Primary() => OrderMarshaller.PrimaryKeyMarshaller.PartitionKey("Order1");

    [Benchmark]
    public Dictionary<string, AttributeValue> Key_Index() => OrderMarshaller.IndexKeyMarshaller(Order.CustomerIndex).Keys(_byCustomer.Item1, _byCustomer.Item2);
}
