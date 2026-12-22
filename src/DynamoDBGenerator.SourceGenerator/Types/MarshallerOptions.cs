using DynamoDBGenerator.SourceGenerator.Extensions;
using DynamoDBGenerator.SourceGenerator.Generations;
using Microsoft.CodeAnalysis;
using static DynamoDBGenerator.SourceGenerator.Constants.DynamoDBGenerator.Attribute.DynamoDbMarshallerOptionsArgument;

namespace DynamoDBGenerator.SourceGenerator.Types;

public readonly struct MarshallerOptions
{
    private readonly INamedTypeSymbol _convertersType;
    private readonly int _enumStrategy;
    // TODO name needs to take namespace etc into account in order to make it accessible from the outside.
    private const string DefaultTypeName = "MarshallerOptions";
    public const string FieldReference = "___options___";
    public const string ParamReference = "options";
    private const string ConvertersProperty = "Converters";
    private readonly string _converterFullPath;
    private readonly string _namespacePrefix;
    private readonly string _typeName;
    private readonly string _originalTypePrefix;
    private readonly HashSet<string> _clashingNames;
    private readonly HashSet<string> _sharedTrackerNames;
    public Func<ITypeSymbol, DynamoDbDataMember[]> GetDynamoDbProperties { get; }
    public string FullName { get; }
    public string FieldDeclaration { get; }

    public string QualifyWithNamespace(string typeName) => $"{_namespacePrefix}{typeName}";
    public bool IsUnknown(TypeIdentifier typeIdentifier) => IsUnknown(typeIdentifier, Converters);
    public bool IsConvertable(TypeIdentifier typeIdentifier) => IsConvertable(typeIdentifier, Converters);

    private static bool IsUnknown(TypeIdentifier typeIdentifier, Dictionary<ISymbol?, string> converters) =>
        typeIdentifier is UnknownType && IsConvertable(typeIdentifier, converters) is false;

    private static bool IsConvertable(TypeIdentifier typeIdentifier, Dictionary<ISymbol?, string> converters) =>
        typeIdentifier.TypeSymbol.TypeKind is TypeKind.Enum || converters.ContainsKey(typeIdentifier.TypeSymbol);

    private MarshallerOptions(
        INamedTypeSymbol originalType,
        INamedTypeSymbol convertersType,
        IEnumerable<KeyValuePair<string, ITypeSymbol>> converters,
        int enumStrategy,
        IEnumerable<DynamoDBMarshallerArguments> arguments
    )
    {
        var convertersByType = converters
            .GroupBy(x => x.Value, x => x.Key.ToEscapedIdentifier(), SymbolEqualityComparer.Default)
            .ToDictionary(
                x => x.Key,
                x => x.Count() is 1 ? x.First() : throw new NotSupportedException($"'{x.Key}' has several converters: {string.Join(", ", x)}"),
                SymbolEqualityComparer.Default
            );
        var getDynamoDbProperties = TypeExtensions.CacheFactory(
            SymbolEqualityComparer.IncludeNullability,
            TypeExtensions.GetDynamoDbProperties
        );
        var isMarshalled = WithDependencies(arguments.SelectMany(x => new[] { x.EntityTypeSymbol, x.ArgumentType }), Dependencies)
            .Any(x => BaseTypes(x.TypeSymbol).Prepend(x.TypeSymbol).Contains(originalType, SymbolEqualityComparer.Default));
        var marshalledMembers = isMarshalled
            ? getDynamoDbProperties(originalType)
            : Array.Empty<DynamoDbDataMember>();
        var clashingNames = new HashSet<string>(
            originalType.GetMembers().Select(x => x.Name)
                .Append(originalType.Name)
                .Concat(marshalledMembers.Select(x => x.DataMember.Name))
                .Concat(arguments.Select(x => x.AccessName).OfType<string>())
        );

        Converters = convertersByType;
        GetDynamoDbProperties = getDynamoDbProperties;
        _clashingNames = clashingNames;
        _sharedTrackerNames = new HashSet<string>(
            TrackerNames(arguments.Select(x => x.EntityTypeSymbol), AttributeExpressionName.Suffix)
                .Concat(TrackerNames(arguments.Select(x => x.ArgumentType), AttributeExpressionValue.Suffix))
                .GroupBy(x => x)
                .Where(x => x.Count() > 1)
                .Select(x => x.Key)
        );
        _convertersType = convertersType;
        _enumStrategy = enumStrategy;
        _converterFullPath = _convertersType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
        _originalTypePrefix = $"{originalType.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)}.";
        _typeName = ToAvailableName(DefaultTypeName, clashingNames.Contains);
        FullName = $"{_originalTypePrefix}{_typeName}";
        _namespacePrefix = originalType.ContainingNamespace.IsGlobalNamespace
            ? "global::"
            : $"{originalType.ContainingNamespace.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)}.";
        FieldDeclaration = $"private readonly {FullName} {FieldReference};";

        IEnumerable<TypeIdentifier> Dependencies(TypeIdentifier type) => type switch
        {
            _ when IsConvertable(type, convertersByType) => Enumerable.Empty<TypeIdentifier>(),
            SingleGeneric x => new[] { x.T },
            KeyValueGeneric x => new[] { x.TValue },
            _ => Members(type)
        };

        IEnumerable<TypeIdentifier> Members(TypeIdentifier type) =>
            getDynamoDbProperties(type.TypeSymbol).Select(x => x.DataMember.TypeIdentifier);

        IEnumerable<string> TrackerNames(IEnumerable<TypeIdentifier> types, string suffix) =>
            WithDependencies(types, TrackedMembers).Select(x => $"{x.UnannotatedName}{suffix}");

        IEnumerable<TypeIdentifier> TrackedMembers(TypeIdentifier type) => IsConvertable(type, convertersByType)
            ? Enumerable.Empty<TypeIdentifier>()
            : Members(type).Where(x => IsUnknown(x, convertersByType));
    }

    public string QualifyWithOriginalType(string typeName) => $"{_originalTypePrefix}{typeName}";

    public string AccessName(DynamoDBMarshallerArguments argument) =>
        argument.AccessName ?? ToAvailableName($"{argument.EntityTypeSymbol.TypeSymbol.Name}Marshaller", _clashingNames.Contains);

    public string ImplementationName(DynamoDBMarshallerArguments argument) => $"___{AccessName(argument)}Implementation___";

    public string TrackerTypeName(TypeIdentifier trackedType, string suffix)
    {
        var (clashingNames, members) = (_clashingNames, GetDynamoDbProperties(trackedType.TypeSymbol));
        var name = $"{trackedType.UnannotatedName}{suffix}";

        return ToAvailableName(
            _sharedTrackerNames.Contains(name) ? $"{trackedType.UnannotatedString.ToUniqueIdentifier()}{suffix}" : name,
            x => clashingNames.Contains(x) || members.Any(y => y.DataMember.Name == x)
        );
    }

    private static string ToAvailableName(string typeName, Func<string, bool> isTaken) =>
        isTaken(typeName) ? ToAvailableName($"Generated{typeName}", isTaken) : typeName;

    private static IEnumerable<TypeIdentifier> WithDependencies(
        IEnumerable<TypeIdentifier> types,
        Func<TypeIdentifier, IEnumerable<TypeIdentifier>> dependencies
    )
    {
        var handledTypes = new HashSet<ITypeSymbol>(SymbolEqualityComparer.Default);

        return types.SelectMany(Walk);

        IEnumerable<TypeIdentifier> Walk(TypeIdentifier type) =>
            handledTypes.Add(type.TypeSymbol)
                ? dependencies(type).SelectMany(Walk).Prepend(type)
                : Enumerable.Empty<TypeIdentifier>();
    }

    private static IEnumerable<ITypeSymbol> BaseTypes(ITypeSymbol type)
    {
        for (var baseType = type.BaseType; baseType is not null; baseType = baseType.BaseType)
            yield return baseType;
    }

    public string? TryInstantiate()
    {
        if (_convertersType.InstanceConstructors.All(x => x.Parameters.Length is 0))
            return $"new {FullName}(new {_converterFullPath}())";

        return null;
    }
    

    public string? TryWriteConversion(ITypeSymbol typeSymbol, string elementParam)
    {
        // Converters comes first so that you your customized converters are always prioritized.
        if (Converters.TryGetValue(typeSymbol, out var match))
            return $"{ParamReference}.{ConvertersProperty}.{match}.Write({elementParam})";

        if (typeSymbol.TypeKind is TypeKind.Enum)
        {
            return _enumStrategy switch
            {
                ConversionStrategy.Number => $"new {Constants.AWSSDKDynamoDBv2.AttributeValue} {{ N = ((int){elementParam}).ToString(global::System.Globalization.CultureInfo.InvariantCulture) }}",
                ConversionStrategy.Name => $"new {Constants.AWSSDKDynamoDBv2.AttributeValue} {{ S = {elementParam}.ToString() }}",
                ConversionStrategy.NameCI => $"new {Constants.AWSSDKDynamoDBv2.AttributeValue} {{ S = {elementParam}.ToString() }}",
                ConversionStrategy.LowerCase => $"new {Constants.AWSSDKDynamoDBv2.AttributeValue} {{ S = {elementParam}.ToString().ToLowerInvariant() }}",
                ConversionStrategy.UpperCase => $"new {Constants.AWSSDKDynamoDBv2.AttributeValue} {{ S = {elementParam}.ToString().ToUpperInvariant() }}",
                _ => throw new ArgumentException($"Could not resolve enum conversion strategy from value '{_enumStrategy}'.")
            };
        }
        
        return null;
    }
    public string? TryReadConversion(TypeIdentifier typeIdentifier, string attributeValueParam)
    {
        // Converters comes first so that you your customized converters are always prioritized.
        if (Converters.TryGetValue(typeIdentifier.TypeSymbol, out var match))
            return $"{ParamReference}.{ConvertersProperty}.{match}.Read({attributeValueParam})";

        if (typeIdentifier.TypeSymbol.TypeKind is TypeKind.Enum)
        {
            return _enumStrategy switch 
            {
                ConversionStrategy.Number => $"(int.TryParse({attributeValueParam}.N, global::System.Globalization.CultureInfo.InvariantCulture, out var e) ? ({typeIdentifier.UnannotatedString}?) e : null)",
                ConversionStrategy.Name => $"(global::System.Enum.TryParse<{typeIdentifier.UnannotatedString}>({attributeValueParam}.S, false, out var e) ? ({typeIdentifier.UnannotatedString}?) e : null)",
                ConversionStrategy.NameCI 
                    or ConversionStrategy.LowerCase 
                    or ConversionStrategy.UpperCase 
                    => $"(global::System.Enum.TryParse<{typeIdentifier.UnannotatedString}>({attributeValueParam}.S, true, out var e) ? ({typeIdentifier.UnannotatedString}?) e : null)",
                _ => throw new ArgumentException($"Could not resolve enum conversion strategy from value '{_enumStrategy}'.")
            };
        }
        
        return null;
    }


    private Dictionary<ISymbol?, string> Converters { get; }

    public IEnumerable<string> ClassDeclaration
    {
        get
        {
            var body = $"public {_typeName} ({_converterFullPath} converters)"
                .CreateScope($"{ConvertersProperty} = converters;")
                .Append($"public {_converterFullPath} {ConvertersProperty} {{ get; }}");

            return $"public sealed class {_typeName}".CreateScope(body);
        }
    }

    public static MarshallerOptions Create(
        INamedTypeSymbol orignalType,
        INamedTypeSymbol converterTypeSymbol,
        int enumStrategy,
        IEnumerable<DynamoDBMarshallerArguments> arguments
    )
    {
        var keyValuePairs = converterTypeSymbol
            .GetMembersToObject()
            .Select(ConverterDataMemberOrNull)
            .Where(x => x.HasValue)
            .Select(x => x!.Value);

        return new MarshallerOptions(orignalType, converterTypeSymbol, keyValuePairs, enumStrategy, arguments);
    }

    private static KeyValuePair<string, ITypeSymbol>? ConverterDataMemberOrNull(ISymbol symbol)
    {
        return symbol switch
        {
            { DeclaredAccessibility: not (Accessibility.Public or Accessibility.Internal) } => null,
            IFieldSymbol x when Predicate(x.Type) => new KeyValuePair<string, ITypeSymbol>(x.Name, ((INamedTypeSymbol)x.Type).TypeArguments[0]),
            IPropertySymbol x when Predicate(x.Type) => new KeyValuePair<string, ITypeSymbol>(x.Name, ((INamedTypeSymbol)x.Type).TypeArguments[0]),
            IFieldSymbol x when x.Type.Interfaces.FirstOrDefault(Predicate) is { } y => new KeyValuePair<string, ITypeSymbol>(x.Name, y.TypeArguments[0]),
            IPropertySymbol x when x.Type.Interfaces.FirstOrDefault(Predicate) is { } y => new KeyValuePair<string, ITypeSymbol>(x.Name, y.TypeArguments[0]),
            _ => null
        };

        static bool Predicate(ITypeSymbol x)
        {
            if (x is not INamedTypeSymbol namedTypeSymbol)
                return false;

            return namedTypeSymbol is
            {
                ContainingNamespace.Name: Constants.DynamoDBGenerator.Namespace.Converters,
                TypeKind: TypeKind.Interface, Name: Constants.DynamoDBGenerator.Converter.ReferenceType or Constants.DynamoDBGenerator.Converter.ValueType,
                TypeParameters.Length: 1,
                ContainingAssembly.Name : Constants.DynamoDBGenerator.AssemblyName
            };
        }
    }
}