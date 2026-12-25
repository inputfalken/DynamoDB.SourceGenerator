using DynamoDBGenerator.SourceGenerator.Extensions;
using DynamoDBGenerator.SourceGenerator.Generations;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using static DynamoDBGenerator.SourceGenerator.Constants.DynamoDBGenerator.Attribute.DynamoDbMarshallerOptionsArgument;

namespace DynamoDBGenerator.SourceGenerator.Types;

public sealed class MarshallerOptions
{
    private readonly INamedTypeSymbol _convertersType;
    private readonly int _enumStrategy;
    private readonly Compilation _compilation;
    // TODO name needs to take namespace etc into account in order to make it accessible from the outside.
    private const string DefaultTypeName = "MarshallerOptions";
    public const string FieldReference = "___options___";
    public const string ParamReference = "options";
    public const string PlaceholdersReference = "___placeholders___";
    private const string ConvertersProperty = "Converters";
    private readonly string _converterFullPath;
    private readonly string _typeName;
    private readonly string _originalTypePrefix;
    private readonly HashSet<string> _clashingNames;
    private readonly HashSet<string> _clashingAccessNames;
    private readonly HashSet<string> _sharedTrackerNames;
    public Func<ITypeSymbol, DynamoDbDataMember[]> GetDynamoDbProperties { get; }
    public string FullName { get; }
    public string FieldDeclaration { get; }
    public IReadOnlyList<string> SuppressedDiagnosticIds { get; }

    public string NamespacePrefix { get; }
    public bool IsUnknown(TypeIdentifier typeIdentifier) => typeIdentifier is UnknownType && IsConvertable(typeIdentifier) is false;
    public bool IsConvertable(TypeIdentifier typeIdentifier) =>
        typeIdentifier.TypeSymbol.TypeKind is TypeKind.Enum || Converters.ContainsKey(typeIdentifier.TypeSymbol);

    /// <summary>
    ///     If the type is stored as a string, number or binary value, which are the only types that DynamoDB allows for keys.
    /// </summary>
    public bool CanBeKey(TypeIdentifier typeIdentifier)
    {
        var type = typeIdentifier is SingleGeneric { Type: SingleGeneric.SupportedType.Nullable } nullable ? nullable.T : typeIdentifier;

        return IsConvertable(type)
               && (type.TypeSymbol.SpecialType is not SpecialType.System_Boolean || _convertersType.ToDisplayString() is not Constants.DynamoDBGenerator.DynamoDBConverterFullName);
    }

