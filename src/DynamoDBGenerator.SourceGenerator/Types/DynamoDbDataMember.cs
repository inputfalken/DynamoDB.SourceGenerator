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
            // Last, because members with several names are already saved under one of those above.
            .Concat(_attributes.Select(OtherAttributeNameSelector))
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

    private static string? OtherAttributeNameSelector(AttributeData attributeData)
    {
        return FilterString(attributeData.NamedArguments.FirstOrDefault(x => x.Key is Constants.AWSSDKDynamoDBv2.Attribute.AttributeNameArgument).Value)
               ?? (attributeData.AttributeConstructor?.Parameters.FirstOrDefault()?.Name is "attributeName"
                   ? FilterString(attributeData.ConstructorArguments[0])
                   : null);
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
        return symbol
            .GetAttributes()
            .Where(x => x.AttributeClass is {ContainingAssembly.Name: Constants.AWSSDKDynamoDBv2.AssemblyName})
            .ToArray();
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
            .SelectMany(x => GetIndexNames(x.Attribute),
                (x, y) => new LocalSecondaryIndex(x.DataMember, y));

        var gsi = items
            .Where(x => x.Attribute.AttributeClass is
            {
                Name: Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBGlobalSecondaryIndexHashKey or Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBGlobalSecondaryIndexRangeKey
            })
            .SelectMany(
                x => GetIndexNames(x.Attribute).DefaultIfEmpty(),
                (x, y) => (x.DataMember, x.Attribute, IndexName: y ?? throw new NotSupportedException($"The index attribute on '{x.DataMember.DataMember.Name}' has no index name"))
            )
            .GroupBy(x => x.IndexName)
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

                return new GlobalSecondaryIndex(gsiPartitionKey ?? partitionKey.Value, gsiRangeKey, x.Key);
            });

        return new DynamoDBKeyStructure(partitionKey.Value, rangeKey, lsi, gsi);

        static IEnumerable<string> GetIndexNames(AttributeData attribute) =>
            attribute.NamedArguments
                .Where(x => x.Key is Constants.AWSSDKDynamoDBv2.Attribute.IndexNamesArgument)
                .Select(x => x.Value)
                .Concat(attribute.ConstructorArguments)
                .Select(x => (x is {Kind: TypedConstantKind.Array, IsNull: false} ? x.Values.Select(FilterString) : new[] {FilterString(x)})
                    .OfType<string>()
                    .ToArray()
                )
                .FirstOrDefault(x => x.Length > 0) ?? Enumerable.Empty<string>();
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