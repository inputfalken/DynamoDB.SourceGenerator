using System.Collections.Generic;
namespace DynamoDBGenerator;

/// <summary>
/// Tracks which attribute names an expression uses. Implemented by generated types that have a property for each data member.
/// </summary>
/// <remarks>
/// Using a property in a string gives its placeholder, such as <c>#Name</c>.
/// </remarks>
public interface IAttributeExpressionNameTracker
{

    /// <summary>
    /// Gets the attribute names that have been used so far, by placeholder. Call it after the expressions are built.
    /// </summary>
    /// <returns>Pairs of a placeholder and the attribute name that it stands for.</returns>
    public IEnumerable<KeyValuePair<string, string>> AccessedNames();
}