    private MarshallerOptions(
        INamedTypeSymbol originalType,
        INamedTypeSymbol convertersType,
        IEnumerable<(string Name, string? Interface, ITypeSymbol Type, bool IsUsable)> converters,
        int enumStrategy,
        IEnumerable<DynamoDBMarshallerArguments> arguments,
        Compilation compilation
    )
    {
        _compilation = compilation;
        Converters = converters
            .GroupBy(x => x.Type, SymbolEqualityComparer.Default)
            .ToDictionary(
                x => x.Key,
                x => x.Count() is 1 ? (x.First().Name.ToEscapedIdentifier(), x.First().Interface, x.First().IsUsable) : throw new NotSupportedException($"'{x.Key}' has several converters: {string.Join(", ", x.Select(y => y.Name))}. Keep only one. To replace a default converter, assign its property in the constructor instead of adding another converter."),
                SymbolEqualityComparer.Default
            );
        var properties = new Dictionary<ITypeSymbol, DynamoDbDataMember[]>(SymbolEqualityComparer.IncludeNullability);
        GetDynamoDbProperties = x => properties.TryGetValue(x, out var members) ? members : properties[x] = x.GetDynamoDbProperties();
        var marshalledTypes = WithDependencies(arguments.SelectMany(x => new[] { x.EntityTypeSymbol, x.ArgumentType }), Dependencies, SymbolEqualityComparer.Default)
            .ToArray();
        SuppressedDiagnosticIds = marshalledTypes
            .Where(IsUnknown)
            .SelectMany(x => x.TypeSymbol.GetMembersToObject())
            .Concat(marshalledTypes.Select(x => x.TypeSymbol).Append(originalType).Append(convertersType).SelectMany(WithContainingTypes))
            .SelectMany(x => x.GetAttributes())
            .SelectMany(x => x.AttributeClass switch
            {
                { Name: nameof(ObsoleteAttribute), ContainingNamespace.Name: nameof(System) } => x.NamedArguments.Where(y => y.Key is "DiagnosticId").Select(y => y.Value.Value),
                { Name: "ExperimentalAttribute", ContainingNamespace.Name: "CodeAnalysis" } => x.ConstructorArguments.Select(y => y.Value),
                _ => Enumerable.Empty<object?>()
            })
            .OfType<string>()
            .Where(SyntaxFacts.IsValidIdentifier)
            .Distinct()
            .ToArray();
        var isMarshalled = marshalledTypes
            .Any(x => BaseTypes(x.TypeSymbol).Prepend(x.TypeSymbol).Contains(originalType, SymbolEqualityComparer.Default));
        var marshalledMembers = isMarshalled
            ? GetDynamoDbProperties(originalType)
            : Array.Empty<DynamoDbDataMember>();
        _clashingNames = ClashingNames(originalType.GetMembers());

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
        _typeName = ToAvailableName(DefaultTypeName, _clashingNames.Contains);
        FullName = $"{_originalTypePrefix}{_typeName}";
        NamespacePrefix = originalType.ContainingNamespace.IsGlobalNamespace
            ? "global::"
            : $"{originalType.ContainingNamespace.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat)}.";
        FieldDeclaration = $"private readonly {FullName} {FieldReference};";
        // Without an instance the marshaller is a method, so the type can have overloads of it.
        var isMethod = TryInstantiate() is null;
        var accessNameMembers = originalType.GetMembers().Where(x => isMethod is false || x is not IMethodSymbol).ToArray();
        _clashingAccessNames = ClashingNames(accessNameMembers);
        IsTaken = x => x == originalType.Name || accessNameMembers.Any(y => y.Name == x) || marshalledMembers.Any(y => y.DataMember.Name == x);

        HashSet<string> ClashingNames(IEnumerable<ISymbol> typeMembers) => new(
            typeMembers.Select(x => x.Name)
                .Append(originalType.Name)
                .Concat(marshalledMembers.Select(x => x.DataMember.Name))
                .Concat(arguments.Select(x => x.AccessName).OfType<string>())
        );

        IEnumerable<TypeIdentifier> Dependencies(TypeIdentifier type) => type switch
        {
            _ when IsConvertable(type) => Enumerable.Empty<TypeIdentifier>(),
            SingleGeneric x => new[] { x.T },
            KeyValueGeneric x => new[] { x.TValue },
            _ => Members(type)
        };

        IEnumerable<TypeIdentifier> Members(TypeIdentifier type) =>
            GetDynamoDbProperties(type.TypeSymbol).Select(x => x.DataMember.TypeIdentifier);

        IEnumerable<string> TrackerNames(IEnumerable<TypeIdentifier> types, string suffix) =>
            WithDependencies(types, TrackedMembers, SymbolEqualityComparer.IncludeNullability)
                .GroupBy(x => (x.TrackerKey, x.UnannotatedName), (x, _) => $"{x.UnannotatedName}{suffix}");

        IEnumerable<TypeIdentifier> TrackedMembers(TypeIdentifier type) => IsUnknown(type)
            ? Members(type).Where(IsUnknown)
            : Enumerable.Empty<TypeIdentifier>();
    }

    public string QualifiedTrackerTypeName(TypeIdentifier trackedType, string suffix) => $"{_originalTypePrefix}{TrackerTypeName(trackedType, suffix)}";

    public string AccessName(DynamoDBMarshallerArguments argument) =>
        argument.AccessName ?? ToAvailableName($"{argument.EntityTypeSymbol.TypeSymbol.Name}Marshaller", _clashingAccessNames.Contains);

    public string ImplementationName(DynamoDBMarshallerArguments argument) => $"___{AccessName(argument)}Implementation___";

    public string TrackerTypeName(TypeIdentifier trackedType, string suffix)
    {
        var members = GetDynamoDbProperties(trackedType.TypeSymbol);
        var name = $"{trackedType.UnannotatedName}{suffix}";

        return ToAvailableName(
            _sharedTrackerNames.Contains(name) ? $"{trackedType.TrackerKey.ToUniqueIdentifier()}{suffix}" : name,
            x => _clashingNames.Contains(x) || members.Any(y => y.DataMember.Name == x)
        );
    }

