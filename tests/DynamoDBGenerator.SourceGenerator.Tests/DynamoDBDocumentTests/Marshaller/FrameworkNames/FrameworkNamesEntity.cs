using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Options;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Marshaller.FrameworkNames;

[DynamoDbMarshallerOptions(EnumConversion = EnumConversion.Name)]
[DynamoDBMarshaller]
public partial class FrameworkNamesEntity
{
    [DynamoDBHashKey]
    public string System { get; set; } = "";

    [DynamoDBGlobalSecondaryIndexHashKey("Index")]
    public string Amazon { get; set; } = "";

    public DayOfWeek Day { get; set; }
    public List<Enum> Children { get; set; } = [];
    public global::System.Collections.Generic.Dictionary<string, int> Numbers { get; set; } = [];
    public global::System.Collections.Generic.HashSet<string> Texts { get; set; } = [];
}

public class Enum
{
    public string? Name { get; set; }
}

public class System;

public class Amazon;

public class DynamoDBGenerator;

public class ArgumentNullException;

public class NotImplementedException;

public class AttributeValue;

public class Dictionary<TKey, TValue>;

public class HashSet<T>;

public class IEnumerable<T>;

public class KeyValuePair<TKey, TValue>;

public class Lazy<T>;

public class Func<T>;

public class IDynamoDBMarshaller<TEntity, TArgument, TNames, TValues>;

public class IDynamoDBKeyMarshaller;

public class IDynamoDBIndexKeyMarshaller;

public class DynamoDBKeyMarshallerDelegator;

public class IndexDynamoDBMarshallerDelegator;

public class IAttributeExpressionNameTracker;

public class IAttributeExpressionValueTracker<T>;
