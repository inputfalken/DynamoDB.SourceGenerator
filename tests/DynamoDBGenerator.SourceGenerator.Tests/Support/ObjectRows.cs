using System.Runtime.CompilerServices;
using Amazon.DynamoDBv2.Model;

namespace DynamoDBGenerator.SourceGenerator.Tests.Support;

public static class ObjectRows
{
    public static TheoryDataRow<StoredCase> Stored<T, TArgument, TNames, TValues>(
        IDynamoDBMarshaller<T, TArgument, TNames, TValues> marshaller,
        T value,
        Dictionary<string, AttributeValue> attributes,
        [CallerArgumentExpression(nameof(marshaller))] string marshallerText = ""
    )
        where TNames : IAttributeExpressionNameTracker
        where TValues : IAttributeExpressionValueTracker<TArgument> =>
        new(new(() => marshaller.Marshall(value), () => marshaller.Unmarshall(attributes), value, attributes))
        {
            Label = marshallerText
        };
}
