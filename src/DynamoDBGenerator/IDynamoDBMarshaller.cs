using System.Collections.Generic;
using Amazon.DynamoDBv2.Model;
namespace DynamoDBGenerator;

/// <summary>
/// Converts <typeparamref name="TEntity"/> to and from DynamoDB items, and creates its keys and expressions.
/// </summary>
/// <remarks>
/// Add <see cref="Attributes.DynamoDBMarshallerAttribute"/> to a type to generate an implementation.
/// Do not implement this interface yourself. It is meant to be implemented by the source generator.
/// <list type="table">
///   <listheader><term>To create</term><description>Use</description></listheader>
///   <item><term>Items</term><description><see cref="Marshall"/> and <see cref="Unmarshall"/></description></item>
///   <item><term>Keys</term><description><see cref="PrimaryKeyMarshaller"/> and <see cref="IndexKeyMarshaller"/></description></item>
///   <item><term>Expressions</term><description><see cref="Extensions.DynamoDBMarshallerExtensions.ToAttributeExpression{T,TArg,TReferences,TArgumentReferences}"/></description></item>
/// </list>
/// </remarks>
/// <typeparam name="TEntity">The type to save and load.</typeparam>
/// <typeparam name="TArgument">The type that holds the values for expressions.</typeparam>
/// <typeparam name="TEntityAttributeNameTracker">The generated type with the attribute names of <typeparamref name="TEntity"/>.</typeparam>
/// <typeparam name="TArgumentAttributeValueTracker">The generated type with the values of <typeparamref name="TArgument"/>.</typeparam>
public interface IDynamoDBMarshaller<TEntity, in TArgument, out TEntityAttributeNameTracker, out TArgumentAttributeValueTracker>
    where TEntityAttributeNameTracker : IAttributeExpressionNameTracker
    where TArgumentAttributeValueTracker : IAttributeExpressionValueTracker<TArgument>
{
    /// <summary>
    /// Creates a tracker for the values of <typeparamref name="TArgument"/> that expressions use.
    /// </summary>
    /// <returns>A new tracker without used values.</returns>
    public TArgumentAttributeValueTracker AttributeExpressionValueTracker();

    /// <summary>
    /// Creates a tracker for the attribute names of <typeparamref name="TEntity"/> that expressions use.
    /// </summary>
    /// <returns>A new tracker without used names.</returns>
    public TEntityAttributeNameTracker AttributeExpressionNameTracker();

    /// <summary>
    /// Converts <paramref name="entity"/> into an item to save.
    /// </summary>
    /// <remarks>
    /// Reference types count as nullable in code where nullable reference types are disabled.
    /// </remarks>
    /// <param name="entity">The object to convert.</param>
    /// <returns>The values by attribute name. Nullable data members that are null are left out.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="entity"/> is null.</exception>
    /// <exception cref="Exceptions.DynamoDBMarshallingException">A value cannot be stored, or is null without being nullable.</exception>
    public Dictionary<string, AttributeValue> Marshall(TEntity entity);

    /// <summary>
    /// Converts a loaded item into <typeparamref name="TEntity"/>.
    /// </summary>
    /// <param name="attributes">The values by attribute name, such as <c>GetItemResponse.Item</c>. Attributes without a data member are ignored.</param>
    /// <returns>The converted object.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="attributes"/> is null.</exception>
    /// <exception cref="Exceptions.DynamoDBMarshallingException">A value cannot be converted, or is missing for a data member that is not nullable.</exception>
    public TEntity Unmarshall(Dictionary<string, AttributeValue> attributes);

    /// <summary>
    /// Gets the marshaller for the primary key of the table, which <c>[DynamoDBHashKey]</c> and <c>[DynamoDBRangeKey]</c> define.
    /// </summary>
    public IDynamoDBKeyMarshaller PrimaryKeyMarshaller { get; }

    /// <summary>
    /// Creates a marshaller for the key of a global or local secondary index, which the index attributes of the AWS SDK define.
    /// </summary>
    /// <param name="index">The name of the index. An unknown name throws when a key is created.</param>
    /// <returns>A marshaller for the key of the index.</returns>
    /// <exception cref="System.ArgumentNullException"><paramref name="index"/> is null.</exception>
    public IDynamoDBIndexKeyMarshaller IndexKeyMarshaller(string index);
}