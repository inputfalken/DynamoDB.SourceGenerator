using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Internal;

namespace DynamoDBGenerator.Converters.Internal;

internal sealed class BoolConverter : IValueTypeConverter<bool>, IStaticSingleton<BoolConverter>
{
    public bool? Read(AttributeValue attributeValue)
    {
        return attributeValue.IsBOOLSet ? attributeValue.BOOL : null;
    }

    public AttributeValue Write(bool element)
    {
        return new AttributeValue { BOOL = element };
    }
}