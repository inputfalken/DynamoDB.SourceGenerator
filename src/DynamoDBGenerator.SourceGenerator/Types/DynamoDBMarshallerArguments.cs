using DynamoDBGenerator.SourceGenerator.Extensions;
using Microsoft.CodeAnalysis;

namespace DynamoDBGenerator.SourceGenerator.Types;

public readonly record struct DynamoDBMarshallerArguments
{
    public DynamoDBMarshallerArguments(
        INamedTypeSymbol entityTypeSymbol,
        INamedTypeSymbol? argumentType,
        string? accessName
    )
    {
        EntityTypeSymbol = entityTypeSymbol.WithNullableAnnotation(NullableAnnotation.NotAnnotated).TypeIdentifier();
        ArgumentType = argumentType is null
            ? EntityTypeSymbol
            : argumentType.WithNullableAnnotation(NullableAnnotation.NotAnnotated).TypeIdentifier();
        AccessName = accessName?.Trim().TrimStart('@');
    }

    public TypeIdentifier EntityTypeSymbol { get; }
    public TypeIdentifier ArgumentType { get; }
    /// <summary>
    /// The name set on the attribute, if any.
    /// </summary>
    public string? AccessName { get; }
}