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
            // The generated code depends on what a constructor assigns, and Roslyn ignores constants after another field.
            && ConstructorsAndConstants(x).Zip(ConstructorsAndConstants(y), (a, b) => SyntaxFactory.AreEquivalent(a, b, topLevel: false)).All(isSame => isSame));

    private static bool HasDirectiveInInitializer(SyntaxTree tree) => tree.GetRoot()
        .DescendantNodes(x => x.ContainsDirectives)
        .Any(x => x is EqualsValueClauseSyntax { ContainsDirectives: true });

    private static IEnumerable<bool> NullableDirectives(SyntaxTree tree) => tree.GetRoot()
        .DescendantNodes(x => x.ContainsDirectives, descendIntoTrivia: true)
        .OfType<NullableDirectiveTriviaSyntax>()
        .Select(x => x.IsActive);

    private static IEnumerable<SyntaxNode> ConstructorsAndConstants(SyntaxTree tree) => tree.GetRoot()
        .DescendantNodes(x => x is not BlockSyntax)
        .Where(x => x is ConstructorDeclarationSyntax || IsInitializedByPrimaryConstructor(x) || (x is FieldDeclarationSyntax field && field.Modifiers.Any(SyntaxKind.ConstKeyword)));

    private static bool IsInitializedByPrimaryConstructor(SyntaxNode node) =>
        node is PropertyDeclarationSyntax { Initializer: not null } or FieldDeclarationSyntax
        && node.Parent is RecordDeclarationSyntax or TypeDeclarationSyntax { ParameterList: not null };
}
