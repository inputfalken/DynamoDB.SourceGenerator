using System.Runtime.CompilerServices;
using DynamoDBGenerator.SourceGenerator.Extensions;
using DynamoDBGenerator.SourceGenerator.Types;
using Microsoft.CodeAnalysis;
using static DynamoDBGenerator.SourceGenerator.Constants.DynamoDBGenerator.Marshaller;

namespace DynamoDBGenerator.SourceGenerator.Generations;

public static class AttributeExpressionName
{
    private const string ConstructorAttributeName = "nameRef";
    private const string ConstructorSetName = "set";
    private const string SetFieldName = "___set___";
    private const string Suffix = "Names"; 

    internal static IEnumerable<string> CreateClasses(DynamoDBMarshallerArguments[] arguments,
        Func<ITypeSymbol, DynamoDbDataMember[]> getDynamoDbProperties, MarshallerOptions options)
    {
        // Using _comparer can double classes when there's a None nullable property mixed with a nullable property
        var hashSet = new HashSet<ITypeSymbol>(SymbolEqualityComparer.Default);

        return arguments
            .SelectMany(x =>
                CodeFactory.Create(x.EntityTypeSymbol, y => CreateStruct(y, getDynamoDbProperties, options), hashSet));
    }

    private static IEnumerable<string> TypeContent(
        ITypeSymbol typeSymbol,
        (bool IsUnknown, DynamoDbDataMember DDB)[] dataMembers,
        string structName,
        MarshallerOptions options)
    {
        const string self = "___this___";
        var constructorFieldAssignments = dataMembers
            .Select(x =>
            {
                var ternaryExpressionName =
                    $"{ConstructorAttributeName} is null ? {@$"""#{x.DDB.AttributeName}"""}: {@$"$""{{{ConstructorAttributeName}}}.#{x.DDB.AttributeName}"""}";
                return x.IsUnknown
                    ? $"{x.DDB.DataMember.NameAsPrivateField} = new (() => new ({ternaryExpressionName}, {ConstructorSetName}));"
                    : $"{x.DDB.DataMember.NameAsPrivateField} = new (() => {ternaryExpressionName});";
            })
            .Append($"{SetFieldName} = {ConstructorSetName};")
            .Append(
                $@"{self} = new(() => {ConstructorAttributeName} ?? throw new NotImplementedException(""Root element AttributeExpressionName reference.""));");

        foreach (var fieldAssignment in
                 $"public {structName}(string? {ConstructorAttributeName}, HashSet<KeyValuePair<string, string>> {ConstructorSetName})"
                     .CreateScope(constructorFieldAssignments))
            yield return fieldAssignment;

        foreach (var fieldDeclaration in dataMembers)
        {
            if (fieldDeclaration.IsUnknown)
            {
                var typeName = options.TrackerTypeName(fieldDeclaration.DDB.DataMember.TypeIdentifier, Suffix);
                yield return
                    $"private readonly Lazy<{typeName}> {fieldDeclaration.DDB.DataMember.NameAsPrivateField};";
                yield return
                    $"public {typeName} {fieldDeclaration.DDB.DataMember.NameAsIdentifier} => {fieldDeclaration.DDB.DataMember.NameAsPrivateField}.Value;";
            }
            else
            {
                yield return $"private readonly Lazy<string> {fieldDeclaration.DDB.DataMember.NameAsPrivateField};";
                yield return
                    $"public string {fieldDeclaration.DDB.DataMember.NameAsIdentifier} => {fieldDeclaration.DDB.DataMember.NameAsPrivateField}.Value;";
            }
        }

        yield return $"private readonly Lazy<string> {self};";
        yield return $"private readonly HashSet<KeyValuePair<string, string>> {SetFieldName};";

        var yields = dataMembers
            .SelectMany(YieldSelector)
            .Concat($"if ({self}.IsValueCreated)".CreateScope(@$"yield return new ({self}.Value, ""{typeSymbol.Name}"");"));

        foreach (var s in
                 $"IEnumerable<KeyValuePair<string, string>> {AttributeExpressionNameTrackerInterface}.{AttributeExpressionNameTrackerInterfaceAccessedNames}()"
                     .CreateScope(yields))
            yield return s;

        yield return $"public override string ToString() => {self}.Value;";
    }

    private static IEnumerable<string> YieldSelector(
        (bool IsUnknown, DynamoDbDataMember DDB) x)
    {
        var localVariable = x.DDB.DataMember.NameAsLocalVariable;
        if (x.IsUnknown)
        {
            var scope =
                $@"if (new KeyValuePair<string, string>(""#{x.DDB.AttributeName}"", ""{x.DDB.AttributeName}"") is var {localVariable} && {SetFieldName}.Add({localVariable}))"
                    .CreateScope($"yield return {localVariable};")
                    .Concat(
                        $"foreach (var x in (this.{x.DDB.DataMember.NameAsIdentifier} as {AttributeExpressionNameTrackerInterface}).{AttributeExpressionNameTrackerInterfaceAccessedNames}())"
                            .CreateScope("yield return x;"));
            return $"if ({x.DDB.DataMember.NameAsPrivateField}.IsValueCreated)".CreateScope(scope);
        }

        return
            $@"if ({x.DDB.DataMember.NameAsPrivateField}.IsValueCreated && new KeyValuePair<string, string>(""#{x.DDB.AttributeName}"", ""{x.DDB.AttributeName}"") is var {localVariable} && {SetFieldName}.Add({localVariable}))"
                .CreateScope($"yield return {localVariable};");
    }

    private static CodeFactory CreateStruct(TypeIdentifier typeIdentifier, Func<ITypeSymbol, DynamoDbDataMember[]> fn,
        MarshallerOptions options)
    {
        var dataMembers = fn(typeIdentifier.TypeSymbol)
            .Select(x => (IsUnknown: options.IsUnknown(x.DataMember.TypeIdentifier), DDB: x))
            .ToArray();

        var structName = options.TrackerTypeName(typeIdentifier, Suffix);

        var @class =
            $"public readonly struct {structName} : {AttributeExpressionNameTrackerInterface}".CreateScope(
                TypeContent(typeIdentifier.TypeSymbol, dataMembers, structName, options));
        return new CodeFactory(@class, dataMembers.Where(x => x.IsUnknown).Select(x => x.DDB.DataMember.TypeIdentifier));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string GloballyAccessibleName(TypeIdentifier typeIdentifier, MarshallerOptions options) =>
        options.QualifyWithOriginalType(options.TrackerTypeName(typeIdentifier, Suffix));

    internal static (string method, string typeName) RootSignature(TypeIdentifier typeIdentifier, MarshallerOptions options)
    {
        var typeName = GloballyAccessibleName(typeIdentifier, options);
        return (
            $"public {typeName} {AttributeExpressionNameTrackerMethodName}() => new {typeName}(null, new HashSet<KeyValuePair<string ,string>>());",
            typeName);
    }
}