using System.Collections.Immutable;
using System.Text;
using DynamoDBGenerator.SourceGenerator.Extensions;
using DynamoDBGenerator.SourceGenerator.Types;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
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

        var compilationAndClasses = context.CompilationProvider
            .Combine(updateClassDeclarations.Collect())
            .WithComparer(new DeclarationComparer());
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
        // Roslyn ignores the casing of file names.
        var fileNames = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
        foreach (var typeSymbol in compilation.GetTypeSymbols(classDeclarationSyntax))
        {
            context.CancellationToken.ThrowIfCancellationRequested();

            try
            {
                var (options, args) = CreateArguments(typeSymbol, compilation);
                context.AddSource(
                    FileName(typeSymbol.ToDisplayString().Replace("@", null)),
                    code.Clear().AppendIndentedLines(MarshallerFactory.Create(typeSymbol, args, options)).ToString()
                );
            }
            catch (Exception e)
            {
                context.ReportDiagnostic(Diagnostic.Create(GenerationFailed, LocationOf(typeSymbol), typeSymbol.ToDisplayString(), e is NotSupportedException ? e.Message : e.ToString()));
            }
        }

        string FileName(string typeName) => fileNames.Add(typeName) ? $"{typeName}.g" : FileName($"{typeName}_");

        // Other files can be edited without a new run, and Roslyn throws when an error points to a file that has been replaced.
        Location LocationOf(ISymbol type) =>
            type.Locations.First(x => classDeclarationSyntax.Any(y => y.SyntaxTree == x.SourceTree));
    }

    private static (MarshallerOptions, DynamoDBMarshallerArguments[]) CreateArguments(INamedTypeSymbol type,
        Compilation compilation)
    {
        if (type is not {DeclaredAccessibility: Accessibility.Public, ContainingType: null, IsGenericType: false})
            throw new NotSupportedException("Only public types that are neither nested nor generic are supported");

        var attributes = type.GetAttributes();
        var marshallerOptionNamedArguments = attributes
            .Where(x => x.IsGeneratorAttribute(Constants.DynamoDBGenerator.Attribute.DynamoDbMarshallerOptions))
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

        if (arguments.Select(x => x.ArgumentType.TypeSymbol).OfType<INamedTypeSymbol>().FirstOrDefault(x => x.IsUnboundGenericType) is { } unbound)
            throw new NotSupportedException($"'{unbound.ToDisplayString()}' can not be an argument type, because it has no type arguments");

        if (arguments.SelectMany(x => new[] { x.EntityTypeSymbol.TypeSymbol, x.ArgumentType.TypeSymbol }).Append(converter).FirstOrDefault(x => x.IsPublic() is false) is { } hidden)
            throw new NotSupportedException($"'{hidden.ToDisplayString()}' is not public, which the types of a public marshaller must be");

        var options = MarshallerOptions.Create(type, converter, enumStrategy, arguments, compilation);

        if (arguments.Select(x => x.AccessName).OfType<string>().FirstOrDefault(x => SyntaxFacts.IsValidIdentifier(x) is false) is { } invalidName)
            throw new NotSupportedException($"The AccessName '{invalidName}' is not a valid name in C#");

        if (arguments.Select(x => x.AccessName).OfType<string>().FirstOrDefault(options.IsTaken) is { } takenName)
            throw new NotSupportedException($"The AccessName '{takenName}' is already used in the class, choose another one");

        if (arguments.Select(x => x.EntityTypeSymbol).FirstOrDefault(x => options.IsUnknown(x) is false) is { } entityType)
            throw new NotSupportedException($"'{entityType.TypeSymbol.ToDisplayString()}' can not be an entity type, only types that are stored as an object can");

        if (arguments.GroupBy(options.AccessName).FirstOrDefault(x => x.Count() > 1) is { } shared)
            throw new NotSupportedException($"Several marshallers have the name '{shared.Key}', set an AccessName of their own");

        return (options, arguments);

        static IEnumerable<DynamoDBMarshallerArguments> Arguments(
            ImmutableArray<AttributeData> attributes,
            INamedTypeSymbol type)
        {
            return attributes
                .Where(x => x.IsGeneratorAttribute(Constants.DynamoDBGenerator.Attribute.DynamoDBMarshaller))
                .Select(x => new DynamoDBMarshallerArguments(
                    TypeOrNull<INamedTypeSymbol>(x, EntityType) ?? type,
                    TypeOrNull<ITypeSymbol>(x, ArgumentType),
                    x.NamedArguments.FirstOrDefault(y => y.Key is AccessName).Value.Value?.ToString()
                ));

            static T? TypeOrNull<T>(AttributeData attribute, string argumentName) where T : class, ITypeSymbol => attribute.NamedArguments
                .Where(x => x.Key == argumentName)
                .Select(x => x.Value.Value as T ??
                             throw new NotSupportedException($"Could not determine type conversion from argument '{argumentName}'."))
                .FirstOrDefault();
        }
    }
}