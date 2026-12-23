using System.Text.RegularExpressions;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;

namespace DynamoDBGenerator.SourceGenerator.Types;

/// <summary>
///     A DynamoDB data member that originates from either a field or property.
/// </summary>
public sealed class DynamoDbDataMember
{
    public DynamoDbDataMember(in DataMember dataMember, IReadOnlyList<AttributeData> attributeData)
    {
        _attributes = attributeData;
        AttributeName = _attributes
            .Select(AttributeNameSelector)
            // Last, because members with several names are already saved under one of those above.
            .Concat(_attributes.Select(OtherAttributeNameSelector))
            .FirstOrDefault(x => string.IsNullOrWhiteSpace(x) is false) ?? dataMember.Name;
        AttributeNameLiteral = SymbolDisplay.FormatLiteral(AttributeName, quote: true);
        // An underscore that would look like an escaped character is escaped too, so that names never share a placeholder.
        Placeholder = $"#{Regex.Replace(AttributeName, "[^a-zA-Z0-9_]|_(?=[0-9A-F]{4}[^a-zA-Z0-9])", x => $"_{(int)x.Value[0]:X4}_")}";
        DataMember = dataMember;

        if (_attributes.Select(UnsupportedArgumentOrNull).FirstOrDefault(x => x is not null) is { } argument)
            throw new NotSupportedException($"'{argument}' on '{dataMember.Name}' is not supported, remove it");
    }

    private static string? UnsupportedArgumentOrNull(AttributeData attributeData)
    {
        return attributeData.NamedArguments.FirstOrDefault(x => x is
               {
                   Key: Constants.AWSSDKDynamoDBv2.Attribute.ConverterArgument, Value.IsNull: false
               } or
               {
                   Key: Constants.AWSSDKDynamoDBv2.Attribute.StoreAsEpochArgument or Constants.AWSSDKDynamoDBv2.Attribute.StoreAsEpochLongArgument,
                   Value.Value: true
               }).Key
               ?? (attributeData.ConstructorArguments.Any(x => x is {Kind: TypedConstantKind.Primitive, Value: true})
                   ? Constants.AWSSDKDynamoDBv2.Attribute.StoreAsEpochArgument
                   : null)
               ?? (attributeData.AttributeConstructor?.Parameters.LastOrDefault()?.Name is "converter"
                   && attributeData.ConstructorArguments.Last().IsNull is false
                   ? Constants.AWSSDKDynamoDBv2.Attribute.ConverterArgument
                   : null);
    }

    private static string? AttributeNameSelector(AttributeData attributeData)
    {
        return attributeData switch
        {
            {ConstructorArguments.Length: 0} or not {AttributeClass.Name: Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBHashKey or Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBRangeKey or Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBProperty} => null,
            {ConstructorArguments.Length: 1} when FilterString(attributeData.ConstructorArguments[0]) is { } attributeName => attributeName,
            _ => throw new NotSupportedException($"'{attributeData}' is not supported, only a name is")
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

    public string AttributeNameLiteral { get; }

    /// <summary>
    ///     The name used in expressions, where DynamoDB only allows letters, digits and underscores.
    /// </summary>
    public string Placeholder { get; }

    /// <inheritdoc cref="Types.DataMember" />
    public DataMember DataMember { get; }

    private readonly IReadOnlyList<AttributeData> _attributes;


    public static AttributeData[] GetDynamoDbAttributes(ISymbol symbol)
    {
        var attributes = symbol
            .GetAttributes()
            .Where(x => x.AttributeClass is {ContainingAssembly.Name: Constants.AWSSDKDynamoDBv2.AssemblyName})
            // An ignored property has no effect on the one that overrides it.
            .Where(_ => IsIgnored(symbol) is false)
            .ToArray();

        // Same rules as the SDK: an inherited name wins, but the same attribute on the override replaces the inherited one, unless several are allowed.
        return symbol is IPropertySymbol {OverriddenProperty: { } overridden}
            ? GetDynamoDbAttributes(overridden).Where(IsInherited).Concat(attributes).ToArray()
            : attributes;

        bool IsInherited(AttributeData inherited) =>
            inherited.AttributeClass is {Name: Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBGlobalSecondaryIndexHashKey or Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBGlobalSecondaryIndexRangeKey}
            || attributes.All(x => SymbolEqualityComparer.Default.Equals(x.AttributeClass, inherited.AttributeClass) is false);
    }

    public static bool IsIgnored(ISymbol symbol) =>
        symbol.GetAttributes().Any(x => x.AttributeClass is
        {
            Name: Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBIgnore,
            ContainingAssembly.Name: Constants.AWSSDKDynamoDBv2.AssemblyName
        });

    public static DynamoDBKeyStructure? GetKeyStructure(IEnumerable<DynamoDbDataMember> members)
    {
        var items = members
            .SelectMany(x => x._attributes, (x, y) => (DataMember: x, Attribute: y))
            .ToArray();

        var partitionKey = MemberOrNull(items, Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBHashKey);

        if (partitionKey is null)
            return null;

        var rangeKey = MemberOrNull(items, Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBRangeKey);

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
            .GroupBy(x => x.IndexName, x => (x.DataMember, x.Attribute))
            .Select(x => new GlobalSecondaryIndex(
                MemberOrNull(x, Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBGlobalSecondaryIndexHashKey) ?? partitionKey,
                MemberOrNull(x, Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBGlobalSecondaryIndexRangeKey),
                x.Key
            ));

        return new DynamoDBKeyStructure(partitionKey, rangeKey, lsi, gsi);

        static DynamoDbDataMember? MemberOrNull(IEnumerable<(DynamoDbDataMember DataMember, AttributeData Attribute)> items, string attributeName) =>
            items.FirstOrDefault(x => x.Attribute.AttributeClass?.Name == attributeName).DataMember;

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