    public (bool IsUnknown, DynamoDbDataMember DDB, string Field)[] TrackerMembers(TypeIdentifier typeIdentifier) =>
        GetDynamoDbProperties(typeIdentifier.TypeSymbol)
            .Select((x, i) => IsUnknown(x.DataMember.TypeIdentifier) ? (true, x, x.DataMember.NameAsPrivateField) : (false, x, $"{PlaceholdersReference}[{i}]"))
            .ToArray();

    public static string IsUsed((bool IsUnknown, DynamoDbDataMember DDB, string Field) x) =>
        x.IsUnknown ? $"{x.Field}.IsValueCreated" : $"{x.Field} is not null";

    public IEnumerable<string> TrackerMemberDeclarations(IEnumerable<(bool IsUnknown, DynamoDbDataMember DDB, string Field)> dataMembers, string suffix, Func<DynamoDbDataMember, string> createValue)
    {
        foreach (var x in dataMembers)
        {
            if (x.DDB.DataMember.Name is nameof(ToString))
                throw new NotSupportedException($"A member cannot have the name '{nameof(ToString)}', rename it and set the attribute name with [DynamoDBProperty]");

            if (x.IsUnknown)
            {
                var typeName = TrackerTypeName(x.DDB.DataMember.TypeIdentifier, suffix);
                yield return $"private readonly global::System.Lazy<{typeName}> {x.Field};";
                yield return $"public {typeName} {x.DDB.DataMember.NameAsIdentifier} => {x.Field}.Value;";
            }
            else
            {
                yield return $"public string {x.DDB.DataMember.NameAsIdentifier} => {x.Field} ??= {createValue(x.DDB)};";
            }
        }

        yield return $"private readonly string?[] {PlaceholdersReference};";
    }

    private static string ToAvailableName(string typeName, Func<string, bool> isTaken) =>
        isTaken(typeName) ? ToAvailableName($"Generated{typeName}", isTaken) : typeName;

    private static IEnumerable<TypeIdentifier> WithDependencies(
        IEnumerable<TypeIdentifier> types,
        Func<TypeIdentifier, IEnumerable<TypeIdentifier>> dependencies,
        SymbolEqualityComparer comparer
    )
    {
        var handledTypes = new HashSet<ITypeSymbol>(comparer);

        return types.SelectMany(Walk);

        IEnumerable<TypeIdentifier> Walk(TypeIdentifier type) =>
            handledTypes.Add(type.TypeSymbol)
                ? dependencies(type).SelectMany(Walk).Prepend(type)
                : Enumerable.Empty<TypeIdentifier>();
    }

    public bool LosesValue(ITypeSymbol type)
    {
        if (type.TypeKind is TypeKind.Dynamic)
            return true;

        var isReadBack = GetDynamoDbProperties(type).Any(x => x.DataMember.IsAssignable) || UnMarshaller.TryGetMatchedConstructorArguments(type).Any();

        if (IsCollection(type) && (isReadBack is false || BaseTypes(type).Any(x => IsFrameworkType(x) && IsCollection(x))))
            return true;

        return IsFrameworkType(type)
               && type is not (INamedTypeSymbol { IsTupleType: true } or { Name: "Tuple" or "KeyValuePair" })
               && (type.IsReferenceType || isReadBack is false);

        static bool IsCollection(ITypeSymbol type) => type.AllInterfaces.Any(x => x.SpecialType is SpecialType.System_Collections_IEnumerable);

        static bool IsFrameworkType(ITypeSymbol type) =>
            type.DeclaringSyntaxReferences.IsEmpty && type.ContainingNamespace?.ToDisplayString() is { } name && (name is "System" || name.StartsWith("System.", StringComparison.Ordinal));
    }

    private static IEnumerable<ITypeSymbol> BaseTypes(ITypeSymbol type)
    {
        for (var baseType = type.BaseType; baseType is not null; baseType = baseType.BaseType)
            yield return baseType;
    }

    private static IEnumerable<ISymbol> WithContainingTypes(ITypeSymbol type)
    {
        for (var containing = type; containing is not null; containing = containing.ContainingType)
            yield return containing;
    }

    public Func<string, bool> IsTaken { get; }

    public bool IsImplicit(ITypeSymbol source, ITypeSymbol destination) => _compilation.ClassifyCommonConversion(source, destination).IsImplicit;

