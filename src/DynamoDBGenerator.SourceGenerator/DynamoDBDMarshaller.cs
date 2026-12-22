using System.Collections.Immutable;
using System.Diagnostics;
using System.Text;
using DynamoDBGenerator.SourceGenerator.Extensions;
using DynamoDBGenerator.SourceGenerator.Types;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using static DynamoDBGenerator.SourceGenerator.Constants.DynamoDBGenerator.Attribute.DynamoDBMarshallerArgument;
using static DynamoDBGenerator.SourceGenerator.Constants.DynamoDBGenerator.Attribute.DynamoDbMarshallerOptionsArgument;

namespace DynamoDBGenerator.SourceGenerator;

[Generator]
// ReSharper disable once InconsistentNaming
public class DynamoDBDMarshaller : IIncrementalGenerator
{
    private static readonly DiagnosticDescriptor GenerationFailed = new(
        "DYNAMODBGEN001",
        "Marshaller could not be generated",
        "Could not generate a marshaller for '{0}': {1}",
        Constants.DynamoDBGenerator.AssemblyName,
        DiagnosticSeverity.Error,
        isEnabledByDefault: true,
        // Otherwise `#pragma warning disable` hides the error.
        customTags: WellKnownDiagnosticTags.NotConfigurable
    );

    public void Initialize(IncrementalGeneratorInitializationContext context)
    {
        var updateClassDeclarations = context.SyntaxProvider
            .ForAttributeWithMetadataName(
                Constants.DynamoDBGenerator.DynamoDBMarshallerFullname,
                (n, _) => n is ClassDeclarationSyntax or RecordDeclarationSyntax or StructDeclarationSyntax,
                (c, _) => c.TargetNode
            );

        var compilationAndClasses = context.CompilationProvider.Combine(updateClassDeclarations.Collect());
        context.RegisterSourceOutput(compilationAndClasses, Execute);
    }

    // https://github.com/dotnet/runtime/blob/4ea93a6be4ea1b084158cf2aed7cac2414f10a2d/src/libraries/System.Text.Json/gen/JsonSourceGenerator.Roslyn4.0.cs
    private static void Execute(SourceProductionContext context,
        (Compilation Left, ImmutableArray<SyntaxNode> Right) tuple)
    {
        var (compilation, classDeclarationSyntax) = tuple;

        if (classDeclarationSyntax.IsDefaultOrEmpty)
            return;

        var code = new StringBuilder();
        foreach (var typeSymbol in compilation.GetTypeSymbols(classDeclarationSyntax))
        {
            try
            {
                var (options, args) = CreateArguments(typeSymbol, compilation);
                context.AddSource(
                    $"{typeSymbol.ToDisplayString().Replace("@", null)}.g",
                    code.Clear().AppendIndentedLines(MarshallerFactory.Create(typeSymbol, args, options)).ToString()
                );
            }
            catch (Exception e)
            {
                context.ReportDiagnostic(Diagnostic.Create(GenerationFailed, typeSymbol.Locations[0], typeSymbol.ToDisplayString(), e is NotSupportedException ? e.Message : e.ToString()));
            }
        }
    }

    private static (MarshallerOptions, DynamoDBMarshallerArguments[]) CreateArguments(INamedTypeSymbol type,
        Compilation compilation)
    {
        if (type is not {DeclaredAccessibility: Accessibility.Public, ContainingType: null, IsGenericType: false})
            throw new NotSupportedException("Only public types that are neither nested nor generic are supported");

        var attributes = type.GetAttributes();
        var marshallerOptionNamedArguments = attributes
            .Where(x => x.AttributeClass is
            {
                Name: Constants.DynamoDBGenerator.Attribute.DynamoDbMarshallerOptions,
                ContainingNamespace.Name: Constants.DynamoDBGenerator.Namespace.Attributes,
                ContainingAssembly.Name: Constants.DynamoDBGenerator.AssemblyName
            })
            .SelectMany(x => x.NamedArguments)
            .ToArray();

        var enumStrategy = marshallerOptionNamedArguments
            .Where(x => x.Key is EnumConversionStrategy)
            .Where(x => x.Value.Kind is TypedConstantKind.Enum)
            .Select(x => x.Value.Value)
            .OfType<int?>()
            .FirstOrDefault(x => x is not null) ?? ConversionStrategy.Number;

        var converter = marshallerOptionNamedArguments
                            .Where(x => x.Key is Converters)
                            .Select(x => x.Value.Value)
                            .OfType<INamedTypeSymbol>()
                            .FirstOrDefault(x => x is not null) ??
                        compilation.GetTypeByMetadataName(Constants.DynamoDBGenerator.DynamoDBConverterFullName);

        if (converter is null)
            throw new ArgumentException("Could not find converter implementation");

        var arguments = Arguments(attributes, type).ToArray();

        return (MarshallerOptions.Create(type, converter, enumStrategy, arguments), arguments);

        static IEnumerable<DynamoDBMarshallerArguments> Arguments(
            ImmutableArray<AttributeData> attributes,
            ISymbol type)
        {
            return attributes
                .Where(attributeData => attributeData.AttributeClass is
                {
                    ContainingNamespace.Name: Constants.DynamoDBGenerator.Namespace.Attributes,
                    Name: Constants.DynamoDBGenerator.Attribute.DynamoDBMarshaller,
                    ContainingAssembly.Name: Constants.DynamoDBGenerator.AssemblyName
                })
                .Select(x =>
                {
                    var entityType = x.NamedArguments
                        .Where(x => x.Key is EntityType)
                        .Cast<KeyValuePair<string, TypedConstant>?>()
                        .FirstOrDefault() is { } entityType1
                        ? entityType1.Value is { Value: INamedTypeSymbol et }
                            ? et
                            : throw new NotSupportedException(
                                $"Could not determine type conversion from argument '{entityType1.Key}'.")
                        : type;

                    if (entityType is not INamedTypeSymbol entityTypeSymbol)
                        throw new ArgumentException("Could not determine type conversion from attribute constructor.");

                    var propertyName = x.NamedArguments.FirstOrDefault(y => y.Key is AccessName).Value;

                    return new DynamoDBMarshallerArguments(
                        entityTypeSymbol,
                        x.NamedArguments
                            .Where(y => y.Key is ArgumentType)
                            .Cast<KeyValuePair<string, TypedConstant>?>()
                            .FirstOrDefault() is { } argumentType
                            ? argumentType.Value is { Value: INamedTypeSymbol namedTypeSymbol }
                                ? namedTypeSymbol
                                : throw new NotSupportedException(
                                    $"Could not determine type conversion from argument '{argumentType.Key}'.")
                            : null,
                        propertyName.Value?.ToString()
                    );
                });
        }
    }
}