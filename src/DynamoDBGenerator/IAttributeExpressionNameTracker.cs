using System;
using System.Collections.Generic;
using DynamoDBGenerator.Internal;
namespace DynamoDBGenerator;

/// <summary>
/// Tracks which attribute names an expression uses. Implemented by generated types that have a property for each data member.
/// </summary>
/// <remarks>
/// Using a property in a string gives its placeholder, such as <c>#Name</c>.
/// Do not implement this interface yourself. It is meant to be implemented by the source generator.
/// </remarks>
public interface IAttributeExpressionNameTracker
{

    /// <summary>
    /// Gets the attribute names that have been used so far, by placeholder. Call it after the expressions are built.
    /// </summary>
    /// <returns>Pairs of a placeholder and the attribute name that it stands for.</returns>
    public IEnumerable<KeyValuePair<string, string>> AccessedNames();

    /// <summary>
    /// Gets the placeholder of the table's partition key, such as <c>#Id</c>, for code that works with any type. It counts as used once it is read.
    /// </summary>
    /// <exception cref="InvalidOperationException">The type has no partition key.</exception>
    /// <exception cref="NotSupportedException">The tracker does not provide the partition key, for example because an older version generated it.</exception>
    public string PartitionKey => throw ExceptionHelper.KeyNotProvided(GetType());

    /// <summary>
    /// Gets the placeholder of the table's range key, such as <c>#Number</c>, or null when the table has none. It counts as used once it is read.
    /// </summary>
    /// <exception cref="InvalidOperationException">The type has no partition key.</exception>
    /// <exception cref="NotSupportedException">The tracker does not provide the range key, for example because an older version generated it.</exception>
    public string? RangeKey => throw ExceptionHelper.KeyNotProvided(GetType());
}