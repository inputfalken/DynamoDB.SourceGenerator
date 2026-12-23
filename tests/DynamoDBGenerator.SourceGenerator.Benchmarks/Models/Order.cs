using Amazon.DynamoDBv2.DataModel;

namespace DynamoDBGenerator.SourceGenerator.Benchmarks.Models;

public sealed record Order(
    [property: DynamoDBHashKey] string Id,
    [property: DynamoDBGlobalSecondaryIndexHashKey(Order.CustomerIndex)] string CustomerId,
    [property: DynamoDBGlobalSecondaryIndexRangeKey(Order.CustomerIndex)] DateTime Created,
    OrderStatus Status)
{
    public const string CustomerIndex = "ByCustomer";
}

public enum OrderStatus
{
    New = 1,

    Paid = 2,

    Shipped = 3
}
