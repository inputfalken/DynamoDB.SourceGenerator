using Microsoft.CodeAnalysis;

namespace DynamoDBGenerator.SourceGenerator.Types;

/// <summary>
///     A DynamoDB data member that originates from either a field or property.
/// </summary>
public readonly struct DynamoDbDataMember
{
    public DynamoDbDataMember(in DataMember dataMember, IReadOnlyList<AttributeData> attributeData)
    {
        _attributes = attributeData;
        AttributeName = _attributes
            .Select(AttributeNameSelector)
            .FirstOrDefault(x => string.IsNullOrWhiteSpace(x) is false) ?? dataMember.Name;
        DataMember = dataMember;
    }

    private static string? AttributeNameSelector(AttributeData attributeData)
    {
        return attributeData switch
        {
            {AttributeClass: null} => null,
            {AttributeClass.Name: Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBHashKey, ConstructorArguments.Length: 1} when FilterString(attributeData.ConstructorArguments[0]) is { } attributeName => attributeName,
            {AttributeClass.Name: Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBRangeKey, ConstructorArguments.Length: 1} when FilterString(attributeData.ConstructorArguments[0]) is { } attributeName => attributeName,
            {AttributeClass.Name: Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBProperty, ConstructorArguments.Length: 1} when FilterString(attributeData.ConstructorArguments[0]) is { } attributeName => attributeName,
            {
                AttributeClass.Name: Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBHashKey or Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBRangeKey or Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBProperty,
                ConstructorArguments.Length: > 0
            } => throw new InvalidOperationException("Unable to extract attributeName constructor argument from DynamoDBAttributes."),
            _ => null
        };
    }


    /// <summary>
    ///     The name of a DynamoDB attribute
    /// </summary>
    /// <example>
    ///     https://docs.aws.amazon.com/amazondynamodb/latest/developerguide/WorkingWithItems.html
    /// </example>
    public string AttributeName { get; }

    /// <inheritdoc cref="Types.DataMember" />
    public DataMember DataMember { get; }

    private readonly IReadOnlyList<AttributeData> _attributes;


    public static AttributeData[] GetDynamoDbAttributes(ISymbol symbol)
    {
        var attributes = symbol
            .GetAttributes()
            .Where(x => x.AttributeClass is {ContainingAssembly.Name: Constants.AWSSDKDynamoDBv2.AssemblyName})
            .ToArray();

        return symbol is IPropertySymbol {OverriddenProperty: { } overridden}
            ? attributes.Concat(GetDynamoDbAttributes(overridden).Where(IsInherited)).ToArray()
            : attributes;

        // Same rules as the SDK: an attribute on the override replaces the inherited one, unless several are allowed on a member.
        bool IsInherited(AttributeData inherited) =>
            inherited.AttributeClass is {Name: Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBGlobalSecondaryIndexHashKey or Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBGlobalSecondaryIndexRangeKey}
            || attributes.All(x => SymbolEqualityComparer.Default.Equals(x.AttributeClass, inherited.AttributeClass) is false);
    }
    public static bool IsIgnored(AttributeData[] attributes)
    {
        return attributes.Length is not 0 && attributes.Any(x => x.AttributeClass is {Name: Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBIgnore});
    }

    public static DynamoDBKeyStructure? GetKeyStructure(IEnumerable<DynamoDbDataMember> members)
    {
        var items = members
            .SelectMany(x => x._attributes, (x, y) => (DataMember: x, Attribute: y))
            .ToArray();

        var partitionKey = items
            .Where(x => x.Attribute.AttributeClass is {Name: Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBHashKey})
            .Select(x => x.DataMember)
            .Cast<DynamoDbDataMember?>()
            .FirstOrDefault();

        if (partitionKey is null)
            return null;

        var rangeKey = items
            .Where(x => x.Attribute.AttributeClass is {Name: Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBRangeKey})
            .Select(x => x.DataMember)
            .Cast<DynamoDbDataMember?>()
            .FirstOrDefault();

        var lsi = items
            .Where(x => x.Attribute.AttributeClass is {Name: Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBLocalSecondaryIndexRangeKey})
            .SelectMany(x => GetStringArrayFromConstructor(x.Attribute),
                (x, y) => new LocalSecondaryIndex(x.DataMember, y!));

        var gsi = items
            .Where(x => x.Attribute.AttributeClass is
            {
                Name: Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBGlobalSecondaryIndexHashKey or Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBGlobalSecondaryIndexRangeKey
            })
            .GroupBy(x => x.Attribute.AttributeClass!.Name switch
            {
                Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBGlobalSecondaryIndexHashKey
                    when GetStringArrayFromConstructor(x.Attribute).FirstOrDefault() is { } index => index,
                Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBGlobalSecondaryIndexRangeKey
                    when GetStringArrayFromConstructor(x.Attribute).FirstOrDefault() is { } index => index,
                _ => throw new NotSupportedException(x.DataMember.DataMember.TypeIdentifier.TypeSymbol.ToDisplayString())
            })
            .Select(x =>
            {
                var gsiPartitionKey = x
                    .Where(y => y.Attribute.AttributeClass is {Name: Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBGlobalSecondaryIndexHashKey})
                    .Select(y => y.DataMember)
                    .Cast<DynamoDbDataMember?>()
                    .FirstOrDefault();

                var gsiRangeKey = x
                    .Where(y => y.Attribute.AttributeClass is {Name: Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBGlobalSecondaryIndexRangeKey})
                    .Select(y => y.DataMember)
                    .Cast<DynamoDbDataMember?>()
                    .FirstOrDefault();

                if (gsiPartitionKey is null)
                    throw new NotSupportedException("Could not determine GSI");

                return new GlobalSecondaryIndex(gsiPartitionKey.Value, gsiRangeKey, x.Key);
            });

        return new DynamoDBKeyStructure(partitionKey.Value, rangeKey, lsi, gsi);

        static IEnumerable<string> GetStringArrayFromConstructor(AttributeData attribute)
        {
            if (attribute.ConstructorArguments.Select(FilterString).FirstOrDefault(x => x is not null) is { } str)
                return new[] {str};

            return attribute.ConstructorArguments
                .Where(y => y.Kind is TypedConstantKind.Array)
                .Select(y => y.Values
                        .Select(FilterString)
                        .Where(x => x is not null) as IEnumerable<string>
                )
                .FirstOrDefault() ?? Enumerable.Empty<string>();
        }
    }

    private static string? FilterString(TypedConstant constant) =>
        constant is
        {
            Kind: TypedConstantKind.Primitive,
            Value: string str
        }
        && string.IsNullOrWhiteSpace(str) is false
            ? str
            : null;
}