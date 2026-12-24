using System;
namespace DynamoDBGenerator.Attributes;

/// <summary>
/// Generates an <see cref="IDynamoDBMarshaller{TEntity,TArg,TEntityAttributeNameTracker,TArgumentAttributeValueTracker}"/>, accessed through a static member of the type with the attribute.
/// </summary>
/// <remarks>
/// <para>
///   The type must be public, partial, non-generic and not nested. Apply the attribute several times to generate several marshallers, for example one for each kind of request.
/// </para>
/// <para>
///   Every public property and field is stored. These attributes from the AWS SDK change how:
/// </para>
/// <list type="table">
///   <listheader><term>Attribute</term><description>Effect</description></listheader>
///   <item><term><c>[DynamoDBHashKey]</c>, <c>[DynamoDBRangeKey]</c></term><description>Marks the primary key.</description></item>
///   <item><term><c>[DynamoDBProperty("name")]</c></term><description>Sets the attribute name in the table.</description></item>
///   <item><term><c>[DynamoDBIgnore]</c></term><description>Leaves the member out.</description></item>
/// </list>
/// </remarks>
/// <example>
///     <code>
///         [DynamoDBMarshaller]
///         [DynamoDBMarshaller(AccessName = "Rename", ArgumentType = typeof(string))]
///         public partial record Person([property: DynamoDBHashKey] string Id, string Name);
///
///         var item = Person.PersonMarshaller.Marshall(new Person("1", "John"));
///         var person = Person.PersonMarshaller.Unmarshall(item);
///         var key = Person.PersonMarshaller.PrimaryKeyMarshaller.PartitionKey("1");
///         var update = Person.Rename.ToAttributeExpression("Johnny", (db, arg) => $"SET {db.Name} = {arg}");
///     </code>
/// </example>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = true)]
public class DynamoDBMarshallerAttribute : Attribute
{
    /// <summary>
    /// Gets or sets the type to save and load.
    /// </summary>
    /// <remarks>
    /// The default is the type with the attribute. Set it to generate a marshaller for a type that you can not change.
    /// </remarks>
    public Type? EntityType { get; set; }

    /// <summary>
    /// Gets or sets the name of the generated member that gives access to the marshaller.
    /// </summary>
    /// <remarks>
    /// <para>
    ///   The default is <c>{Type.Name}Marshaller</c>, where the type is <see cref="EntityType"/>.
    ///   If that name is taken, for example by a member of your type, the default is <c>Generated{Type.Name}Marshaller</c>.
    /// </para>
    /// <para>
    ///   The member is a property, or a method that takes an instance of the converters when <see cref="DynamoDbMarshallerOptionsAttribute.Converters"/> can not be created without your help,
    ///   for example because its constructor has parameters. Call the method once and keep the result.
    /// </para>
    /// </remarks>
    public string? AccessName { get; set; }

    /// <summary>
    /// Gets or sets the type that holds the values for expressions, often a named tuple.
    /// </summary>
    /// <remarks>
    /// The default is <see cref="EntityType"/>. It has no effect on <see cref="IDynamoDBMarshaller{TEntity,TArg,TEntityAttributeNameTracker,TArgumentAttributeValueTracker}.Marshall"/>
    /// and <see cref="IDynamoDBMarshaller{TEntity,TArg,TEntityAttributeNameTracker,TArgumentAttributeValueTracker}.Unmarshall"/>.
    /// </remarks>
    public Type? ArgumentType { get; set; }

}
