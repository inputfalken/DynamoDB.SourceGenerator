using System.Runtime.CompilerServices;
using Amazon.DynamoDBv2.Model;

namespace DynamoDBGenerator.SourceGenerator.Tests.Support;

public sealed record StoredCase(
    Func<Dictionary<string, AttributeValue>> Marshall,
    Func<object?> Unmarshall,
    object? Value,
    Dictionary<string, AttributeValue> Attributes
);

/// <summary>
/// Theory rows for a <see cref="Container{T}"/>, labelled with the marshaller and the value as they are written in the test.
/// </summary>
public static class ContainerRows
{
    /// <summary>
    /// A value and what it is stored as, where <see langword="null"/> means that the attribute is left out.
    /// </summary>
    public static TheoryDataRow<StoredCase> Stored<T, TArgument, TNames, TValues>(
        IDynamoDBMarshaller<Container<T>, TArgument, TNames, TValues> marshaller,
        T value,
        AttributeValue? attribute,
        [CallerArgumentExpression(nameof(marshaller))] string marshallerText = "",
        [CallerArgumentExpression(nameof(value))] string valueText = ""
    )
        where TNames : IAttributeExpressionNameTracker
        where TValues : IAttributeExpressionValueTracker<TArgument>
    {
        var attributes = Attributes(attribute);

        return new(new(() => marshaller.Marshall(new(value)), () => marshaller.Unmarshall(attributes).Element, value, attributes))
        {
            Label = $"{marshallerText}: {valueText}"
        };
    }

    /// <summary>
    /// A stored value that can not be read.
    /// </summary>
    public static TheoryDataRow<Action> Unreadable<T, TArgument, TNames, TValues>(
        IDynamoDBMarshaller<Container<T>, TArgument, TNames, TValues> marshaller,
        AttributeValue? attribute,
        [CallerArgumentExpression(nameof(marshaller))] string marshallerText = "",
        [CallerArgumentExpression(nameof(attribute))] string attributeText = ""
    )
        where TNames : IAttributeExpressionNameTracker
        where TValues : IAttributeExpressionValueTracker<TArgument> =>
        new(() => marshaller.Unmarshall(Attributes(attribute))) { Label = $"{marshallerText}: {attributeText}" };

    /// <summary>
    /// A value that can not be stored.
    /// </summary>
    public static TheoryDataRow<Action> Unwritable<T, TArgument, TNames, TValues>(
        IDynamoDBMarshaller<Container<T>, TArgument, TNames, TValues> marshaller,
        T value,
        [CallerArgumentExpression(nameof(marshaller))] string marshallerText = "",
        [CallerArgumentExpression(nameof(value))] string valueText = ""
    )
        where TNames : IAttributeExpressionNameTracker
        where TValues : IAttributeExpressionValueTracker<TArgument> =>
        new(() => marshaller.Marshall(new(value))) { Label = $"{marshallerText}: {valueText}" };

    private static Dictionary<string, AttributeValue> Attributes(AttributeValue? attribute) =>
        attribute is null ? [] : new() { [nameof(Container<>.Element)] = attribute };
}
