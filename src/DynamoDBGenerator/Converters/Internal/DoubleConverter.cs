using System.Globalization;
using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Internal;

namespace DynamoDBGenerator.Converters.Internal;

internal sealed class DoubleConverter : IValueTypeConverter<double>, IStaticSingleton<DoubleConverter>
{
    public double? Read(AttributeValue attributeValue)
    {
        return double.TryParse(attributeValue.N, CultureInfo.InvariantCulture, out var @double) ? @double : null;
    }

    public AttributeValue Write(double element)
    {
        return new AttributeValue { N = MarshallHelper.ToNumberOrNull(element) ?? throw ExceptionHelper.NumberOutOfRange(ExceptionHelper.UnknownMember, element) };
    }
}