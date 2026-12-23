using System;
using System.Globalization;
using System.Xml;
using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Internal;

namespace DynamoDBGenerator.Converters.Internal;

internal sealed class ISO8601TimeSpanConverter : IValueTypeConverter<TimeSpan>, IStaticSingleton<ISO8601TimeSpanConverter>
{
    public TimeSpan? Read(AttributeValue attributeValue)
    {
        var @string = attributeValue.S;
        if (string.IsNullOrWhiteSpace(@string))
            return null;

        if (@string.Contains('P') is false)
            return TimeSpan.TryParse(@string, CultureInfo.InvariantCulture, out var timespan) 
                ? timespan 
                : null;
        try
        {
            return XmlConvert.ToTimeSpan(@string);
        }
        catch
        {
            return null;
        }
    }

    public AttributeValue Write(TimeSpan element)
    {
        return new AttributeValue { S = XmlConvert.ToString(element) };
    }
}