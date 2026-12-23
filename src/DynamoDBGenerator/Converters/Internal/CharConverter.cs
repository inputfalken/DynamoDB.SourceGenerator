using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Internal;

namespace DynamoDBGenerator.Converters.Internal;

internal sealed class CharConverter : IValueTypeConverter<char>, IStaticSingleton<CharConverter>
{
    public char? Read(AttributeValue attributeValue)
    {
        return attributeValue.S is [var @char] ? @char : null;
    }

    public AttributeValue Write(char element)
    {
        return new AttributeValue { S = element.ToString() };
    }
}