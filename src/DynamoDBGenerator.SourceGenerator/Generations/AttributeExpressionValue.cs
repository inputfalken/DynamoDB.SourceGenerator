using DynamoDBGenerator.SourceGenerator.Extensions;
using DynamoDBGenerator.SourceGenerator.Types;
using Microsoft.CodeAnalysis;
using static DynamoDBGenerator.SourceGenerator.Constants.DynamoDBGenerator;
using Marshaller = DynamoDBGenerator.SourceGenerator.Generations.Marshalling.Marshaller;

namespace DynamoDBGenerator.SourceGenerator.Generations;

public static class AttributeExpressionValue
{
    internal const string Suffix = "Values";

    private const string ValueProvider = "valueIdProvider";
    private const string ValueProviderField = "___valueIdProvider___";
    private const string ValuesOfNull = "___valuesOfNull___";

    // The compiler names an explicitly implemented method after its interface, and writes tuples as `ValueTuple`.
    private static readonly SymbolDisplayFormat MetadataName = SymbolDisplayFormat.FullyQualifiedFormat
        .WithGlobalNamespaceStyle(SymbolDisplayGlobalNamespaceStyle.Omitted)
        .WithMiscellaneousOptions(SymbolDisplayMiscellaneousOptions.ExpandValueTuple);

