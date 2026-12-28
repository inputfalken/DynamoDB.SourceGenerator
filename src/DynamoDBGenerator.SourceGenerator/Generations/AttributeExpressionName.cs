using DynamoDBGenerator.SourceGenerator.Extensions;
using DynamoDBGenerator.SourceGenerator.Types;
using static DynamoDBGenerator.SourceGenerator.Constants.DynamoDBGenerator.Marshaller;

namespace DynamoDBGenerator.SourceGenerator.Generations;

public static class AttributeExpressionName
{
    private const string ConstructorAttributeName = "nameRef";
    private const string UsedNames = "___usedNames___";
    private const string Names = "___names___";
    internal const string Suffix = "Names";
    private const string AccessedName = "global::System.Collections.Generic.KeyValuePair<string, string>";
    private const string AccessedNames = $"global::System.Collections.Generic.IEnumerable<{AccessedName}>";

    internal static IEnumerable<string> CreateClasses(DynamoDBMarshallerArguments[] arguments, MarshallerOptions options) =>
        CodeFactory.Create(arguments.Select(x => x.EntityTypeSymbol), x => options.TrackerTypeName(x, Suffix), x => CreateStruct(x, options));

    private static IEnumerable<string> TypeContent(
        (bool IsUnknown, DynamoDbDataMember DDB, string Field)[] dataMembers,
        string structName,
        TypeIdentifier typeIdentifier,
        MarshallerOptions options)
    {
        const string self = "___this___";
        var constructorFieldAssignments = dataMembers
            .Where(x => x.IsUnknown)
            .Select(x => $"{x.Field} = new (() => new ({ExpressionName(ConstructorAttributeName, x.DDB)}));")
            .Append($"{MarshallerOptions.PlaceholdersReference} = new string?[{dataMembers.Length}];")
            .Append($"{self} = {ConstructorAttributeName};");

        foreach (var fieldAssignment in
                 $"public {structName}(string? {ConstructorAttributeName})"
                     .CreateScope(constructorFieldAssignments))
            yield return fieldAssignment;

        foreach (var member in options.TrackerMemberDeclarations(dataMembers, Suffix, x => ExpressionName(self, x)))
            yield return member;

        yield return $"private readonly string? {self};";

        if (dataMembers.Any(x => x.IsUnknown))
        {
            foreach (var s in $"internal {AccessedNames} {UsedNames}()".CreateScope(dataMembers.SelectMany(YieldSelector)))
                yield return s;

            yield return $"{AccessedNames} {AttributeExpressionNameTrackerInterface}.{AttributeExpressionNameTrackerInterfaceAccessedNames}() => new {Constants.DynamoDBGenerator.DistinctNamesTypeName}({UsedNames}());";
        }
        else
        {
            yield return $"private static readonly {AccessedName}[] {Names} = {{ {string.Join(", ", dataMembers.Select(x => $"new (\"{x.DDB.Placeholder}\", {x.DDB.AttributeNameLiteral})"))} }};";
            yield return $"internal {AccessedNames} {UsedNames}() => {Constants.DynamoDBGenerator.AttributeValueUtilityFactory.UsedNames}({MarshallerOptions.PlaceholdersReference}, {Names});";
            yield return $"{AccessedNames} {AttributeExpressionNameTrackerInterface}.{AttributeExpressionNameTrackerInterfaceAccessedNames}() => {UsedNames}();";
        }

        // Not GetKeySchemas, because it throws for invalid keys and those of nested types have no effect.
        var partitionKey = KeyOrNull(Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBHashKey);
        var rangeKey = KeyOrNull(Constants.AWSSDKDynamoDBv2.Attribute.DynamoDBRangeKey) ?? "null";
        var noPartitionKey = $"throw {Constants.DynamoDBGenerator.ExceptionHelper.NoPartitionKeyExceptionMethod}(\"{typeIdentifier.TypeSymbol}\")";
        yield return $"string {AttributeExpressionNameTrackerInterface}.{AttributeExpressionNameTrackerInterfacePartitionKey} => {partitionKey ?? noPartitionKey};";
        yield return $"string? {AttributeExpressionNameTrackerInterface}.{AttributeExpressionNameTrackerInterfaceRangeKey} => {(partitionKey is null ? noPartitionKey : rangeKey)};";

        yield return $@"public override string ToString() => {self} ?? throw new global::System.NotSupportedException(""The whole item cannot be used in an expression. Use its members instead."");";

        string? KeyOrNull(string attribute) =>
            dataMembers.FirstOrDefault(x => x.IsUnknown is false && x.DDB.HasAttribute(attribute)).DDB?.DataMember.NameAsIdentifier;
    }

    private static string ExpressionName(string parent, DynamoDbDataMember dataMember) =>
        $@"{parent} is null ? ""{dataMember.Placeholder}"" : $""{{{parent}}}.{dataMember.Placeholder}""";

    private static IEnumerable<string> YieldSelector((bool IsUnknown, DynamoDbDataMember DDB, string Field) x)
    {
        var name = $"yield return new {AccessedName}(\"{x.DDB.Placeholder}\", {x.DDB.AttributeNameLiteral});";

        return $"if ({MarshallerOptions.IsUsed(x)})".CreateScope(x.IsUnknown
            ? $"foreach (var x in this.{x.DDB.DataMember.NameAsIdentifier}.{UsedNames}())".CreateScope("yield return x;").Prepend(name)
            : new[] { name });
    }

    private static CodeFactory CreateStruct(TypeIdentifier typeIdentifier, MarshallerOptions options)
    {
        var dataMembers = options.TrackerMembers(typeIdentifier);

        var structName = options.TrackerTypeName(typeIdentifier, Suffix);

        var @class =
            $"public readonly struct {structName} : {AttributeExpressionNameTrackerInterface}".CreateScope(
                TypeContent(dataMembers, structName, typeIdentifier, options));
        return new CodeFactory(@class, dataMembers.Where(x => x.IsUnknown).Select(x => x.DDB.DataMember.TypeIdentifier));
    }

    internal static string RootSignature(TypeIdentifier typeIdentifier, MarshallerOptions options)
    {
        var typeName = options.QualifiedTrackerTypeName(typeIdentifier, Suffix);
        return $"public {typeName} {AttributeExpressionNameTrackerMethodName}() => new {typeName}(null);";
    }
}