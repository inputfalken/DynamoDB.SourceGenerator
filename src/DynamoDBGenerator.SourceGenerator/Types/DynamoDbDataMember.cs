using System.Security.Cryptography;
using System.Text;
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
            .FirstOrDefault(x => x is not null) ?? dataMember.Name;
        AttributeNameLiteral = SymbolDisplay.FormatLiteral(AttributeName, quote: true);
        Placeholder = ToPlaceholder(AttributeName);
        DataMember = dataMember;

        if (_attributes.Select(UnsupportedArgumentOrNull).FirstOrDefault(x => x is not null) is { } argument)
            throw new NotSupportedException($"'{argument}' on '{dataMember.Name}' is not supported, remove it");
    }

    private static string ToPlaceholder(string attributeName)
    {
        // An underscore that would look like an escaped character is escaped too, so that names never share a placeholder.
        var placeholder = $"#{Regex.Replace(attributeName, "[^a-zA-Z0-9_]|_(?=[0-9A-F]{4}[^a-zA-Z0-9])", x => $"_{(int)x.Value[0]:X4}_")}";

        // https://docs.aws.amazon.com/amazondynamodb/latest/developerguide/Constraints.html#limits-expression-parameters
        if (placeholder.Length <= 255)
            return placeholder;

        using var sha256 = SHA256.Create();
        return $"#{BitConverter.ToString(sha256.ComputeHash(Encoding.UTF8.GetBytes(attributeName))).Replace("-", null)}";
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
            _ => throw new NotSupportedException($"'{attributeData}' is not supported, pass only a non-empty name")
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

    public bool HasAttribute(string name) => _attributes.Any(x => x.AttributeClass?.Name == name);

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

    /// <summary>
    ///     The keys of the table, whose index name is null, followed by those of its indexes. Empty when the table has no partition key.
    /// </summary>
    public static (string? IndexName, DynamoDbDataMember[] PartitionKeys, DynamoDbDataMember[] SortKeys)[] GetKeySchemas(IEnumerable<DynamoDbDataMember> members, MarshallerOptions options)
    {
        var keys = members
            .SelectMany(x => x._attributes, (x, y) => (Member: x, Attribute: y))
            .SelectMany(
                x => x.Attribute.AttributeClass?.Name switch
                {
                    Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBHashKey or Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBRangeKey => new string?[] {null},
                    Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBLocalSecondaryIndexRangeKey
                        or Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBGlobalSecondaryIndexHashKey
                        or Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBGlobalSecondaryIndexRangeKey => IndexNames(x.Attribute, x.Member.DataMember.Name),
                    _ => Enumerable.Empty<string?>()
                },
                (x, y) => (x.Member, Role: x.Attribute.AttributeClass?.Name, IndexName: y)
            )
            .Distinct()
            .ToArray();

        if (keys.Select(x => x.Member.DataMember).FirstOrDefault(x => options.CanBeKey(x.TypeIdentifier) is false) is {Name: { } name} dataMember)
            throw new NotSupportedException($"'{name}' cannot be a key, because '{dataMember.TypeIdentifier.TypeSymbol.ToDisplayString()}' is not stored as a string, number or binary value. Remove the key attribute, or add a custom converter if the table has this key.");

        var partitionKeys = MembersOf(keys, Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBHashKey);

        var schemas = keys
            .GroupBy(x => x.IndexName)
            .OrderBy(x => x.Key is not null)
            .Select(x => x.Key is null
                ? Table(partitionKeys, MembersOf(x, Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBRangeKey))
                : Index(x.Key, x.ToArray()))
            .ToArray();

        return partitionKeys.Length is 0
            ? Array.Empty<(string?, DynamoDbDataMember[], DynamoDbDataMember[])>()
            : schemas;

        static (string?, DynamoDbDataMember[], DynamoDbDataMember[]) Table(DynamoDbDataMember[] partitionKeys, DynamoDbDataMember[] sortKeys)
        {
            if (new[] {partitionKeys, sortKeys}.FirstOrDefault(x => x.Length > 1) is { } several)
                throw new NotSupportedException($"A table can only have one {(several == partitionKeys ? "partition" : "sort")} key, but several members have its attribute: {string.Join(", ", several.Select(x => x.DataMember.Name))}");

            ThrowIfShared(partitionKeys, sortKeys, "the table");
            return (null, partitionKeys, sortKeys);
        }

        (string?, DynamoDbDataMember[], DynamoDbDataMember[]) Index(string indexName, (DynamoDbDataMember Member, string? Role, string? IndexName)[] keys)
        {
            var localSortKeys = MembersOf(keys, Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBLocalSecondaryIndexRangeKey);
            if (localSortKeys.Length > 0 && keys.Length > 1)
                throw new NotSupportedException($"Several indexes have the name '{indexName}'");

            var globalPartitionKeys = MembersOf(keys, Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBGlobalSecondaryIndexHashKey);
            var globalSortKeys = MembersOf(keys, Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBGlobalSecondaryIndexRangeKey);
            var indexPartitionKeys = globalPartitionKeys.Length > 0 ? globalPartitionKeys : partitionKeys;
            var indexSortKeys = localSortKeys.Length > 0 ? localSortKeys : globalSortKeys;
            ThrowIfShared(indexPartitionKeys, indexSortKeys, $"the index '{indexName}'");

            // https://docs.aws.amazon.com/amazondynamodb/latest/developerguide/GSI.html#GSI.MultiAttributeKeys
            return globalPartitionKeys.Length > 4 || globalSortKeys.Length > 4
                ? throw new NotSupportedException($"The index '{indexName}' has too many keys, because DynamoDB allows at most 4 partition keys and 4 sort keys")
                : (indexName, indexPartitionKeys, indexSortKeys);
        }

        static void ThrowIfShared(IEnumerable<DynamoDbDataMember> partitionKeys, IEnumerable<DynamoDbDataMember> sortKeys, string owner)
        {
            if (partitionKeys.Intersect(sortKeys).FirstOrDefault() is { } shared)
                throw new NotSupportedException($"'{shared.DataMember.Name}' cannot be both the partition key and the sort key of {owner}");
        }

        static DynamoDbDataMember[] MembersOf(IEnumerable<(DynamoDbDataMember Member, string? Role, string? IndexName)> keys, string role) =>
            keys.Where(x => x.Role == role).Select(x => x.Member).ToArray();

        static IEnumerable<string?> IndexNames(AttributeData attribute, string member)
        {
            var names = attribute.NamedArguments
                .Where(x => x.Key is Constants.AWSSDKDynamoDBv2.Attribute.IndexNamesArgument)
                .Select(x => x.Value)
                .Concat(attribute.ConstructorArguments)
                .Select(x => (x is {Kind: TypedConstantKind.Array, IsNull: false} ? x.Values.Select(FilterString) : new[] {FilterString(x)})
                    .OfType<string>()
                    .ToArray()
                )
                .FirstOrDefault(x => x.Length > 0) ?? throw new NotSupportedException($"The index attribute on '{member}' has no index name");

            // https://docs.aws.amazon.com/amazondynamodb/latest/developerguide/Constraints.html#limits-naming-rules-tables-secondary-indexes
            return names.FirstOrDefault(x => Regex.IsMatch(x, @"\A[a-zA-Z0-9_.-]{3,255}\z") is false) is { } invalid
                ? throw new NotSupportedException($"The index name '{invalid}' is not valid, it must have 3 to 255 characters and only letters, digits, '_', '-' and '.'")
                : names;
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