using System.Globalization;
using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Internal;

namespace DynamoDBGenerator.Converters.Internal;

internal sealed class FloatConverter : IValueTypeConverter<float>, IStaticSingleton<FloatConverter>
{
    public float? Read(AttributeValue attributeValue)
    {
        return float.TryParse(attributeValue.N, CultureInfo.InvariantCulture, out var @float) && float.IsFinite(@float) ? @float : null;
    }

    public AttributeValue Write(float element)
    {
        return new AttributeValue { N = MarshallHelper.ToNumberOrNull(element) ?? throw ExceptionHelper.NumberOutOfRange(ExceptionHelper.UnknownMember, element) };
    }
}