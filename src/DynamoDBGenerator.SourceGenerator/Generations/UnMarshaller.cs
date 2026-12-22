using DynamoDBGenerator.SourceGenerator.Extensions;
using DynamoDBGenerator.SourceGenerator.Types;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using static DynamoDBGenerator.SourceGenerator.Constants.DynamoDBGenerator;

namespace DynamoDBGenerator.SourceGenerator.Generations;

public static class UnMarshaller
{
    private const string DataMember = "dataMember";
    private const string Dict = "dict";
    private const string UnMarshallerClass = "___AttributeValueUnmarshaller___";
    private const string Value = "attributeValue";
    private static IEnumerable<(bool useParentheses, IEnumerable<string> assignments)> Assignments(TypeIdentifier typeIdentifier, (DynamoDbDataMember DDB, string MethodCall)[] assignments)
    {
        const string indent = "    ";
        var type = typeIdentifier.TypeSymbol;
        if (type.IsTupleType)
            yield return (true, assignments.Select(x => $"{indent}{x.DDB.DataMember.NameAsIdentifier}: {x.MethodCall}"));
        else
        {
            var resolve = assignments
                .GroupJoin(
                    TryGetMatchedConstructorArguments(type),
                    x => x.DDB.DataMember.Name,
                    x => x.DataMember,
                    (x, y) => (x.MethodCall, x.DDB, Constructor: y.OfType<(string DataMember, string ParameterName)?>().FirstOrDefault())
                )
                .GroupBy(x => x.Constructor.HasValue)
                .OrderByDescending(x => x.Key)
                .Select(x =>
                {
                    return x.Key
                        ? (x.Key, x.Select(z => $"{indent}{z.Constructor!.Value.ParameterName} : {z.MethodCall}"))
                        : (x.Key, x.Where(z => z.DDB.DataMember.IsAssignable).Select(z => $"{indent}{z.DDB.DataMember.NameAsIdentifier} = {z.MethodCall}"));
                });

            foreach (var valueTuple in resolve)
                yield return valueTuple;
        }

    }
    internal static IEnumerable<string> CreateClass(DynamoDBMarshallerArguments[] arguments,
        Func<ITypeSymbol, DynamoDbDataMember[]> getDynamoDbProperties, MarshallerOptions options)
    {
        return $"file static class {UnMarshallerClass}".CreateScope(CreateTypeContents(arguments, getDynamoDbProperties, options));
    }
    private static CodeFactory CreateCode(TypeIdentifier typeIdentifier, Func<ITypeSymbol, DynamoDbDataMember[]> fn, MarshallerOptions options)
    {
        var assignments = fn(typeIdentifier.TypeSymbol)
            .Select(x => (DDB: x, MethodCall: InvokeUnmarshallMethod(x.DataMember.TypeIdentifier, $"{AttributeValueUtilityFactory.GetAttributeValueOrNull}({Dict}, \"{x.AttributeName}\")", $"\"{x.DataMember.Name}\"", options)))
            .ToArray();

        var blockBody =
            $"if ({Dict} is null)"
                .CreateScope(typeIdentifier.ReturnNullOrThrow(DataMember)).Concat(
                    Assignments(typeIdentifier, assignments)
                        .AllAndLast(x => ObjectAssignmentBlock(x.useParentheses, x.assignments, false), x => ObjectAssignmentBlock(x.useParentheses, x.assignments, true))
                        .SelectMany(x => x)
                        .DefaultIfEmpty("();")
                        // Is needed in order to not perform new entity? where '?' is not allowed in the end of the string.
                        .Prepend(typeIdentifier.TypeSymbol.IsTupleType ? "return" : $"return new {typeIdentifier.AnnotatedString.TrimEnd('?')}")
                );

        var method = $"public static {typeIdentifier.AnnotatedString} {typeIdentifier.AnnotatedName}(Dictionary<string, AttributeValue>? {Dict}, {options.FullName} {MarshallerOptions.ParamReference}, string? {DataMember} = null)".CreateScope(blockBody);

        return new CodeFactory(method, assignments.Select(x => x.DDB.DataMember.TypeIdentifier));

    }
    private static CodeFactory CreateMethod(TypeIdentifier typeIdentifier, Func<ITypeSymbol, DynamoDbDataMember[]> fn,
        MarshallerOptions options)
    {
        if (options.TryReadConversion(typeIdentifier, Value) is {} conversion)
            return Method(
                $"{Value} is null",
                typeIdentifier.IsSupposedToBeNull ? conversion : $"{conversion} ?? throw {ExceptionHelper.NullExceptionMethod}({DataMember})"
            ).ToConversion();

        return typeIdentifier switch
        {
            SingleGeneric x => x.Type switch
            {
                SingleGeneric.SupportedType.Nullable =>
                    Method($"{Value} is null || {Value}.NULL is true", InvokeUnmarshallMethod(x.T, Value, DataMember, options)).ToConversion(x.T),
                SingleGeneric.SupportedType.List or SingleGeneric.SupportedType.ICollection => ToElements(AttributeValueUtilityFactory.ToList, "L", x.T),
                SingleGeneric.SupportedType.Array or SingleGeneric.SupportedType.IReadOnlyCollection => ToElements(AttributeValueUtilityFactory.ToArray, "L", x.T),
                SingleGeneric.SupportedType.IEnumerable => ToElements(AttributeValueUtilityFactory.ToEnumerable, "L", x.T),
                SingleGeneric.SupportedType.Set when x.T.TypeSymbol.SpecialType is SpecialType.System_String => ToSet("String", "SS", x.T, null),
                SingleGeneric.SupportedType.Set when x.T.IsNumeric => ToSet("Number", "NS", x.T, $"<{x.T.UnannotatedString}>"),
                SingleGeneric.SupportedType.Set => throw new ArgumentException("Only string and integers are supported for sets", x.UncoveredConversionException(nameof(CreateMethod))),
                _ => throw x.UncoveredConversionException(nameof(CreateMethod))
            },
            KeyValueGeneric {TKey.SpecialType: not SpecialType.System_String} x => throw new ArgumentException("Only strings are supported for for TKey",
                x.UncoveredConversionException(nameof(CreateMethod))),
            KeyValueGeneric x => x.Type switch
            {
                KeyValueGeneric.SupportedType.Dictionary => ToElements(AttributeValueUtilityFactory.ToDictionary, "M", x.TValue),
                KeyValueGeneric.SupportedType.LookUp => ToElements(AttributeValueUtilityFactory.ToLookup, "M", x.TValue),
                _ => throw x.UncoveredConversionException(nameof(CreateMethod))
            },
            UnknownType => CreateCode(typeIdentifier, fn, options),
            _ => throw typeIdentifier.UncoveredConversionException(nameof(CreateMethod))
        };

        IEnumerable<string> Method(string isNull, string expression) =>
            CreateSignature(typeIdentifier, options).CreateScope(
                $"if ({isNull})"
                    .CreateScope(typeIdentifier.ReturnNullOrThrow(DataMember))
                    .Append($"return {expression};")
            );

        CodeFactory ToElements(string factoryMethod, string attribute, TypeIdentifier element) =>
            Method(
                $"{Value} is null || {Value}.{attribute} is null",
                $"{factoryMethod}({Value}.{attribute}, {MarshallerOptions.ParamReference}, {DataMember}, static (a, o, d) => {InvokeUnmarshallMethod(element, "a", "d", options, "o")})"
            ).ToConversion(element);

        CodeFactory ToSet(string elementKind, string attribute, TypeIdentifier element, string? typeArgument) =>
            Method(
                $"{Value} is null || {Value}.{attribute} is null",
                $"{AttributeValueUtilityFactory.ClassName}.To{(element.IsSupposedToBeNull ? "Nullable" : null)}{elementKind}{typeIdentifier.TypeSymbol.Name}{typeArgument}({Value}.{attribute}, {DataMember})"
            ).ToConversion();
    }

