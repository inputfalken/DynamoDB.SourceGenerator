using System.Collections.Generic;
using Amazon.DynamoDBv2.Model;
namespace DynamoDBGenerator;

/// <summary>
/// Contains expressions and the names and values that they use, ready to assign to a DynamoDB request.
/// </summary>
/// <remarks>
/// Created by <see cref="Extensions.DynamoDBMarshallerExtensions.ToAttributeExpression{T,TArg,TReferences,TArgumentReferences}"/>.
/// <list type="table">
///   <listheader><term>Property</term><description>Assign to</description></listheader>
///   <item><term><see cref="Expressions"/></term><description><c>UpdateExpression</c>, <c>ConditionExpression</c>, <c>KeyConditionExpression</c> or <c>FilterExpression</c></description></item>
///   <item><term><see cref="Names"/></term><description><c>ExpressionAttributeNames</c></description></item>
///   <item><term><see cref="Values"/></term><description><c>ExpressionAttributeValues</c></description></item>
/// </list>
/// </remarks>
public interface IAttributeExpression
{
    /// <summary>
    /// Gets the used values by placeholder, such as <c>:p1</c>.
    /// </summary>
    /// <remarks>
    /// Empty when no expression uses a value. Leave out <c>ExpressionAttributeValues</c> then, because DynamoDB rejects an empty one.
    /// </remarks>
    public Dictionary<string, AttributeValue> Values { get; }

    /// <summary>
    /// Gets the used attribute names by placeholder, such as <c>#Name</c>.
    /// </summary>
    /// <remarks>
    /// Empty when no expression uses a name. Leave out <c>ExpressionAttributeNames</c> then, because DynamoDB rejects an empty one.
    /// </remarks>
    public Dictionary<string, string> Names { get; }

    /// <summary>
    /// Gets the expressions, in the same order as they were built.
    /// </summary>
    public IReadOnlyList<string> Expressions { get; }
}