using System.Runtime.CompilerServices;
using DynamoDBGenerator.SourceGenerator.Extensions;
using Microsoft.CodeAnalysis;

namespace DynamoDBGenerator.SourceGenerator.Types;

public abstract record TypeIdentifier
{
    private static readonly SymbolDisplayFormat NameFormat = new(
        genericsOptions: SymbolDisplayGenericsOptions.IncludeTypeParameters
    );

    protected TypeIdentifier(ITypeSymbol typeSymbol)
    {
        if (typeSymbol is { IsReferenceType: false, IsValueType: false })
            throw new ArgumentOutOfRangeException(
                $"Could not determine nullability of type '{typeSymbol.ToDisplayString()}'.");

        var isNullableValueType = typeSymbol.OriginalDefinition.SpecialType is SpecialType.System_Nullable_T;
        var displayString = typeSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);

        TypeSymbol = typeSymbol;
        CanBeNull = typeSymbol.IsReferenceType || isNullableValueType;
        IsSupposedToBeNull = isNullableValueType || typeSymbol is { IsReferenceType: true, NullableAnnotation: not NullableAnnotation.NotAnnotated };
        UnannotatedString = isNullableValueType ? displayString.Substring(0, displayString.Length - 1) : displayString;
        AnnotatedString = ToAnnotatedString(typeSymbol);
        UnannotatedName = typeSymbol.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat).ToAlphaNumericMethodName();
        AnnotatedName = ToAnnotatedName(typeSymbol);
    }

    /// <summary>
    /// Represents whether it can even be null.
    /// </summary>
    public bool CanBeNull { get; }
    /// <summary>
    /// Represents whether the type is intended to be nullable
    /// </summary>
    public bool IsSupposedToBeNull { get; }
    public bool IsNumeric =>
        (TypeSymbol is INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable ? nullable.TypeArguments[0] : TypeSymbol).SpecialType
            is SpecialType.System_Int16
            or SpecialType.System_Byte
            or SpecialType.System_Int32
            or SpecialType.System_Int64
            or SpecialType.System_SByte
            or SpecialType.System_UInt16
            or SpecialType.System_UInt32
            or SpecialType.System_UInt64
            or SpecialType.System_Decimal
            or SpecialType.System_Double
            or SpecialType.System_Single;
    public string AnnotatedString { get; }
    public string UnannotatedString { get; }
    /// <summary>
    /// An identifier that is unique per nullability of the type.
    /// </summary>
    public string AnnotatedName { get; }
    /// <summary>
    /// An identifier that is shared between all nullabilities of the type.
    /// </summary>
    public string UnannotatedName { get; }

    public ITypeSymbol TypeSymbol { get; }

    private static string ToAnnotatedString(ITypeSymbol typeSymbol)
    {
        var displayString = typeSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
        // Having `Annotated` and `None` produce append '?' is fine as long as `AnnotatedName` is giving them different names. Otherwise we could create broken signatures due to duplication.
        var suffix = GetAnnotation(typeSymbol) is NullableAnnotation.NotAnnotated ? null : "?";

        return typeSymbol switch
        {
            { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } => displayString,
            IArrayTypeSymbol array => $"{ToAnnotatedString(array.ElementType)}[]{suffix}",
            INamedTypeSymbol { IsTupleType: true, TypeArguments.Length: > 1 } tuple =>
                $"({string.Join(", ", tuple.TupleElements.Select(x => $"{ToAnnotatedString(x.Type)} {x.Name.ToEscapedIdentifier()}"))})",
            INamedTypeSymbol { TypeArguments.Length: > 0 } generic =>
                $"{displayString.Substring(0, displayString.IndexOf('<'))}<{string.Join(", ", generic.TypeArguments.Select(ToAnnotatedString))}>{suffix}",
            _ => $"{displayString}{suffix}"
        };
    }

    private static string ToAnnotatedName(ITypeSymbol typeSymbol)
    {
        var name = typeSymbol switch
        {
            IArrayTypeSymbol array => $"{nameof(Array)}_{ToAnnotatedName(array.ElementType)}",
            INamedTypeSymbol { IsTupleType: true } tuple =>
                string.Join("_", tuple.TupleElements.Select(x => $"{x.Name}_{ToAnnotatedName(x.Type)}")),
            INamedTypeSymbol { OriginalDefinition.SpecialType: not SpecialType.System_Nullable_T, TypeArguments.Length: > 0 } generic =>
                $"{generic.Name}_{string.Join("_", generic.TypeArguments.Select(ToAnnotatedName))}",
            _ => typeSymbol.ToDisplayString(NameFormat).ToAlphaNumericMethodName()
        };

        return GetAnnotation(typeSymbol) switch
        {
            NullableAnnotation.NotAnnotated => $"NN_{name}",
            NullableAnnotation.Annotated => $"N_{name}",
            _ => name
        };
    }

    // An unconstrained `T?` is still annotated when `T` is a value type, although the type is then `T`.
    private static NullableAnnotation GetAnnotation(ITypeSymbol typeSymbol) =>
        typeSymbol is { IsValueType: true, OriginalDefinition.SpecialType: not SpecialType.System_Nullable_T }
            ? NullableAnnotation.NotAnnotated
            : typeSymbol.NullableAnnotation;

    public string ReturnNullOrThrow(string dataMember)
    {
        return IsSupposedToBeNull
            ? "return null;"
            : $"throw {Constants.DynamoDBGenerator.ExceptionHelper.NullExceptionMethod}({dataMember});";
    }

    public ArgumentException UncoveredConversionException([CallerMemberName] string? method = null)
    {
        return new ArgumentException($"The '{GetType().FullName}' with backing type '{TypeSymbol.ToDisplayString()}' has not been covered in method '{method}'.");
    }
}

