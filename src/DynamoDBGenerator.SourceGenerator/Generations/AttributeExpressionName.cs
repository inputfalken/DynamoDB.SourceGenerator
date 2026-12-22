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

    private static readonly Func<ITypeSymbol, string> DefaultTypeName = TypeExtensions.SuffixedTypeSymbolNameFactory(Suffix, SymbolEqualityComparer.Default);

    private static string TypeName(ITypeSymbol typeSymbol, MarshallerOptions options) =>
        options.TrackerTypeName(typeSymbol, DefaultTypeName(typeSymbol));

    internal static IEnumerable<string> CreateClasses(DynamoDBMarshallerArguments[] arguments,
        Func<ITypeSymbol, DynamoDbDataMember[]> getDynamoDbProperties, MarshallerOptions options)
    {
        // Using _comparer can double classes when there's a None nullable property mixed with a nullable property
        var hashSet = new HashSet<TypeIdentifier>(TypeIdentifier.Default);

        return arguments
            .SelectMany(x =>
                CodeFactory.Create(x.EntityTypeSymbol, y => CreateStruct(y, getDynamoDbProperties, options), hashSet));
    }

    private static IEnumerable<string> TypeContent(
        ITypeSymbol typeSymbol,
        (bool IsUnknown, DynamoDbDataMember DDB, string DbRef, string AttributeReference, string AttributeInterfaceName)[] dataMembers,
        string structName)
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
                yield return
                    $"private readonly Lazy<{fieldDeclaration.AttributeReference}> {fieldDeclaration.DDB.DataMember.NameAsPrivateField};";
                yield return
                    $"public {fieldDeclaration.AttributeReference} {fieldDeclaration.DDB.DataMember.NameAsIdentifier} => {fieldDeclaration.DDB.DataMember.NameAsPrivateField}.Value;";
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
        (bool IsUnknown, DynamoDbDataMember DDB, string DbRef, string AttributeReference, string AttributeInterfaceName)
            x)
    {
        var localVariable = x.DDB.DataMember.NameAsLocalVariable;
        if (x.IsUnknown)
        {
            var scope =
                $@"if (new KeyValuePair<string, string>(""{x.DbRef}"", ""{x.DDB.AttributeName}"") is var {localVariable} && {SetFieldName}.Add({localVariable}))"
                    .CreateScope($"yield return {localVariable};")
                    .Concat(
                        $"foreach (var x in (this.{x.DDB.DataMember.NameAsIdentifier} as {x.AttributeInterfaceName}).{AttributeExpressionNameTrackerInterfaceAccessedNames}())"
                            .CreateScope("yield return x;"));
            return $"if ({x.DDB.DataMember.NameAsPrivateField}.IsValueCreated)".CreateScope(scope);
        }

        return
            $@"if ({x.DDB.DataMember.NameAsPrivateField}.IsValueCreated && new KeyValuePair<string, string>(""{x.DbRef}"", ""{x.DDB.AttributeName}"") is var {localVariable} && {SetFieldName}.Add({localVariable}))"
                .CreateScope($"yield return {localVariable};");
    }

    private static CodeFactory CreateStruct(TypeIdentifier typeIdentifier, Func<ITypeSymbol, DynamoDbDataMember[]> fn,
        MarshallerOptions options)
    {
        var dataMembers = fn(typeIdentifier.TypeSymbol)
            .Select(x => (
                IsUnknown: options.IsUnknown(x.DataMember.TypeIdentifier),
                DDB: x,
                DbRef: $"#{x.AttributeName}",
                AttributeReference: TypeName(x.DataMember.TypeIdentifier.TypeSymbol, options),
                AttributeInterfaceName: AttributeExpressionNameTrackerInterface
            ))
            .ToArray();

        var structName = TypeName(typeIdentifier.TypeSymbol, options);

        var @class =
            $"public {options.NewModifier(structName)}readonly struct {structName} : {AttributeExpressionNameTrackerInterface}".CreateScope(
                TypeContent(typeIdentifier.TypeSymbol, dataMembers, structName));
        return new CodeFactory(@class, dataMembers.Where(x => x.IsUnknown).Select(x => x.DDB.DataMember.TypeIdentifier));
    }

    [MethodImpl(MethodImplOptions.AggressiveInlining)]
    internal static string GloballyAccessibleName(ITypeSymbol typeSymbol, MarshallerOptions options) =>
        options.QualifyWithOriginalType(TypeName(typeSymbol, options));

    internal static (string method, string typeName) RootSignature(ITypeSymbol typeSymbol, MarshallerOptions options)
    {
        var typeName = GloballyAccessibleName(typeSymbol, options);
        return (
            $"public {typeName} {AttributeExpressionNameTrackerMethodName}() => new {typeName}(null, new HashSet<KeyValuePair<string ,string>>());",
            typeName);
    }
}