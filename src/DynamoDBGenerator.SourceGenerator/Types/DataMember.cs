using DynamoDBGenerator.SourceGenerator.Extensions;
using Microsoft.CodeAnalysis;

namespace DynamoDBGenerator.SourceGenerator.Types;

/// <summary>
///     Either an field or property.
/// </summary>
public readonly struct DataMember
{
    private DataMember(ISymbol symbol, ITypeSymbol type, bool isAssignable)
    {
        Name = symbol.Name;
        BaseSymbol = symbol;
        IsAssignable = isAssignable;
        NameAsIdentifier = Name.ToEscapedIdentifier();
        NameAsPrivateField = Name.ToPrivateFieldFromPascal();
        NameAsLocalVariable = $"{Name.ToCamelCaseFromPascal()}Value";
        TypeIdentifier = type.TypeIdentifier();
    }

    public static DataMember FromField(IFieldSymbol fieldSymbol) =>
        new(fieldSymbol, fieldSymbol.Type, fieldSymbol.IsReadOnly is false);

    public static DataMember FromProperty(IPropertySymbol property) =>
        new(property, property.Type, property.SetMethod?.DeclaredAccessibility is Accessibility.Public);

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
}