public sealed record UnknownType(ITypeSymbol TypeSymbol) : TypeIdentifier(TypeSymbol);

public sealed record KeyValueGeneric : TypeIdentifier
{
    public enum SupportedType
    {
        LookUp = 1,
        Dictionary = 2
    }

    private KeyValueGeneric(ITypeSymbol typeSymbol, ITypeSymbol tKey, ITypeSymbol tValue,
        SupportedType supportedType) : base(typeSymbol)
    {
        Type = supportedType;
        TKey = tKey;
        TValue = tValue.TypeIdentifier();
    }

    public SupportedType Type { get; }

    // ReSharper disable once InconsistentNaming
    public ITypeSymbol TKey { get; }

    // ReSharper disable once InconsistentNaming
    public TypeIdentifier TValue { get; }

    public static KeyValueGeneric? CreateInstance(ITypeSymbol typeSymbol)
    {
        if (typeSymbol is not INamedTypeSymbol { TypeArguments.Length: 2 } type)
            return null;

        SupportedType? supported = type switch
        {
            { Name: "ILookup" } => SupportedType.LookUp,
            { Name: "Dictionary" or "IReadOnlyDictionary" or "IDictionary" } => SupportedType.Dictionary,
            _ => null
        };
        return supported is null
            ? null
            : new KeyValueGeneric(typeSymbol, type.TypeArguments[0], type.TypeArguments[1], supported.Value);
    }
}

public sealed record SingleGeneric : TypeIdentifier
{
    public enum SupportedType
    {
        Nullable = 1,
        Set = 2,
        Array = 3,
        ICollection = 4,
        IReadOnlyCollection = 5,
        IEnumerable = 6,
        List = 7
    }

    private SingleGeneric(ITypeSymbol type, ITypeSymbol innerType, SupportedType supportedType) : base(type)
    {
        Type = supportedType;
        T = innerType.TypeIdentifier();
    }

    public SupportedType Type { get; }
    public TypeIdentifier T { get; }

    public static SingleGeneric? CreateInstance(ITypeSymbol typeSymbol)
    {
        if (typeSymbol is IArrayTypeSymbol arrayTypeSymbol)
            return new SingleGeneric(typeSymbol, arrayTypeSymbol.ElementType, SupportedType.Array);

        if (typeSymbol is not INamedTypeSymbol { TypeArguments.Length: 1 } type)
            return null;

        SupportedType? supported = type switch
        {
            { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } => SupportedType.Nullable,
            _ when type.OriginalDefinition.ToDisplayString() == "System.Collections.Generic.List<T>" => SupportedType.List,
            _ when IsOrImplements(x => x.Name is "ISet" or "IReadOnlySet") => SupportedType.Set,
            _ when IsOrImplements(x => x.OriginalDefinition.SpecialType is SpecialType.System_Collections_Generic_ICollection_T) => SupportedType.ICollection,
            _ when IsOrImplements(x => x.OriginalDefinition.SpecialType is SpecialType.System_Collections_Generic_IReadOnlyCollection_T) => SupportedType.IReadOnlyCollection,
            { OriginalDefinition.SpecialType: SpecialType.System_Collections_Generic_IEnumerable_T } => SupportedType.IEnumerable,
            _ => null
        };

        return supported is null ? null : new SingleGeneric(type, type.TypeArguments[0], supported.Value);

        bool IsOrImplements(Func<INamedTypeSymbol, bool> predicate) => predicate(type) || type.AllInterfaces.Any(predicate);
    }
}
