using System;
using System.Globalization;
using System.Runtime.CompilerServices;
using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Exceptions;
namespace DynamoDBGenerator.Internal;

/// <summary>
///     This is an internal API that supports the source generator and not subject to
///     the same compatibility standards as public APIs. It may be changed or removed without notice in
///     any release. You should only use it directly in your code with extreme caution and knowing that
///     doing so can result in application failures when updating to a new version.
/// </summary>
public static class ExceptionHelper
{
#pragma warning disable CS1591
    internal const string UnknownMember = "<UNKNOWN>";

    internal static string UnknownElementOf(string? memberName) => $"{memberName}[UNKNOWN]";

    public static DynamoDBMarshallingException NotNull(string? memberName)
    {
        return new DynamoDBMarshallingException(memberName ?? UnknownMember, "The value is null or missing, but its type is not nullable. To allow this, make the type nullable.");
    }

    public static DynamoDBMarshallingException NotReadable(AttributeValue? attributeValue, string? memberName)
    {
        return MarshallHelper.IsNullOrEmpty(attributeValue) ? NotNull(memberName) : NotReadable(memberName);
    }

    internal static DynamoDBMarshallingException NotReadable(string? memberName)
    {
        return new DynamoDBMarshallingException(memberName ?? UnknownMember, "The stored value cannot be converted to the type of the data member. Correct the stored value, or add a custom converter that can read it.");
    }

    internal static DynamoDBMarshallingException MembersOfNull(string memberName)
    {
        return new DynamoDBMarshallingException(memberName, "The data member is null, so its members cannot be used in an expression.");
    }

    public static DynamoDBMarshallingException ExpressionArgumentNotNull(string argumentName)
    {
        return new DynamoDBMarshallingException(argumentName, "The argument of an expression cannot be null.");
    }

    internal static DynamoDBMarshallingException SetContainsNull(string? memberName)
    {
        return new DynamoDBMarshallingException(UnknownElementOf(memberName), "A set cannot contain null, because DynamoDB does not allow it.");
    }

    internal static DynamoDBMarshallingException SetIsEmpty(string? memberName)
    {
        return new DynamoDBMarshallingException(memberName ?? UnknownMember, "A set cannot be empty, because DynamoDB does not allow it. To store no values, make the data member nullable and set it to null.");
    }

    internal static DynamoDBMarshallingException KeyIsNull(string? memberName)
    {
        return new DynamoDBMarshallingException(memberName ?? UnknownMember, "A key cannot be null, because it is the name of an attribute.");
    }

    internal static DynamoDBMarshallingException NumberOutOfRange(string memberName, IFormattable number)
    {
        return new DynamoDBMarshallingException(memberName, $"The number '{number.ToString(null, CultureInfo.InvariantCulture)}' cannot be stored, because DynamoDB only allows 0 and numbers between 1E-130 and 9.9999999999999999999999999999999999999E+125, positive or negative. To store it in another way, add a custom converter.");
    }

    internal static DynamoDBMarshallingException HalfOfSurrogatePair(char character)
    {
        return new DynamoDBMarshallingException(UnknownMember, $"The character 'U+{(int)character:X4}' is half of a surrogate pair and cannot be stored, because DynamoDB stores strings as UTF-8. Use a string for the whole pair.");
    }

    public static NotSupportedException KeyHasSeveralAttributes(string index, string argumentName)
    {
        return new NotSupportedException($"Argument '{argumentName}' cannot be used for the index '{index}', because that part of the key has several attributes.");
    }

    public static DynamoDBMarshallingException KeysInvalidArgument(string memberName, string argumentName, object? value, Type expectedType)
    {
        return new DynamoDBMarshallingException(memberName, value is null
            ? $"Argument '{argumentName}' cannot be null."
            : $"Argument '{argumentName}' must have the type '{expectedType}', but has the type '{value.GetType()}'.");
    }

    public static InvalidOperationException KeysValueWithNoCorrespondence(string argumentName)
    {
        return new InvalidOperationException($"Argument '{argumentName}' cannot be used, because no data member has the attribute for that key.");
    }

    public static InvalidOperationException NoDynamoDBAttributes(string typeName)
    {
        return new InvalidOperationException($"Keys cannot be created for '{typeName}', because no data member has [DynamoDBHashKey]. Keys of indexes need it too.");
    }

    public static InvalidOperationException NoPartitionKey(string typeName)
    {
        return new InvalidOperationException($"'{typeName}' has no partition key. Add [DynamoDBHashKey] to the data member that is the partition key of the table.");
    }

    internal static InvalidOperationException KeyNotProvided(Type trackerType, [CallerMemberName] string key = "")
    {
        return new InvalidOperationException($"'{trackerType}' does not provide '{key}'. If it is generated, build its project with DynamoDBGenerator 3.1.0 or later. If it is written by hand, implement '{key}'.");
    }

    public static ArgumentOutOfRangeException MismatchedIndex(string index)
    {
        return new ArgumentOutOfRangeException(nameof(index), $"No data member has an attribute for an index with the name '{index}'.");
    }
#pragma warning restore CS1591
}