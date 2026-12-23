using System;
namespace DynamoDBGenerator.Attributes;

/// <summary>
/// Attribute used to source generate an implementation of <see cref="IDynamoDBMarshaller{TEntity,TArg,TEntityAttributeNameTracker,TArgumentAttributeValueTracker}" />.
/// </summary>
/// <example>
///     <code>
///         [DynamoDBMarshaller]
///         public partial record Person([property: DynamoDBHashKey] string Id, string Name);
///
///         var item = Person.PersonMarshaller.Marshall(new Person("1", "John"));
///         var person = Person.PersonMarshaller.Unmarshall(item);
///     </code>
/// </example>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct, AllowMultiple = true)]
public class DynamoDBMarshallerAttribute : Attribute
{
    /// <summary>
    /// Gets or sets the type that will be used for marshalling and unmarshalling.
    /// </summary>
    /// <remarks>
    /// The default value will be the type where the attribute was applied to.
    /// </remarks>
    public Type? EntityType { get; set; }

    /// <summary>
    /// Gets or sets the name for how the marshaller is accessed.
    /// </summary>
    /// <remarks>
    /// <para> 
    ///   The default is `{Type.Name}Marshaller`, where the type is <see cref="EntityType"/>.
    ///   If that name is taken, for example by a member of your type, the default is `Generated{Type.Name}Marshaller`.
    /// </para>
    /// <para>
    ///   The marshaller is a property, or a method if you add constructor parameters to <see cref="DynamoDbMarshallerOptionsAttribute.Converters" />
    /// </para>
    /// </remarks>
    public string? AccessName { get; set; }

    /// <summary>
    /// Gets or sets the type that <see cref="IDynamoDBMarshaller{TEntity,TArg,TEntityAttributeNameTracker,TArgumentAttributeValueTracker}"/>
    /// will use as its argument type-parameter.
    /// </summary>
    /// <remarks>
    /// The default is <see cref="EntityType"/>, which suits saving whole items.
    /// </remarks>
    public Type? ArgumentType { get; set; }

}
