using DynamoDBGenerator.SourceGenerator.Extensions;
using Microsoft.CodeAnalysis;

namespace DynamoDBGenerator.SourceGenerator.Types;

/// <summary>
///     Either an field or property.
/// </summary>
public readonly struct DataMember
{
    private DataMember(in ISymbol symbol, in string fieldName, in ITypeSymbol type, in bool isAssignable, in bool isReadable)
    {
        Name = fieldName;
        BaseSymbol = symbol;
        IsAssignable = isAssignable;
        IsReadable = isReadable;
        NameAsIdentifier = fieldName.ToEscapedIdentifier();
        NameAsPrivateField = $"___{fieldName}";
        NameAsLocalVariable = $"{fieldName}Value";
        TypeIdentifier = type.TypeIdentifier();
    }

    public static DataMember FromSymbol(ISymbol symbol) =>
        symbol is IPropertySymbol property ? FromProperty(property) : FromField((IFieldSymbol)symbol);

    public static DataMember FromField(in IFieldSymbol fieldSymbol)
    {
        ISymbol symbol = fieldSymbol;
        var name = fieldSymbol.Name;
        var type = fieldSymbol.Type;

        return new DataMember(in symbol, in name, in type, fieldSymbol.IsReadOnly is false, true);
    }

    public static DataMember FromProperty(in IPropertySymbol property)
    {
        ISymbol symbol = property;
        var name = property.Name;
        var type = property.Type;

        return new DataMember(in symbol, in name, in type, SetMethod(property)?.DeclaredAccessibility is Accessibility.Public, IsUsable(GetMethod(property)));

        // Other assemblies can only use public getters.
        static bool IsUsable(IMethodSymbol? getter) => getter is { DeclaredAccessibility: Accessibility.Public }
            or { DeclaredAccessibility: Accessibility.Internal or Accessibility.ProtectedOrInternal, ContainingType.DeclaringSyntaxReferences.IsEmpty: false };

        // An override can leave out the getter too.
        static IMethodSymbol? GetMethod(IPropertySymbol property) =>
            property.GetMethod ?? (property.OverriddenProperty is { } overridden ? GetMethod(overridden) : null);

        // An override can leave out the setter and still be assignable.
        static IMethodSymbol? SetMethod(IPropertySymbol property) =>
            property.SetMethod ?? (property.OverriddenProperty is { } overridden ? SetMethod(overridden) : null);
    }

    /// <summary>
    ///     The <see cref="ISymbol" /> which this instance is based on.
    /// </summary>
    public ISymbol BaseSymbol { get; }

    /// <summary>
    ///     The name of the data member.
    /// </summary>
    public string Name { get; }

    public TypeIdentifier TypeIdentifier { get; }
    public string NameAsIdentifier { get; }
    public string NameAsPrivateField { get; }
    public string NameAsLocalVariable { get; }
    public bool IsAssignable { get; }
    public bool IsReadable { get; }

    /// <summary>
    ///     If the value comes from other members instead of being stored.
    /// </summary>
    public bool IsComputed
    {
        get
        {
            var symbol = BaseSymbol;
            return symbol is IPropertySymbol property
                   // Fields of other assemblies are not visible.
                   && property.GetMethod?.GetAttributes().Any(x => x.AttributeClass?.Name is "CompilerGeneratedAttribute") is not true
                   && symbol.ContainingType.GetMembers().OfType<IFieldSymbol>().Any(x => SymbolEqualityComparer.Default.Equals(x.AssociatedSymbol, symbol)) is false;
        }
    }

    public bool IsRequired => BaseSymbol is IPropertySymbol { IsRequired: true } or IFieldSymbol { IsRequired: true };
}
