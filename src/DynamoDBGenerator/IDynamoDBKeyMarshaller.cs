using System.Collections.Generic;
using Amazon.DynamoDBv2.Model;
namespace DynamoDBGenerator;

/// <summary>
/// Creates the key of a table or an index, for example to get, update or delete an item.
/// </summary>
/// <remarks>
/// Do not implement this interface yourself. It is meant to be implemented by the source generator.
/// </remarks>
/// <example>
///     <code>
///         [DynamoDBMarshaller]
///         public partial record Order([property: DynamoDBHashKey] string CustomerId, [property: DynamoDBRangeKey] int Number);
///
///         var key = Order.OrderMarshaller.PrimaryKeyMarshaller.Keys("c1", 5);
///         // { "CustomerId": { "S": "c1" }, "Number": { "N": "5" } }
///     </code>
/// </example>
public interface IDynamoDBKeyMarshaller
{
    /// <summary>
    /// Creates a key from a partition key and a range key.
    /// </summary>
    /// <param name="partitionKey">The value of the partition key.</param>
    /// <param name="rangeKey">The value of the range key.</param>
    /// <returns>Both key values by attribute name.</returns>
    /// <exception cref="Exceptions.DynamoDBMarshallingException">A value is null or has another type than its data member.</exception>
    /// <exception cref="System.InvalidOperationException">The table or index has no such key.</exception>
    public Dictionary<string, AttributeValue> Keys(object partitionKey, object rangeKey);

    /// <summary>
    /// Creates a key from only a partition key, for tables and indexes without a range key.
    /// </summary>
    /// <param name="key">The value of the partition key.</param>
    /// <returns>The key value by attribute name.</returns>
    /// <exception cref="Exceptions.DynamoDBMarshallingException">The value is null or has another type than its data member.</exception>
    /// <exception cref="System.InvalidOperationException">The type has no partition key.</exception>
    public Dictionary<string, AttributeValue> PartitionKey(object key);

    /// <summary>
    /// Creates only the range key part of a key.
    /// </summary>
    /// <param name="key">The value of the range key.</param>
    /// <returns>The key value by attribute name.</returns>
    /// <exception cref="Exceptions.DynamoDBMarshallingException">The value is null or has another type than its data member.</exception>
    /// <exception cref="System.InvalidOperationException">The table or index has no range key.</exception>
    public Dictionary<string, AttributeValue> RangeKey(object key);
}

/// <summary>
/// Creates the key of a secondary index, for example to continue a query on the index together with the primary key.
/// </summary>
/// <remarks>
/// The methods throw an <see cref="System.ArgumentOutOfRangeException"/> when no index has the name <see cref="Index"/>,
/// and a <see cref="System.NotSupportedException"/> when the requested part of the key has several attributes.
/// Do not implement this interface yourself. It is meant to be implemented by the source generator.
/// </remarks>
public interface IDynamoDBIndexKeyMarshaller : IDynamoDBKeyMarshaller
{
    /// <summary>
    /// Gets the name of the index that the keys are created for.
    /// </summary>
    public string Index { get; }
}