    // An IDE references other projects by their source, which this compilation has no semantic model for.
    public IMethodSymbol? CalledMethodOrNull(SyntaxNode call) => _compilation.ContainsSyntaxTree(call.SyntaxTree)
        ? _compilation.GetSemanticModel(call.SyntaxTree).GetSymbolInfo(call).Symbol as IMethodSymbol
        : null;

    public bool IsAccessible(ISymbol symbol) => _compilation.IsSymbolAccessibleWithin(symbol, _compilation.Assembly);

    public bool IsReadable(DataMember dataMember) => IsReadable(dataMember, _compilation);

    private static bool IsReadable(DataMember dataMember, Compilation compilation) =>
        dataMember.BaseSymbol is IFieldSymbol || (dataMember.Getter is { } getter && compilation.IsSymbolAccessibleWithin(getter, compilation.Assembly));

    public string? TryInstantiate()
    {
        if (_convertersType.IsAbstract is false && _convertersType.InstanceConstructors.All(x => x.Parameters.Length is 0 && IsAccessible(x) && SetsRequiredMembers(x)))
            return $"new {FullName}(new {_converterFullPath}())";

        return null;

        static bool SetsRequiredMembers(IMethodSymbol constructor) =>
            constructor.ContainingType.GetMembersToObject().Any(x => x is IPropertySymbol { IsRequired: true } or IFieldSymbol { IsRequired: true }) is false
            || constructor.GetAttributes().Any(x => x.AttributeClass?.Name is "SetsRequiredMembersAttribute");
    }
    

    private static string? EnumNumberType(ITypeSymbol enumType) => (enumType as INamedTypeSymbol)?.EnumUnderlyingType?.ToDisplayString();

    private static string ReadEnumNumber(TypeIdentifier enumType, string number)
    {
        // Earlier versions saved large `uint` values as negative numbers.
        var fallback = enumType.TypeSymbol is INamedTypeSymbol { EnumUnderlyingType.SpecialType: SpecialType.System_UInt32 }
            ? $"{TryParse("int", "negative")} ? unchecked(({enumType.UnannotatedString}?) negative) : null"
            : "null";

        return $"({TryParse(EnumNumberType(enumType.TypeSymbol), "e")} ? ({enumType.UnannotatedString}?) e : {fallback})";

        string TryParse(string? type, string result) => $"{type}.TryParse({number}, global::System.Globalization.CultureInfo.InvariantCulture, out var {result})";
    }

    private string? ConverterOrNull(TypeIdentifier type)
    {
        if (Converters.TryGetValue(type.TypeSymbol, out var converter) is false)
            return null;

        if (converter.IsUsable is false)
            throw new NotSupportedException($"The converter '{converter.Name}' cannot be used, because it is static or has no getter that can be used");

        var reference = $"{ParamReference}.{ConvertersProperty}.{converter.Name}";
        return converter.Interface is null ? reference : $"(({converter.Interface}<{type.AnnotatedString.TrimEnd('?')}>){reference})";
    }

    public string? TryWriteConversion(TypeIdentifier typeIdentifier, string elementParam, string dataMember)
    {
        var typeSymbol = typeIdentifier.TypeSymbol;
        // Converters comes first so that you your customized converters are always prioritized.
        if (ConverterOrNull(typeIdentifier) is { } converter)
            // The default converters of these have values that can't be stored, and the error needs the name of the member.
            return typeSymbol.SpecialType is SpecialType.System_Char or SpecialType.System_Double or SpecialType.System_Single
                ? $"{Constants.DynamoDBGenerator.AttributeValueUtilityFactory.Write}({converter}, {elementParam}, {dataMember})"
                : $"{converter}.Write({elementParam})";

        if (typeSymbol.TypeKind is TypeKind.Enum)
        {
            var assignment = _enumStrategy switch
            {
                ConversionStrategy.Number => $"N = (({EnumNumberType(typeSymbol)}){elementParam}).ToString(global::System.Globalization.CultureInfo.InvariantCulture)",
                ConversionStrategy.Name or ConversionStrategy.NameCI => $"S = {elementParam}.ToString()",
                ConversionStrategy.LowerCase => $"S = {elementParam}.ToString().ToLowerInvariant()",
                ConversionStrategy.UpperCase => $"S = {elementParam}.ToString().ToUpperInvariant()",
                _ => throw new NotSupportedException($"'{_enumStrategy}' is not a value of EnumConversion")
            };

            return $"new {Constants.AWSSDKDynamoDBv2.AttributeValue} {{ {assignment} }}";
        }
        
        return null;
    }
    public string? TryReadConversion(TypeIdentifier typeIdentifier, string attributeValueParam)
    {
        // Converters comes first so that you your customized converters are always prioritized.
        if (ConverterOrNull(typeIdentifier) is { } converter)
            return $"{converter}.Read({attributeValueParam})";

        if (typeIdentifier.TypeSymbol.TypeKind is TypeKind.Enum)
        {
            return _enumStrategy switch 
            {
                ConversionStrategy.Number => ReadEnumNumber(typeIdentifier, $"{attributeValueParam}.N"),
                ConversionStrategy.Name => $"(global::System.Enum.TryParse<{typeIdentifier.UnannotatedString}>({attributeValueParam}.S, false, out var e) ? ({typeIdentifier.UnannotatedString}?) e : null)",
                ConversionStrategy.NameCI 
                    or ConversionStrategy.LowerCase 
                    or ConversionStrategy.UpperCase 
                    => $"(global::System.Enum.TryParse<{typeIdentifier.UnannotatedString}>({attributeValueParam}.S, true, out var e) ? ({typeIdentifier.UnannotatedString}?) e : null)",
                _ => throw new NotSupportedException($"'{_enumStrategy}' is not a value of EnumConversion")
            };
        }
        
        return null;
    }


