using System;
namespace DynamoDBGenerator.Attributes;

/// <summary>
/// Selects the constructor that <see cref="IDynamoDBMarshaller{TEntity,TArg,TEntityAttributeNameTracker,TArgumentAttributeValueTracker}.Unmarshall"/> creates instances with.
/// </summary>
/// <remarks>
/// Needed for types that are not records when a data member can only be set by the constructor. Assign each parameter directly to its data member. A fallback, such as <c>id ?? "unknown"</c>, is allowed.
/// </remarks>
/// <example>
///     <code>
///         [DynamoDBMarshaller]
///         public partial class Person
///         {
///             [DynamoDBMarshallerConstructor]
///             public Person(string id) => Id = id;
///
///             [DynamoDBHashKey]
///             public string Id { get; }
///         }
///     </code>
/// </example>
[AttributeUsage(AttributeTargets.Constructor)]
public class DynamoDBMarshallerConstructorAttribute : Attribute
{
}