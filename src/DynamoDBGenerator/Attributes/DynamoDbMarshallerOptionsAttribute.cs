using System;
using DynamoDBGenerator.Converters;
using DynamoDBGenerator.Options;

namespace DynamoDBGenerator.Attributes;

/// <summary>
/// Configures how values are converted by every <see cref="DynamoDBMarshallerAttribute"/> on the same type.
/// </summary>
/// <example>
///     <code>
///         [DynamoDbMarshallerOptions(EnumConversion = EnumConversion.Name)]
///         [DynamoDBMarshaller]
///         public partial record Order([property: DynamoDBHashKey] string Id, OrderStatus Status);
///     </code>
/// </example>
[AttributeUsage(AttributeTargets.Class | AttributeTargets.Struct)]
public class DynamoDbMarshallerOptionsAttribute : Attribute
{
    /// <summary>
    /// Gets or sets the type whose properties and fields provide the converters, each an <see cref="IValueTypeConverter{T}"/> or <see cref="IReferenceTypeConverter{T}"/>.
    /// </summary>
    /// <remarks>
    /// The default is <see cref="AttributeValueConverters"/>. Inherit from it to keep the default converters, otherwise only the converters that the type declares are used.
    /// </remarks>
    /// <example>
    ///     When the type can not be created without your help, for example because its constructor has parameters, the marshaller is a method that takes an instance:
    ///     <code>
    ///         [DynamoDbMarshallerOptions(Converters = typeof(MyConverters))]
    ///         [DynamoDBMarshaller]
    ///         public partial record Person([property: DynamoDBHashKey] string Id, string Name);
    ///
    ///         var marshaller = Person.PersonMarshaller(new Person.MarshallerOptions(new MyConverters(dependency)));
    ///     </code>
    /// </example>
    public Type? Converters { get; set; }

    /// <summary>
    /// Gets or sets how enums are stored and read.
    /// </summary>
    /// <remarks>
    /// The default is <see cref="Options.EnumConversion.Number"/>. An enum with a converter in <see cref="Converters"/> uses that converter instead.
    /// </remarks>
    public EnumConversion EnumConversion { get; set; }
}