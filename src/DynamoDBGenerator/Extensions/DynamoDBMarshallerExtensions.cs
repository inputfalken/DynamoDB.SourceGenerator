using System;
using System.Collections.Generic;
using DynamoDBGenerator.Internal;

namespace DynamoDBGenerator.Extensions;

/// <summary>
/// Creates DynamoDB expressions for updates, conditions, filters and queries from a marshaller.
/// </summary>
public static class DynamoDBMarshallerExtensions
{
    /// <summary>
    /// Creates expressions from trackers. Prefer the overload that takes a marshaller, unless you create the trackers yourself.
    /// </summary>
    /// <param name="entityReferences">Creates the tracker for attribute names. Must return a new tracker, because names from earlier use are included otherwise.</param>
    /// <param name="argumentReferences">Creates the tracker for values. Must return a new tracker, because values from earlier use are included otherwise.</param>
    /// <param name="arg">The object with the values for the expressions.</param>
    /// <param name="expressionBuilders">Builds one expression each, from the attribute names and the values.</param>
    /// <returns>The expressions in the order of <paramref name="expressionBuilders"/>, with the names and values that they use.</returns>
    /// <exception cref="Exceptions.DynamoDBMarshallingException">A value that is used cannot be stored, or is null without being nullable.</exception>
    public static IAttributeExpression ToAttributeExpression<TArg, TReferences, TArgumentReferences>(
        Func<TReferences> entityReferences,
        Func<TArgumentReferences> argumentReferences,
        TArg arg,
        params Func<TReferences, TArgumentReferences, string>[] expressionBuilders
    )
        where TReferences : IAttributeExpressionNameTracker
        where TArgumentReferences : IAttributeExpressionValueTracker<TArg>
    {
        var nameTracker = entityReferences();
        var valueTracker = argumentReferences();

        var expressions = Expressions(nameTracker, valueTracker, expressionBuilders);

        return new AttributeExpression(
            Expressions: expressions,
            Values: CreateDictionary(valueTracker.AccessedValues(arg)),
            Names: CreateDictionary(nameTracker.AccessedNames() switch { DistinctNames x => x.WithDuplicates, var x => x })
        );

        static Dictionary<string, TValue> CreateDictionary<TValue>(
            IEnumerable<KeyValuePair<string, TValue>> keyValuePairs)
        {
            var dict = new Dictionary<string, TValue>();
            foreach (var keyValuePair in keyValuePairs)
                dict[keyValuePair.Key] = keyValuePair.Value;

            return dict;
        }

        static string[] Expressions(
            TReferences references,
            TArgumentReferences argumentReferences,
            Func<TReferences, TArgumentReferences, string>[] expressionBuilders)
        {
            var arr = new string[expressionBuilders.Length];
            for (var i = 0; i < expressionBuilders.Length; i++) 
                arr[i] = expressionBuilders[i](references, argumentReferences);

            return arr;
        }
    }

    /// <summary>
    /// Creates the expressions of a request, where the attribute names and values become placeholders.
    /// </summary>
    /// <remarks>
    /// <para>
    ///   All expressions share the same names and values, so pass every expression of a request in one call.
    /// </para>
    /// <list type="table">
    ///   <listheader><term>In the expression</term><description>Result</description></listheader>
    ///   <item><term><c>{db.Name}</c></term><description><c>#Name</c></description></item>
    ///   <item><term><c>{db.Address.City}</c></term><description><c>#Address.#City</c></description></item>
    ///   <item><term><c>{arg.Name}</c></term><description><c>:p1</c>, with the value of that data member.</description></item>
    ///   <item><term><c>{arg}</c></term><description><c>:p1</c>, with the whole argument as value.</description></item>
    /// </list>
    /// </remarks>
    /// <param name="item">The marshaller of the entity.</param>
    /// <param name="arg">The object with the values for the expressions.</param>
    /// <param name="expressionBuilders">Builds one expression each. The first parameter has the attribute names and the second has the values of <paramref name="arg"/>.</param>
    /// <returns>The expressions in the order of <paramref name="expressionBuilders"/>, with the names and values that they use.</returns>
    /// <exception cref="Exceptions.DynamoDBMarshallingException">A value that is used cannot be stored, or is null without being nullable.</exception>
    /// <example>
    ///     <code>
    ///         var expression = Person.PersonMarshaller.ToAttributeExpression(
    ///             person,
    ///             (db, arg) => $"SET {db.Name} = {arg.Name}", // SET #Name = :p1
    ///             (db, arg) => $"{db.Id} = {arg.Id}"          // #Id = :p2
    ///         );
    ///
    ///         var request = new UpdateItemRequest
    ///         {
    ///             TableName = "People",
    ///             Key = Person.PersonMarshaller.PrimaryKeyMarshaller.PartitionKey(person.Id),
    ///             UpdateExpression = expression.Expressions[0],
    ///             ConditionExpression = expression.Expressions[1],
    ///             ExpressionAttributeNames = expression.Names,
    ///             ExpressionAttributeValues = expression.Values
    ///         };
    ///     </code>
    /// </example>
    public static IAttributeExpression ToAttributeExpression<T, TArg, TReferences, TArgumentReferences>(
        this IDynamoDBMarshaller<T, TArg, TReferences, TArgumentReferences> item,
        TArg arg,
        params Func<TReferences, TArgumentReferences, string>[] expressionBuilders
    )
        where TReferences : IAttributeExpressionNameTracker
        where TArgumentReferences : IAttributeExpressionValueTracker<TArg>
    {
        return ToAttributeExpression(
            item.AttributeExpressionNameTracker,
            item.AttributeExpressionValueTracker,
            arg,
            expressionBuilders
        );
    }
}