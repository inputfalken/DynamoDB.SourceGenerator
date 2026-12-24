using System;
using System.IO;
using DynamoDBGenerator.Converters;
using DynamoDBGenerator.Converters.Internal;

namespace DynamoDBGenerator.Options;

/// <summary>
/// Contains the default converters.
/// </summary>
/// <remarks>
/// <list type="table">
///   <listheader><term>.NET type</term><description>Stored as</description></listheader>
///   <item><term><c>string</c>, <c>char</c>, <c>Guid</c></term><description>String</description></item>
///   <item><term><c>DateTime</c>, <c>DateTimeOffset</c>, <c>DateOnly</c>, <c>TimeOnly</c>, <c>TimeSpan</c></term><description>String in ISO 8601 format</description></item>
///   <item><term>Integers up to 64 bits, <c>decimal</c>, <c>double</c>, <c>float</c></term><description>Number</description></item>
///   <item><term><c>bool</c></term><description>Boolean</description></item>
///   <item><term><c>MemoryStream</c></term><description>Binary</description></item>
/// </list>
/// <para>
///   Inherit from this class and set it as <see cref="Attributes.DynamoDbMarshallerOptionsAttribute.Converters"/> to change them. Assign a property in the constructor to replace a default,
///   or add a property to support another type.
/// </para>
/// <para>
///   Sets of strings and numbers do not use these converters. Add a converter for the whole set type to change how they are stored.
/// </para>
/// </remarks>
/// <example>
///     <code>
///         public class MyConverters : AttributeValueConverters
///         {
///             public MyConverters() => DateTimeOffsetConverter = new UnixTimeConverter();
///
///             public UriConverter UriConverter { get; } = new();
///         }
///     </code>
/// </example>
public class AttributeValueConverters
{
    /// <summary>
    /// Gets the <see cref="string"/> converter. The default stores a string.
    /// </summary>
    public IReferenceTypeConverter<string> StringConverter { get; protected init; } = new StringConverter();

    /// <summary>
    /// Gets the <see cref="DateTime"/> converter. The default stores an ISO 8601 string that keeps the <see cref="DateTime.Kind"/>.
    /// </summary>
    public IValueTypeConverter<DateTime> DateTimeConverter { get; protected init;} = new ISO8601DateTimeConverter();

    /// <summary>
    /// Gets the <see cref="DateTimeOffset"/> converter. The default stores an ISO 8601 string that keeps the offset.
    /// </summary>
    public IValueTypeConverter<DateTimeOffset> DateTimeOffsetConverter { get; protected init;} = new ISO8601DateTimeOffsetConverter();

    /// <summary>
    /// Gets the <see cref="bool"/> converter. The default stores a boolean.
    /// </summary>
    public IValueTypeConverter<bool> BoolConverter { get; protected init;} = new BoolConverter();

    /// <summary>
    /// Gets the <see cref="char"/> converter. The default stores a string, and throws for half of a surrogate pair.
    /// </summary>
    public IValueTypeConverter<char> CharConverter { get; protected init;} = new CharConverter();

    /// <summary>
    /// Gets the <see cref="MemoryStream"/> converter. The default stores a binary value.
    /// </summary>
    public IReferenceTypeConverter<MemoryStream> MemoryStreamConverter { get; protected init;} = new MemoryStreamConverter();

    /// <summary>
    /// Gets the <see cref="int"/> converter. The default stores a number.
    /// </summary>
    public IValueTypeConverter<int> Int32Converter { get; protected init; } = new Int32Converter();

    /// <summary>
    /// Gets the <see cref="decimal"/> converter. The default stores a number.
    /// </summary>
    public IValueTypeConverter<decimal> DecimalConverter { get; protected init;} = new DecimalConverter();

    /// <summary>
    /// Gets the <see cref="double"/> converter. The default stores a number, and throws for values that DynamoDB does not allow, such as <see cref="double.NaN"/>.
    /// </summary>
    public IValueTypeConverter<double> DoubleConverter { get; protected init;} = new DoubleConverter();

    /// <summary>
    /// Gets the <see cref="float"/> converter. The default stores a number, and throws for values that DynamoDB does not allow, such as <see cref="float.NaN"/>.
    /// </summary>
    public IValueTypeConverter<float> FloatConverter { get; protected init;} = new FloatConverter();

    /// <summary>
    /// Gets the <see cref="long"/> converter. The default stores a number.
    /// </summary>
    public IValueTypeConverter<long> LongConverter { get; protected init;} = new LongConverter();

    /// <summary>
    /// Gets the <see cref="ulong"/> converter. The default stores a number.
    /// </summary>
    public IValueTypeConverter<ulong> ULongConverter { get; protected init;} = new ULongConverter();
    
    /// <summary>
    /// Gets the <see cref="uint"/> converter. The default stores a number.
    /// </summary>
    public IValueTypeConverter<uint> UIntConverter { get; protected init;} = new UIntConverter();

    /// <summary>
    /// Gets the <see cref="sbyte"/> converter. The default stores a number.
    /// </summary>
    public IValueTypeConverter<sbyte> SbyteConverter { get; protected init; } = new SByteConverter();
    
    /// <summary>
    /// Gets the <see cref="short"/> converter. The default stores a number.
    /// </summary>
    public IValueTypeConverter<short> ShortConverter { get; protected init;} = new ShortConverter();
    
    /// <summary>
    /// Gets the <see cref="byte"/> converter. The default stores a number.
    /// </summary>
    public IValueTypeConverter<byte> ByteConverter { get; protected init;} = new ByteConverter();
    
    /// <summary>
    /// Gets the <see cref="ushort"/> converter. The default stores a number.
    /// </summary>
    public IValueTypeConverter<ushort> UShortConverter { get; protected init;} = new UShortConverter();
    
    /// <summary>
    /// Gets the <see cref="DateOnly"/> converter. The default stores an ISO 8601 string, such as <c>2026-01-31</c>.
    /// </summary>
    public IValueTypeConverter<DateOnly> DateOnlyConverter { get; protected init; } = new ISO8601DateOnlyConverter();

    /// <summary>
    /// Gets the <see cref="TimeOnly"/> converter. The default stores an ISO 8601 string, such as <c>13:30:00.0000000</c>.
    /// </summary>
    public IValueTypeConverter<TimeOnly> TimeOnlyConverter { get; protected init; } = new ISO8601TimeOnlyConverter();

    /// <summary>
    /// Gets the <see cref="TimeSpan"/> converter. The default stores an ISO 8601 duration, such as <c>PT1H30M</c>.
    /// </summary>
    public IValueTypeConverter<TimeSpan> TimeSpanConverter { get; protected init; } = new ISO8601TimeSpanConverter();

    /// <summary>
    /// Gets the <see cref="Guid"/> converter. The default stores a string.
    /// </summary>
    public IValueTypeConverter<Guid> GuidConverter { get; protected init; } = new GuidConverter();
}