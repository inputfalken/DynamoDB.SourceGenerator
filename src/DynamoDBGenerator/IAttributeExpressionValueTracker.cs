using System.Collections.Generic;
using Amazon.DynamoDBv2.Model;
namespace DynamoDBGenerator;

/// <summary>
/// Tracks which values an expression uses. Implemented by generated types that have a property for each data member.
/// </summary>
/// <remarks>
/// Using a property, or the tracker itself for the whole argument, in a string gives its placeholder, such as <c>:p1</c>.
/// Do not implement this interface yourself. It is meant to be implemented by the source generator.
/// </remarks>
/// <typeparam name="TArgument">The type that holds the values.</typeparam>
public interface IAttributeExpressionValueTracker<in TArgument>
{
    /// <summary>
    /// Gets the values that have been used so far, by placeholder. Call it after the expressions are built.
    /// </summary>
    /// <param name="arg">The object to read the values from.</param>
    /// <returns>Pairs of a placeholder and the value that it stands for.</returns>
    public IEnumerable<KeyValuePair<string, AttributeValue>> AccessedValues(TArgument arg);
}