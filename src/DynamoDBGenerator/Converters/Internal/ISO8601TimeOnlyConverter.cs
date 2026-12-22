using System;
using System.Globalization;
using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Internal;

namespace DynamoDBGenerator.Converters.Internal;

internal sealed class ISO8601TimeOnlyConverter : IValueTypeConverter<TimeOnly>, IStaticSingleton<ISO8601TimeOnlyConverter>
{
    public TimeOnly? Read(AttributeValue attributeValue)
    {
        return TimeOnly.TryParse(attributeValue.S, CultureInfo.InvariantCulture, out var timeOnly) ? timeOnly : null;
    }

    public AttributeValue Write(TimeOnly element)
    {
        return new AttributeValue {S = element.ToString("O", CultureInfo.InvariantCulture)};
    }
}
