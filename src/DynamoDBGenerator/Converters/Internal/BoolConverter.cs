using Amazon.DynamoDBv2.Model;

namespace DynamoDBGenerator.Converters.Internal;

internal sealed class BoolConverter : IValueTypeConverter<bool>
{
    public bool? Read(AttributeValue attributeValue)
    {
        return attributeValue.BOOL;
    }

    public AttributeValue Write(bool element)
    {
        return new AttributeValue { BOOL = element };
    }
}