    private static string CreateSignature(TypeIdentifier typeIdentifier, MarshallerOptions options)
    {
        return $"public static {typeIdentifier.AnnotatedString} {typeIdentifier.AnnotatedName}(AttributeValue? {Value}, {options.FullName} {MarshallerOptions.ParamReference}, string? {DataMember} = null)";
    }
    
    private static IEnumerable<string> CreateTypeContents(IEnumerable<DynamoDBMarshallerArguments> arguments,
        Func<ITypeSymbol, DynamoDbDataMember[]> getDynamoDbProperties, MarshallerOptions options)
    {
        var hashSet = new HashSet<ITypeSymbol>(SymbolEqualityComparer.IncludeNullability);
        return arguments.SelectMany(x =>
            CodeFactory.Create(
                x.EntityTypeSymbol,
                y => CreateMethod(y, getDynamoDbProperties, options),
                hashSet
            )
        );
    }
    
    private static string InvokeUnmarshallMethod(TypeIdentifier typeIdentifier, string paramReference, string dataMember, MarshallerOptions options, string marshallerOptionsReference = MarshallerOptions.ParamReference)
    {
        if (options.IsUnknown(typeIdentifier) is false) 
            return $"{typeIdentifier.AnnotatedName}({paramReference}, {marshallerOptionsReference}, {dataMember})";

        return
            $"{typeIdentifier.AnnotatedName}({paramReference}?.M, {marshallerOptionsReference}, {dataMember})";

    }
    private static IEnumerable<string> ObjectAssignmentBlock(bool useParentheses, IEnumerable<string> assignments, bool applySemiColon)
    {
        if (useParentheses)
        {
            yield return "(";

            foreach (var assignment in assignments.AllButLast(s => $"{s},"))
                yield return assignment;

            if (applySemiColon)
                yield return ");";
            else
                yield return ")";
        }
        else
        {
            yield return "{";

            foreach (var assignment in assignments.AllButLast(s => $"{s},"))
                yield return assignment;

            if (applySemiColon)
                yield return "};";
            else
                yield return "}";

        }

    }


