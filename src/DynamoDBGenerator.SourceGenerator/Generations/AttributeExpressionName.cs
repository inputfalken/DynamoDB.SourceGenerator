using DynamoDBGenerator.SourceGenerator.Extensions;
using DynamoDBGenerator.SourceGenerator.Types;
using static DynamoDBGenerator.SourceGenerator.Constants.DynamoDBGenerator.Marshaller;

namespace DynamoDBGenerator.SourceGenerator.Generations;

public static class AttributeExpressionName
{
    private const string ConstructorAttributeName = "nameRef";
    private const string UsedNames = "___usedNames___";
    internal const string Suffix = "Names";
    private const string AccessedName = "global::System.Collections.Generic.KeyValuePair<string, string>";
    private const string AccessedNames = $"global::System.Collections.Generic.IEnumerable<{AccessedName}>";

    internal static IEnumerable<string> CreateClasses(DynamoDBMarshallerArguments[] arguments, MarshallerOptions options) =>
        CodeFactory.Create(arguments.Select(x => x.EntityTypeSymbol), x => options.TrackerTypeName(x, Suffix), x => CreateStruct(x, options));

    private static IEnumerable<string> TypeContent(
        (bool IsUnknown, DynamoDbDataMember DDB)[] dataMembers,
        string structName,
        MarshallerOptions options)
    {
        const string self = "___this___";
        var constructorFieldAssignments = dataMembers
            .Select(x =>
            {
                var ternaryExpressionName =
                    $"{ConstructorAttributeName} is null ? {@$"""{x.DDB.Placeholder}"""}: {@$"$""{{{ConstructorAttributeName}}}.{x.DDB.Placeholder}"""}";
                return x.IsUnknown
                    ? $"{x.DDB.DataMember.NameAsPrivateField} = new (() => new ({ternaryExpressionName}));"
                    : $"{x.DDB.DataMember.NameAsPrivateField} = new (() => {ternaryExpressionName});";
            })
            .Append(
                $@"{self} = new(() => {ConstructorAttributeName} ?? throw new global::System.NotImplementedException(""The whole item can not be used in an expression. Use its members instead.""));");

        foreach (var fieldAssignment in
                 $"public {structName}(string? {ConstructorAttributeName})"
                     .CreateScope(constructorFieldAssignments))
            yield return fieldAssignment;

        foreach (var member in options.TrackerMemberDeclarations(dataMembers, Suffix))
            yield return member;

        yield return $"private readonly global::System.Lazy<string> {self};";

        var yields = dataMembers
            .SelectMany(YieldSelector)
            .DefaultIfEmpty("yield break;");

        foreach (var s in $"internal {AccessedNames} {UsedNames}()".CreateScope(yields))
            yield return s;

        yield return $"{AccessedNames} {AttributeExpressionNameTrackerInterface}.{AttributeExpressionNameTrackerInterfaceAccessedNames}() => global::System.Linq.Enumerable.Distinct({UsedNames}());";

        yield return $"public override string ToString() => {self}.Value;";
    }

    private static IEnumerable<string> YieldSelector((bool IsUnknown, DynamoDbDataMember DDB) x)
    {
        var name = $"yield return new {AccessedName}(\"{x.DDB.Placeholder}\", {x.DDB.AttributeNameLiteral});";

        return $"if ({x.DDB.DataMember.NameAsPrivateField}.IsValueCreated)".CreateScope(x.IsUnknown
            ? $"foreach (var x in this.{x.DDB.DataMember.NameAsIdentifier}.{UsedNames}())".CreateScope("yield return x;").Prepend(name)
            : new[] { name });
    }

    private static CodeFactory CreateStruct(TypeIdentifier typeIdentifier, MarshallerOptions options)
    {
        var dataMembers = options.GetDynamoDbProperties(typeIdentifier.TypeSymbol)
            .Select(x => (IsUnknown: options.IsUnknown(x.DataMember.TypeIdentifier), DDB: x))
            .ToArray();

        var structName = options.TrackerTypeName(typeIdentifier, Suffix);

        var @class =
            $"public readonly struct {structName} : {AttributeExpressionNameTrackerInterface}".CreateScope(
                TypeContent(dataMembers, structName, options));
        return new CodeFactory(@class, dataMembers.Where(x => x.IsUnknown).Select(x => x.DDB.DataMember.TypeIdentifier));
    }

    internal static string RootSignature(TypeIdentifier typeIdentifier, MarshallerOptions options)
    {
        var typeName = options.QualifiedTrackerTypeName(typeIdentifier, Suffix);
        return $"public {typeName} {AttributeExpressionNameTrackerMethodName}() => new {typeName}(null);";
    }
}