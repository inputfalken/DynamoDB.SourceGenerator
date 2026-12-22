using System.Collections.Concurrent;
using DynamoDBGenerator.SourceGenerator.Types;
using Microsoft.CodeAnalysis;

namespace DynamoDBGenerator.SourceGenerator.Extensions;

public static class TypeExtensions
{
    private static readonly ConcurrentDictionary<ITypeSymbol, TypeIdentifier> TypeIdentifierDictionary =
        new(SymbolEqualityComparer.IncludeNullability);

    public static IEnumerable<string> NamespaceDeclaration(this INamedTypeSymbol type, IEnumerable<string> content)
    {
        return type.ContainingNamespace.IsGlobalNamespace
            ? content
            : $"namespace {type.ContainingNamespace.ToDisplayString()}".CreateScope(content);
    }

    public static string TypeDeclaration(this INamedTypeSymbol type)
    {
        if (type.DeclaredAccessibility is not Accessibility.Public)
            throw new NotImplementedException(
                $"Generate accessibility of '{type.DeclaredAccessibility}' on '{type.ToDisplayParts()}' only '{type.DeclaredAccessibility == Accessibility.Public}' is supported."
            );

        return type switch
        {
            { IsRecord: true, TypeKind: TypeKind.Class, IsSealed: true } =>
                $"public {(type.IsStatic ? "static " : null)}sealed partial record {type.Name}",
            { IsRecord: true, TypeKind: TypeKind.Class, IsSealed: false } =>
                $"public {(type.IsStatic ? "static " : null)}partial record {type.Name}",
            { IsRecord: false, TypeKind: TypeKind.Class, IsSealed: true } =>
                $"public {(type.IsStatic ? "static " : null)}sealed partial class {type.Name}",
            { IsRecord: false, TypeKind: TypeKind.Class, IsSealed: false } =>
                $"public {(type.IsStatic ? "static " : null)}partial class {type.Name}",
            { IsRecord: true, TypeKind: TypeKind.Struct, IsReadOnly: true } =>
                $"public {(type.IsStatic ? "static " : null)}readonly partial record struct {type.Name}",
            { IsRecord: false, TypeKind: TypeKind.Struct, IsReadOnly: true } =>
                $"public {(type.IsStatic ? "static " : null)}readonly partial struct {type.Name}",
            { IsRecord: false, TypeKind: TypeKind.Struct, IsReadOnly: false } =>
                $"public {(type.IsStatic ? "static " : null)}partial struct {type.Name}",
            _ => throw new NotImplementedException("Could not determine whether the type is a struct, class or record.")
        };
    }

    public static Func<ITypeSymbol, T> CacheFactory<T>(IEqualityComparer<ISymbol> comparer,
        Func<ITypeSymbol, T> selector)
    {
        var cache = new Dictionary<ITypeSymbol, T>(comparer);

        return x => cache.TryGetValue(x, out var value) ? value : cache[x] = selector(x);
    }

    public static TypeIdentifier TypeIdentifier(this ITypeSymbol type)
    {
        return TypeIdentifierDictionary.GetOrAdd(type, Create);

        static TypeIdentifier Create(ITypeSymbol typeSymbol)
        {
            if (SingleGeneric.CreateInstance(typeSymbol) is { } singleGeneric)
                return singleGeneric;

            if (KeyValueGeneric.CreateInstance(typeSymbol) is { } keyValueGeneric)
                return keyValueGeneric;

            return new UnknownType(typeSymbol);
        }
    }

    public static CodeFactory ToConversion(this IEnumerable<string> enumerable)
    {
        return new CodeFactory(enumerable);
    }

    public static CodeFactory ToConversion(this IEnumerable<string> enumerable, TypeIdentifier typeIdentifier)
    {
        return new CodeFactory(enumerable, new[] { typeIdentifier });
    }

    public static DynamoDbDataMember[] GetDynamoDbProperties(this ITypeSymbol symbol)
    {
        // A special rule when it comes to Tuples.
        // If we remove this we will get duplicated DataMembers when tuples are being used.
        var items = symbol is INamedTypeSymbol { IsTupleType: true } namedTypeSymbol
            ? namedTypeSymbol.TupleElements.Select(tupleElement => Create(DataMember.FromField(tupleElement)))
                .Where(dynamoDataMember => dynamoDataMember is not null)
                .Select(dynamoDataMember => dynamoDataMember!.Value)
            : symbol
                .GetMembersToObject()
                .Where(x => x.IsStatic is false)
                .Where(x => x.DeclaredAccessibility == Accessibility.Public)
                .Where(x => x.Kind is SymbolKind.Field or SymbolKind.Property)
                .Where(x => x.CanBeReferencedByName)
                .Select(x => x switch
                {
                    IPropertySymbol propertySymbol => Create(DataMember.FromProperty(propertySymbol)),
                    IFieldSymbol fieldSymbol => Create(DataMember.FromField(fieldSymbol)),
                    _ => null
                })
                .Where(x => x is not null)
                .Select(x => x!.Value);

        return items.ToArray();

        static DynamoDbDataMember? Create(DataMember dataMember)
        {
            var attributes = DynamoDbDataMember.GetDynamoDbAttributes(dataMember.BaseSymbol);
            if (DynamoDbDataMember.IsIgnored(attributes))
                return null;

            return new DynamoDbDataMember(dataMember, attributes);
        }
    }

    public static IEnumerable<ISymbol> GetMembersToObject(this ITypeSymbol typeSymbol)
    {
        // Return ImmutableArray<T> if we can.
        return typeSymbol.BaseType is { SpecialType: SpecialType.System_Object }
            ? typeSymbol.GetMembers()
            : Iterator(typeSymbol);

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