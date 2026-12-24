using System.Collections.Immutable;
using Microsoft.CodeAnalysis;

namespace DynamoDBGenerator.SourceGenerator.Extensions;

// Great source:  https://github.com/dotnet/runtime/blob/main/src/tools/illink/src/ILLink.RoslynAnalyzer/CompilationExtensions.cs
public static class CompilationExtensions
{
    public static IEnumerable<INamedTypeSymbol> GetTypeSymbols(this Compilation compilation,
        ImmutableArray<SyntaxNode> classDeclarations)
    {
        return classDeclarations
            .Select(x => compilation.GetSemanticModel(x.SyntaxTree).GetDeclaredSymbol(x))
            .OfType<INamedTypeSymbol>()
            .Distinct<INamedTypeSymbol>(SymbolEqualityComparer.Default);
    }
}