using System.Runtime.CompilerServices;
using DynamoDBGenerator.SourceGenerator.Extensions;
using Microsoft.CodeAnalysis;

namespace DynamoDBGenerator.SourceGenerator.Types;

public abstract record TypeIdentifier
{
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
        TrackerKey = typeSymbol.IsReferenceType ? AnnotatedString.TrimEnd('?') : AnnotatedString;
        UnannotatedName = typeSymbol.ToDisplayString(SymbolDisplayFormat.MinimallyQualifiedFormat).ToAlphaNumericMethodName();
        AnnotatedName = $"_{AnnotatedString.ToUniqueIdentifier()}";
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
    /// Same for a reference type and its nullable form, but not for type arguments that differ in nullability.
    /// </summary>
    public string TrackerKey { get; }
    public string AnnotatedName { get; }
    public string UnannotatedName { get; }

    public ITypeSymbol TypeSymbol { get; }

    private static string ToAnnotatedString(ITypeSymbol typeSymbol)
    {
        var displayString = typeSymbol.ToDisplayString(SymbolDisplayFormat.FullyQualifiedFormat);
        // An unconstrained `T?` is still annotated when `T` is a value type, although the type is then `T`.
        var suffix = typeSymbol is { IsValueType: true } or { NullableAnnotation: NullableAnnotation.NotAnnotated } ? null : "?";

        return typeSymbol switch
        {
            INamedTypeSymbol { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } nullable => $"{ToAnnotatedString(nullable.TypeArguments[0])}?",
            IArrayTypeSymbol array => $"{ToAnnotatedString(array.ElementType)}[]{suffix}",
            INamedTypeSymbol { IsTupleType: true, TypeArguments.Length: > 1 } tuple =>
                $"({string.Join(", ", tuple.TupleElements.Select(x => $"{ToAnnotatedString(x.Type)} {x.Name.ToEscapedIdentifier()}"))})",
            INamedTypeSymbol { ContainingType: { } container } nested =>
                $"{ToAnnotatedString(container.WithNullableAnnotation(NullableAnnotation.NotAnnotated))}.{nested.Name.ToEscapedIdentifier()}{TypeArguments(nested)}{suffix}",
            INamedTypeSymbol { TypeArguments.Length: > 0 } generic =>
                $"{displayString.Substring(0, displayString.IndexOf('<'))}{TypeArguments(generic)}{suffix}",
            _ => $"{displayString}{suffix}"
        };

        // A key is otherwise written as nullable in projects without nullable reference types.
        static string? TypeArguments(INamedTypeSymbol type) =>
            type.TypeArguments.Length > 0 ? $"<{string.Join(", ", type.TypeArguments.Select((x, i) => ToAnnotatedString(i is 0 && x.NullableAnnotation is NullableAnnotation.None && KeyValueGeneric.IsSupported(type) ? x.WithNullableAnnotation(NullableAnnotation.NotAnnotated) : x)))}>" : null;
    }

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

        return SupportedTypeOrNull(type) is { } supported
            ? new KeyValueGeneric(typeSymbol, type.TypeArguments[0], type.TypeArguments[1], supported)
            : null;
    }

    internal static bool IsSupported(INamedTypeSymbol type) => SupportedTypeOrNull(type) is not null;

    private static SupportedType? SupportedTypeOrNull(INamedTypeSymbol type) => type.OriginalDefinition.ToDisplayString() switch
    {
        "System.Linq.ILookup<TKey, TElement>" => SupportedType.LookUp,
        "System.Collections.Generic.Dictionary<TKey, TValue>"
            or "System.Collections.Generic.IReadOnlyDictionary<TKey, TValue>"
            or "System.Collections.Generic.IDictionary<TKey, TValue>" => SupportedType.Dictionary,
        _ => null
    };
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
        if (typeSymbol is IArrayTypeSymbol { Rank: > 1 })
            throw new NotSupportedException($"'{typeSymbol.ToDisplayString()}' is not supported, use a jagged array instead");

        if (typeSymbol is IArrayTypeSymbol arrayTypeSymbol)
            return new SingleGeneric(typeSymbol, arrayTypeSymbol.ElementType, SupportedType.Array);

        if (typeSymbol is not INamedTypeSymbol { TypeArguments.Length: 1 } type)
            return null;

        SupportedType? supported = type switch
        {
            { OriginalDefinition.SpecialType: SpecialType.System_Nullable_T } => SupportedType.Nullable,
            _ when type.OriginalDefinition.ToDisplayString() == "System.Collections.Generic.List<T>" => SupportedType.List,
            _ when IsOrImplements(x => x.OriginalDefinition.ToDisplayString() is "System.Collections.Generic.ISet<T>" or "System.Collections.Generic.IReadOnlySet<T>") => SupportedType.Set,
            _ when IsOrImplements(x => x.OriginalDefinition.SpecialType is SpecialType.System_Collections_Generic_ICollection_T) => SupportedType.ICollection,
            _ when IsOrImplements(x => x.OriginalDefinition.SpecialType is SpecialType.System_Collections_Generic_IReadOnlyCollection_T) => SupportedType.IReadOnlyCollection,
            { OriginalDefinition.SpecialType: SpecialType.System_Collections_Generic_IEnumerable_T } => SupportedType.IEnumerable,
            _ => null
        };

        return supported is null ? null : new SingleGeneric(type, type.TypeArguments[0], supported.Value);

        bool IsOrImplements(Func<INamedTypeSymbol, bool> predicate) => predicate(type) || type.AllInterfaces.Any(predicate);
    }
}
