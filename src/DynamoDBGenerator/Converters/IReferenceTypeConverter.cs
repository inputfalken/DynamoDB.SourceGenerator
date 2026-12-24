using Amazon.DynamoDBv2.Model;

namespace DynamoDBGenerator.Converters;

/// <summary>
/// Defines how a reference type is stored in and read from DynamoDB.
/// </summary>
/// <remarks>
/// Expose the converter as a property or field on the type in <see cref="Attributes.DynamoDbMarshallerOptionsAttribute.Converters"/>.
/// The same instance is used for every conversion, so it must be thread-safe. For value types, use <see cref="IValueTypeConverter{T}"/>.
/// </remarks>
/// <typeparam name="T">
/// The type to convert.
/// </typeparam>
/// <example>
///     <code>
///         public class UriConverter : IReferenceTypeConverter&lt;Uri&gt;
///         {
///             public Uri? Read(AttributeValue attributeValue) =>
///                 Uri.TryCreate(attributeValue.S, UriKind.Absolute, out var uri) ? uri : null;
///
///             public AttributeValue Write(Uri element) => new() { S = element.AbsoluteUri };
///         }
///     </code>
/// </example>
public interface IReferenceTypeConverter<T> where T : class
{
    /// <summary>
    /// Converts a stored value into <typeparamref name="T"/>.
    /// </summary>
    /// <param name="attributeValue">
    /// The stored value. Missing values never reach the converter, and neither does a stored <c>NULL</c> when the data member is nullable.
    /// </param>
    /// <returns>
    /// The converted value, or <see langword="null"/> when <paramref name="attributeValue"/> can not be converted.
    /// Returning <see langword="null"/> makes the marshaller throw a <see cref="Exceptions.DynamoDBMarshallingException"/>, also for nullable data members.
    /// </returns>
    public T? Read(AttributeValue attributeValue);
    
    /// <summary>
    /// Converts <paramref name="element"/> into the value to store.
    /// </summary>
    /// <param name="element">
    /// The value to store. Never <see langword="null"/>, because null values are handled before the converter is called.
    /// </param>
    /// <returns>
    /// An <see cref="AttributeValue"/> that <see cref="Read"/> can convert back.
    /// </returns>
    public AttributeValue Write(T element);
}