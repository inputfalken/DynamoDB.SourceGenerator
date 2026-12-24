using System;
namespace DynamoDBGenerator.Exceptions;

/// <summary>
/// The exception that is thrown when a value can not be stored in or read from DynamoDB.
/// </summary>
/// <remarks>
/// Common causes:
/// <list type="bullet">
///   <item><description>A data member that is not nullable is null or missing.</description></item>
///   <item><description>The stored value has another type than the data member.</description></item>
///   <item><description>DynamoDB does not allow the value, such as an empty set or <see cref="double.NaN"/>.</description></item>
/// </list>
/// </remarks>
public class DynamoDBMarshallingException : InvalidOperationException
{
    /// <summary>
    /// Initializes a new instance of the <see cref="DynamoDBMarshallingException"/> class.
    /// </summary>
    /// <param name="memberName">The name of the data member whose value caused the error.</param>
    /// <param name="message">A description of the error. <see cref="Exception.Message"/> also includes <paramref name="memberName"/>.</param>
    public DynamoDBMarshallingException(string memberName, string message) : base($"{message} (Data member '{memberName}')")
    {
        MemberName = memberName;
        Reason = message;
    }

    /// <summary>
    /// Gets the name of the data member whose value caused the error. Errors in a collection include the position or key, such as <c>Tags[0]</c>.
    /// </summary>
    public string MemberName { get; }

    internal string Reason { get; }
}