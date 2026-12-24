using System.Text;
using DynamoDBGenerator.SourceGenerator.Types;
using Microsoft.CodeAnalysis;

namespace DynamoDBGenerator.SourceGenerator.Extensions;

public static class TypeExtensions
{
    public static IEnumerable<string> NamespaceDeclaration(this INamedTypeSymbol type, IEnumerable<string> content)
    {
        return type.ContainingNamespace.IsGlobalNamespace
            ? content
            : $"namespace {type.ContainingNamespace.ToDisplayString()}".CreateScope(content);
    }

    public static string TypeDeclaration(this INamedTypeSymbol type)
    {
        var kind = type switch
        {
            { IsRecord: true, TypeKind: TypeKind.Struct } => "record struct",
            { IsRecord: true } => "record",
            { TypeKind: TypeKind.Struct } => "struct",
            _ => "class"
        };

        return $"public partial {kind} {type.Name.ToEscapedIdentifier()}";
    }

    public static Func<ITypeSymbol, T> CacheFactory<T>(IEqualityComparer<ISymbol> comparer,
        Func<ITypeSymbol, T> selector)
    {
        var cache = new Dictionary<ITypeSymbol, T>(comparer);

        return x => cache.TryGetValue(x, out var value) ? value : cache[x] = selector(x);
    }

    public static TypeIdentifier TypeIdentifier(this ITypeSymbol type)
    {
        var typeIdentifier = SingleGeneric.CreateInstance(type) as TypeIdentifier
                             ?? KeyValueGeneric.CreateInstance(type) as TypeIdentifier
                             ?? new UnknownType(type);

        typeIdentifier.AnnotatedName.ThrowIfTooLong(typeIdentifier);

        return typeIdentifier;
    }

    public static void ThrowIfTooLong(this string name, TypeIdentifier type)
    {
        // CS7013 is given above 1023, and the compiler adds characters for lambdas and iterators.
        if (Encoding.UTF8.GetByteCount(name) > 1013)
            throw new NotSupportedException($"The name of '{type.TypeSymbol.ToDisplayString()}' is too long, use a record or a shorter tuple instead");
    }

    public static CodeFactory ToConversion(this IEnumerable<string> enumerable)
    {
        return new CodeFactory(enumerable);
    }

    public static CodeFactory ToConversion(this IEnumerable<string> enumerable, TypeIdentifier typeIdentifier)
    {
        return new CodeFactory(enumerable, new[] { typeIdentifier });
    }

    /// <summary>
    ///     If generated code can use the symbol. Internal symbols of other assemblies can't be used.
    /// </summary>
    public static bool IsUsable(this ISymbol symbol) => symbol
        is { DeclaredAccessibility: Accessibility.Public }
        or { DeclaredAccessibility: Accessibility.Internal or Accessibility.ProtectedOrInternal, ContainingType.DeclaringSyntaxReferences.IsEmpty: false };

    public static bool IsPublic(this ITypeSymbol type) => type switch
    {
        IArrayTypeSymbol x => IsPublic(x.ElementType),
        INamedTypeSymbol x => x.DeclaredAccessibility is Accessibility.Public
                              && x.TypeArguments.All(IsPublic)
                              && (x.ContainingType is null || IsPublic(x.ContainingType)),
        _ => true
    };

    public static bool IsGeneratorAttribute(this AttributeData attribute, string name) =>
        attribute.AttributeClass is
        {
            ContainingNamespace.Name: Constants.DynamoDBGenerator.Namespace.Attributes,
            ContainingAssembly.Name: Constants.DynamoDBGenerator.AssemblyName
        } attributeClass && attributeClass.Name == name;

    public static DynamoDbDataMember[] GetDynamoDbProperties(this ITypeSymbol symbol)
    {
        const int maxDepth = 10;

        // A generic type whose members nest it in itself expands into new types forever.
        if (Depth(symbol) > maxDepth)
            throw new NotSupportedException($"'{symbol.ToDisplayString()}' is nested too deeply, only {maxDepth} levels of generic types are supported");

        // A special rule when it comes to Tuples.
        // If we remove this we will get duplicated DataMembers when tuples are being used.
        var items = symbol is INamedTypeSymbol { IsTupleType: true } namedTypeSymbol
            ? namedTypeSymbol.TupleElements.Select(tupleElement => DataMember.FromField(tupleElement))
            : symbol
                .GetMembersToObject()
                .Where(x => x.IsStatic is false)
                .Where(x => x.DeclaredAccessibility == Accessibility.Public)
                .Where(x => x.Kind is SymbolKind.Field or SymbolKind.Property)
                .Where(x => x.CanBeReferencedByName)
                // Members come from the most derived type first, which is the one that is accessible.
                .GroupBy(x => x.Name, (_, x) => symbol.TypeKind is TypeKind.Interface
                    ? InterfaceMemberOrNull(symbol, x.ToArray())
                    : x.FirstOrDefault(y => y.IsOverride is false || DynamoDbDataMember.IsIgnored(y) is false))
                .OfType<ISymbol>()
                .Where(x => DynamoDbDataMember.IsIgnored(x) is false)
                .Select(DataMember.FromSymbol);

        return items
            .Select(x => new DynamoDbDataMember(x, DynamoDbDataMember.GetDynamoDbAttributes(x.BaseSymbol)))
            .ToArray();

        static ISymbol? InterfaceMemberOrNull(ITypeSymbol type, ISymbol[] members)
        {
            var member = members[0];

            // An interface only hides members of those it inherits from, and methods can hide or be ambiguous with properties too.
            if (type.GetMembersToObject()
                .Where(x => x.Name == member.Name && x.DeclaredAccessibility is Accessibility.Public or Accessibility.Internal or Accessibility.ProtectedOrInternal)
                .All(x => SymbolEqualityComparer.Default.Equals(x, member) || member.ContainingType.AllInterfaces.Contains(x.ContainingType, SymbolEqualityComparer.Default)))
                return member;

            return members.All(DynamoDbDataMember.IsIgnored)
                ? null
                : throw new NotSupportedException($"'{type.ToDisplayString()}' has several members with the name '{member.Name}', declare the one to use in '{type.Name}' too");
        }

        static int Depth(ITypeSymbol? type) => type switch
        {
            IArrayTypeSymbol array => 1 + Depth(array.ElementType),
            INamedTypeSymbol { IsTupleType: true } tuple => 1 + tuple.TupleElements.Select(x => Depth(x.Type)).DefaultIfEmpty().Max(),
            INamedTypeSymbol named => (named.TypeArguments.IsEmpty ? 0 : 1) + named.TypeArguments.Append(named.ContainingType).Max(Depth),
            _ => 0
        };
    }

    public static IEnumerable<ISymbol> GetMembersToObject(this ITypeSymbol typeSymbol)
    {
        return typeSymbol switch
        {
            // Return ImmutableArray<T> if we can.
            { BaseType.SpecialType: SpecialType.System_Object } => typeSymbol.GetMembers(),
            { TypeKind: TypeKind.Interface } => typeSymbol.AllInterfaces.Prepend(typeSymbol).SelectMany(x => x.GetMembers()),
            _ => Iterator(typeSymbol)
        };

        static IEnumerable<ISymbol> Iterator(ITypeSymbol typeSymbol)
        {
            var namedTypeSymbol = typeSymbol;

            // We know that we must do this at least once.
            do
            {
                foreach (var member in namedTypeSymbol.GetMembers())
                    yield return member;

                namedTypeSymbol = namedTypeSymbol.BaseType;
            } while (namedTypeSymbol is { SpecialType: not SpecialType.System_Object });
        }
    }
}