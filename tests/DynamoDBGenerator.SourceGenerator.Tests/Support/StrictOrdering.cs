using System.Runtime.CompilerServices;

namespace DynamoDBGenerator.SourceGenerator.Tests.Support;

internal static class StrictOrdering
{
    // BeEquivalentTo ignores the order of lists by default.
    [ModuleInitializer]
    internal static void Enable() => AssertionOptions.AssertEquivalencyUsing(x => x.WithStrictOrdering());
}