    private Dictionary<ISymbol?, (string Name, string? Interface, bool IsUsable)> Converters { get; }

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
        IEnumerable<DynamoDBMarshallerArguments> arguments,
        Compilation compilation
    )
    {
        var keyValuePairs = converterTypeSymbol
            .GetMembersToObject()
            .Select(x => ConverterDataMemberOrNull(x, compilation))
            .OfType<(string Name, string? Interface, ITypeSymbol Type, bool IsUsable)>()
            .GroupBy(x => x.Name, (_, x) => x.First());

        return new MarshallerOptions(orignalType, converterTypeSymbol, keyValuePairs, enumStrategy, arguments, compilation);
    }

    private static (string Name, string? Interface, ITypeSymbol Type, bool IsUsable)? ConverterDataMemberOrNull(ISymbol symbol, Compilation compilation)
    {
        return symbol switch
        {
            _ when compilation.IsSymbolAccessibleWithin(symbol, compilation.Assembly) is false => null,
            IFieldSymbol x => FromType(x.Type),
            IPropertySymbol x => FromType(x.Type),
            _ => null
        };

        (string, string?, ITypeSymbol, bool)? FromType(ITypeSymbol type)
        {
            if (type.Interfaces.Concat(type.AllInterfaces).Prepend(type).FirstOrDefault(Predicate) is not INamedTypeSymbol converter)
                return null;

            // A converter can inherit from one for another type.
            var addedByClass = BaseTypes(type).Prepend(type)
                .Select(x => x.AllInterfaces.Where(Predicate).Except(x.BaseType?.AllInterfaces ?? Enumerable.Empty<ISymbol>(), SymbolEqualityComparer.Default).Count())
                .FirstOrDefault(x => x > 0);

            if (addedByClass > 1)
                throw new NotSupportedException($"The converter '{type.ToDisplayString()}' handles several types, use one converter for each");

            // Members of the type can hide those that implement the interface.
            var isHidden = converter.GetMembers().Any(x => type.FindImplementationForInterfaceMember(x) is IMethodSymbol method
                && (method.MethodKind is MethodKind.ExplicitInterfaceImplementation || SymbolEqualityComparer.Default.Equals(method.ContainingType, type) is false));

            return (symbol.Name, isHidden ? $"global::{converter.ContainingNamespace.ToDisplayString()}.{converter.Name}" : null, converter.TypeArguments[0], symbol.IsStatic is false && IsReadable(DataMember.FromSymbol(symbol), compilation));
        }

        static bool Predicate(ITypeSymbol x) => x is INamedTypeSymbol
        {
            ContainingNamespace.Name: Constants.DynamoDBGenerator.Namespace.Converters,
            TypeKind: TypeKind.Interface, Name: Constants.DynamoDBGenerator.Converter.ReferenceType or Constants.DynamoDBGenerator.Converter.ValueType,
            ContainingAssembly.Name: Constants.DynamoDBGenerator.AssemblyName
        };
    }
}