    private static IEnumerable<string> TypeContents(
        TypeIdentifier typeIdentifier,
        (bool IsUnknown, DynamoDbDataMember DDB, string Field)[] dataMembers,
        string structName,
        string interfaceName,
        MarshallerOptions options
    )
    {
        var argumentIndex = dataMembers.Length;
        var self = $"{MarshallerOptions.PlaceholdersReference}[{argumentIndex}]";
        var constructorFieldAssignments = dataMembers
            .Where(x => x.IsUnknown)
            .Select(x => $"{x.Field} = new (() => new ({ValueProvider}, {MarshallerOptions.ParamReference}));")
            .Append($"{MarshallerOptions.PlaceholdersReference} = new string?[{argumentIndex + 1}];")
            .Append($"{ValueProviderField} = {ValueProvider};")
            .Append($"{MarshallerOptions.FieldReference} = {MarshallerOptions.ParamReference};");
        foreach (var fieldAssignment in $"public {structName}(global::System.Func<string> {ValueProvider}, {options.FullName} options)"
                     .CreateScope(constructorFieldAssignments))
            yield return fieldAssignment;

        yield return options.FieldDeclaration;
        foreach (var member in options.TrackerMemberDeclarations(dataMembers, Suffix, _ => $"{ValueProviderField}()"))
            yield return member;

        yield return $"private readonly global::System.Func<string> {ValueProviderField};";

        const string param = "entity";

        var yields = (typeIdentifier switch
            {
                // The type can be shared with a nullable member, whose null is handled by its parent.
                { TypeSymbol.IsReferenceType: true } => $"if ({param} is null)".CreateScope(
                    $"throw {ExceptionHelper.ExpressionArgumentNullExceptionMethod}(\"arg\");"),
                _ => Enumerable.Empty<string>()
            })
            .Concat(dataMembers
                .SelectMany(x => YieldSelector(x, options))
                .Concat(
                    $"if ({self} is not null)"
                        .CreateScope(
                            $"yield return new (ToString(), {Marshaller.InvokeMarshallerMethod(typeIdentifier, "entity", $"\"{structName}\"", options, MarshallerOptions.FieldReference)}{HandeNullability(typeIdentifier)});"
                        )
                )
            )
            .ScopeTo(
                $"global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<string, {Constants.AWSSDKDynamoDBv2.AttributeValue}>> {interfaceName}.{Constants.DynamoDBGenerator.Marshaller.AttributeExpressionValueTrackerAccessedValues}({typeIdentifier.AnnotatedString} entity)");


        foreach (var yield in yields)
            yield return yield;

        const string throwMembersOfNull = $"throw {ExceptionHelper.MembersOfNullExceptionMethod}(dataMember);";
        var valuesOfNull = dataMembers
            .SelectMany(x => $"if ({MarshallerOptions.IsUsed(x)})".CreateScope(x.IsUnknown
                ? $"foreach (var x in this.{x.DDB.DataMember.NameAsIdentifier}.{ValuesOfNull}(dataMember))".CreateScope(throwMembersOfNull)
                : new[] { throwMembersOfNull }))
            .Concat($"if ({self} is not null)".CreateScope($"yield return new (ToString(), {AttributeValueUtilityFactory.Null});"));

        foreach (var line in $"internal global::System.Collections.Generic.IEnumerable<global::System.Collections.Generic.KeyValuePair<string, {Constants.AWSSDKDynamoDBv2.AttributeValue}>> {ValuesOfNull}(string dataMember)".CreateScope(valuesOfNull))
            yield return line;

        yield return $"public override string ToString() => {self} ??= {ValueProviderField}();";
    }

    private static string InterfaceName(TypeIdentifier typeIdentifier) =>
        $"{Constants.DynamoDBGenerator.Marshaller.AttributeExpressionValueTrackerInterface}<{typeIdentifier.AnnotatedString}>";

    private static string? HandeNullability(TypeIdentifier typeSymbol) =>
        typeSymbol.IsSupposedToBeNull ? $" ?? {AttributeValueUtilityFactory.Null}" : null;

    private static IEnumerable<string> NullStatement((bool IsUnknown, DynamoDbDataMember DDB, string Field) x, string accessPattern, IEnumerable<string> notNull)
    {
        var typeIdentifier = x.DDB.DataMember.TypeIdentifier;

        if (typeIdentifier.CanBeNull is false || x.IsUnknown is false)
            return notNull;

        var whenNull = typeIdentifier.IsSupposedToBeNull
            ? $"foreach (var x in this.{x.DDB.DataMember.NameAsIdentifier}.{ValuesOfNull}(\"{x.DDB.DataMember.Name}\"))".CreateScope("yield return x;")
            : new[] { typeIdentifier.ReturnNullOrThrow($"nameof({accessPattern})") };

        return $"if ({accessPattern} is not null)".CreateScope(notNull).Concat("else".CreateScope(whenNull));
    }

    private static IEnumerable<string> YieldSelector(
        (bool IsUnknown, DynamoDbDataMember DDB, string Field) x,
        MarshallerOptions options)
    {
        var accessPattern = $"entity.{x.DDB.DataMember.NameAsIdentifier}";

        var yields = x.IsUnknown
            ? $"foreach (var x in (this.{x.DDB.DataMember.NameAsIdentifier} as {InterfaceName(x.DDB.DataMember.TypeIdentifier)}).{Constants.DynamoDBGenerator.Marshaller.AttributeExpressionValueTrackerAccessedValues}({accessPattern}))"
                .CreateScope("yield return x;")
            : new[]
            {
                $"yield return new (this.{x.DDB.DataMember.NameAsIdentifier}, {Marshaller.InvokeMarshallerMethod(x.DDB.DataMember.TypeIdentifier, accessPattern, $"\"{x.DDB.DataMember.Name}\"", options, MarshallerOptions.FieldReference)}{HandeNullability(x.DDB.DataMember.TypeIdentifier)});"
            };

        return $"if ({MarshallerOptions.IsUsed(x)})"
            .CreateScope(NullStatement(x, accessPattern, yields));
    }

    internal static IEnumerable<string> CreateClasses(DynamoDBMarshallerArguments[] arguments, MarshallerOptions options) =>
        CodeFactory.Create(arguments.Select(x => x.ArgumentType), x => options.TrackerTypeName(x, Suffix), x => CreateStruct(x, options));

    private static CodeFactory CreateStruct(TypeIdentifier typeIdentifier, MarshallerOptions options)
    {
        var dataMembers = options.IsUnknown(typeIdentifier)
            ? options.TrackerMembers(typeIdentifier)
            : Array.Empty<(bool IsUnknown, DynamoDbDataMember DDB, string Field)>();

        $"{Constants.DynamoDBGenerator.Marshaller.AttributeExpressionValueTrackerInterface}<{typeIdentifier.TypeSymbol.ToDisplayString(MetadataName).Replace(", ", ",")}>.{Constants.DynamoDBGenerator.Marshaller.AttributeExpressionValueTrackerAccessedValues}".ThrowIfTooLong(typeIdentifier);

        var structName = options.TrackerTypeName(typeIdentifier, Suffix);
        var interfaceName = InterfaceName(typeIdentifier);

        var @struct =
            $"public readonly struct {structName} : {interfaceName}".CreateScope(TypeContents(typeIdentifier,
                dataMembers,
                structName, interfaceName, options));

        return new CodeFactory(@struct,
            dataMembers.Where(x => x.IsUnknown).Select(x => x.DDB.DataMember.TypeIdentifier));
    }

    internal static IEnumerable<string> RootSignature(TypeIdentifier typeIdentifier, MarshallerOptions options)
    {
        var typeName = options.QualifiedTrackerTypeName(typeIdentifier, Suffix);
        return $"public {typeName} {Constants.DynamoDBGenerator.Marshaller.AttributeExpressionValueTrackerMethodName}()"
            .CreateScope(
                "var current = 0;",
                $"return new {typeName}(() => $\":p{{++current}}\", {MarshallerOptions.FieldReference});"
            );
    }
}