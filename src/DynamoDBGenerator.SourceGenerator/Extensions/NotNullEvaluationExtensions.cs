using DynamoDBGenerator.SourceGenerator.Types;

namespace DynamoDBGenerator.SourceGenerator.Extensions;

public static class NotNullEvaluationExtensions
{
    public static IEnumerable<string> NotNullIfStatement(this TypeIdentifier typeIdentifier, string accessPattern,
        IEnumerable<string> truthy)
    {
        if (typeIdentifier.CanBeNull is false)
            return truthy;

        var ifClause = $"if ({accessPattern} is not null)".CreateScope(truthy);

        return typeIdentifier.IsSupposedToBeNull
            ? ifClause
            : ifClause.Concat("else".CreateScope(typeIdentifier.ReturnNullOrThrow($"nameof({accessPattern})")));
    }
}