    internal static IEnumerable<string> RootSignature(TypeIdentifier typeIdentifier, MarshallerOptions options)
    {
        return $"public {typeIdentifier.AnnotatedString} {Marshaller.UnmarshalMethodName}(Dictionary<{nameof(String)}, {Constants.AWSSDKDynamoDBv2.AttributeValue}> entity)".CreateScope(
            "ArgumentNullException.ThrowIfNull(entity);",
            $"return {options.QualifyWithNamespace(UnMarshallerClass)}.{typeIdentifier.AnnotatedName}(entity, {MarshallerOptions.FieldReference});");
    }
    private static IEnumerable<(string DataMember, string ParameterName)> TryGetMatchedConstructorArguments(ITypeSymbol typeSymbol)
    {

        if (typeSymbol is not INamedTypeSymbol namedTypeSymbol)
            return Enumerable.Empty<(string, string )>();

        if (namedTypeSymbol.InstanceConstructors.Length is 0)
            return Enumerable.Empty<(string, string )>();

        if (namedTypeSymbol is {Name: "KeyValuePair", ContainingNamespace.Name: nameof(System.Collections.Generic)})
            return namedTypeSymbol.InstanceConstructors
                .First(x => x.Parameters.Length is 2)
                .Parameters
                .Select(x => (MemberName: $"{char.ToUpperInvariant(x.Name[0])}{x.Name.Substring(1)}", ParameterName: x.Name));

        // Should not need to be looked at when it's a RecordDeclarationSyntax
        return namedTypeSymbol switch
        {
            _ when namedTypeSymbol.InstanceConstructors
                .SelectMany(
                    x => x.GetAttributes().Where(y => y.AttributeClass is
                    {
                        ContainingNamespace.Name: Namespace.Attributes,
                        Name: Constants.DynamoDBGenerator.Attribute.DynamoDBMarshallerConstructor,
                        ContainingAssembly.Name: AssemblyName
                    }),
                    (x, _) => x
                )
                .FirstOrDefault() is { } ctor => ctor.DeclaringSyntaxReferences
                .Select(x => x.GetSyntax())
                .OfType<ConstructorDeclarationSyntax>()
                .Select(
                    x => x.DescendantNodes()
                        .OfType<AssignmentExpressionSyntax>()
                        .SelectMany(y => AssignedMember(y.Left) is { } member
                                         && y.Right is IdentifierNameSyntax { Identifier: var parameter }
                                         && ctor.Parameters.Any(z => z.Name == parameter.ValueText)
                            ? new[] { (MemberName: member, ParameterName: parameter.Text) }
                            : Array.Empty<(string MemberName, string ParameterName)>())
                )
                .FirstOrDefault() ?? Enumerable.Empty<(string, string)>(),
            {IsRecord: true} when namedTypeSymbol.InstanceConstructors[0]
                .DeclaringSyntaxReferences
                .Select(x => x.GetSyntax())
                .OfType<RecordDeclarationSyntax>()
                .FirstOrDefault() is { } ctor => ctor
                .DescendantNodes()
                .OfType<ParameterSyntax>()
                .Select(x => (MemberName: x.Identifier.ValueText, ParameterName: x.Identifier.Text)),
            _ => Array.Empty<(string, string)>()
        };

        static string? AssignedMember(ExpressionSyntax expression) => expression switch
        {
            IdentifierNameSyntax x => x.Identifier.ValueText,
            MemberAccessExpressionSyntax { Expression: ThisExpressionSyntax } x => x.Name.Identifier.ValueText,
            _ => null
        };
    }
}
