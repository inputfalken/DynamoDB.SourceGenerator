using DynamoDBGenerator.SourceGenerator.Extensions;
using Microsoft.CodeAnalysis;

namespace DynamoDBGenerator.SourceGenerator.Types;

/// <summary>
///     Either an field or property.
/// </summary>
public readonly struct DataMember
{
    private DataMember(ISymbol symbol, ITypeSymbol type, bool isAssignable, IMethodSymbol? getter)
    {
        Name = symbol.Name;
        BaseSymbol = symbol;
        IsAssignable = isAssignable;
        Getter = getter;
        NameAsIdentifier = Name.ToEscapedIdentifier();
        NameAsPrivateField = $"___{Name}";
        NameAsLocalVariable = $"{Name}Value";
        TypeIdentifier = type.TypeIdentifier();
    }

    public static DataMember FromSymbol(ISymbol symbol) =>
        symbol is IPropertySymbol property ? FromProperty(property) : FromField((IFieldSymbol)symbol);

    public static DataMember FromField(IFieldSymbol fieldSymbol) =>
        new(fieldSymbol, fieldSymbol.Type, fieldSymbol.IsReadOnly is false, null);

    public static DataMember FromProperty(IPropertySymbol property)
    {
        return new DataMember(property, property.Type, SetMethod(property)?.DeclaredAccessibility is Accessibility.Public, GetMethod(property));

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
    public IMethodSymbol? Getter { get; }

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
