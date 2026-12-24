using System.Collections.Immutable;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;

namespace DynamoDBGenerator.SourceGenerator;

internal sealed class DeclarationComparer : IEqualityComparer<(Compilation Compilation, ImmutableArray<SyntaxNode> Types)>
{
    public bool Equals((Compilation Compilation, ImmutableArray<SyntaxNode> Types) x, (Compilation Compilation, ImmutableArray<SyntaxNode> Types) y) =>
        x.Types.SequenceEqual(y.Types)
        && x.Compilation.AssemblyName == y.Compilation.AssemblyName
        && x.Compilation.Options.Equals(y.Compilation.Options)
        && x.Compilation.References.SequenceEqual(y.Compilation.References)
        && x.Compilation.SyntaxTrees.Count() == y.Compilation.SyntaxTrees.Count()
        && x.Compilation.SyntaxTrees.Zip(y.Compilation.SyntaxTrees, HasSameDeclarations).All(isSame => isSame);

    public int GetHashCode((Compilation Compilation, ImmutableArray<SyntaxNode> Types) obj) => obj.Types.Length;

    private static bool HasSameDeclarations(SyntaxTree x, SyntaxTree y) =>
        x == y
        || (SyntaxFactory.AreEquivalent(x, y, topLevel: true)
            // Roslyn ignores field initializers, but a directive inside one can change if the next members are nullable.
            && HasDirectiveInInitializer(x) is false
            && HasDirectiveInInitializer(y) is false
            // Roslyn does not compare if a directive is active.
            && NullableDirectives(x).SequenceEqual(NullableDirectives(y))
            // Roslyn does not compare if a property has a field of its own.
            && HasField(x).SequenceEqual(HasField(y))
            // The generated code depends on what a constructor assigns and where records store it, and Roslyn ignores constants after another field.
            && BodiesAndConstants(x).Zip(BodiesAndConstants(y), (a, b) => SyntaxFactory.AreEquivalent(a, b, topLevel: false)).All(isSame => isSame));

    private static bool HasDirectiveInInitializer(SyntaxTree tree) => tree.GetRoot()
        .DescendantNodes(x => x.ContainsDirectives)
        .Any(x => x is EqualsValueClauseSyntax { ContainsDirectives: true });

    private static IEnumerable<bool> NullableDirectives(SyntaxTree tree) => tree.GetRoot()
        .DescendantNodes(x => x.ContainsDirectives, descendIntoTrivia: true)
        .OfType<NullableDirectiveTriviaSyntax>()
        .Select(x => x.IsActive);

    private static IEnumerable<SyntaxNode> BodiesAndConstants(SyntaxTree tree) => tree.GetRoot()
        .DescendantNodes(x => x is not BlockSyntax)
        .Where(x => x is ConstructorDeclarationSyntax || CanStoreParameter(x) || (x is FieldDeclarationSyntax field && field.Modifiers.Any(SyntaxKind.ConstKeyword)));

    private static IEnumerable<bool> HasField(SyntaxTree tree) => tree.GetRoot()
        .DescendantNodes(x => x is not BlockSyntax)
        .OfType<PropertyDeclarationSyntax>()
        .Select(x => x.DescendantNodes().Any(y => y is FieldExpressionSyntax));

    private static bool CanStoreParameter(SyntaxNode node) => node.Parent switch
    {
        RecordDeclarationSyntax => node is PropertyDeclarationSyntax or FieldDeclarationSyntax,
        TypeDeclarationSyntax x when x.ParameterList is not null || x.Modifiers.Any(SyntaxKind.PartialKeyword) => node is PropertyDeclarationSyntax { Initializer: not null } or FieldDeclarationSyntax,
        _ => false
    };
}
