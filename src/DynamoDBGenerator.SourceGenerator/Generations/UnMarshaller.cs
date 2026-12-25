using System.Collections.Immutable;
using DynamoDBGenerator.SourceGenerator.Extensions;
using DynamoDBGenerator.SourceGenerator.Types;
using Microsoft.CodeAnalysis;
using Microsoft.CodeAnalysis.CSharp;
using Microsoft.CodeAnalysis.CSharp.Syntax;
using static DynamoDBGenerator.SourceGenerator.Constants.DynamoDBGenerator;

namespace DynamoDBGenerator.SourceGenerator.Generations;

public static class UnMarshaller
{
    private const string DataMember = "dataMember";
    private const string Dict = "dict";
    private const string UnMarshallerClass = "___AttributeValueUnmarshaller___";
    private const string Value = "attributeValue";
    private const string ThrowNotReadable = $"throw {ExceptionHelper.NotReadableExceptionMethod}({Value}, {DataMember})";
    private static IEnumerable<(bool useParentheses, IEnumerable<string> assignments)> Assignments(TypeIdentifier typeIdentifier, (DynamoDbDataMember DDB, string MethodCall)[] assignments, (string DataMember, string ParameterName, bool HasFallback)[] constructorArguments, MarshallerOptions options)
    {
        var type = typeIdentifier.TypeSymbol;
        if (HasTupleSyntax(type))
            yield return (true, assignments.Select(x => $"{x.DDB.DataMember.NameAsIdentifier}: {x.MethodCall}"));
        else
        {
            if (type.IsAbstract)
                throw new NotSupportedException($"'{type.ToDisplayString()}' cannot be created, because it is abstract or an interface. Use another type, or add a custom converter for it.");

            // A parameter can set several members, and goes to the one that can't be set in another way.
            var candidates = constructorArguments
                .Join(assignments, x => x.DataMember, x => x.DDB.DataMember.Name, (x, y) => (x.DataMember, x.ParameterName, x.HasFallback, y.DDB.DataMember.IsAssignable))
                .OrderBy(x => x.IsAssignable)
                .ThenBy(x => x.HasFallback)
                .GroupBy(x => x.DataMember, (_, x) => x.First())
                .GroupBy(x => x.ParameterName, (_, x) => x.First())
                .ToArray();
            // A fallback would replace a saved null, so those members are set after the constructor when it can be called without them.
            var withoutFallbacks = candidates.Where(x => x.IsAssignable is false || x.HasFallback is false).ToArray();
            var arguments = ArgumentsPerConstructor()
                .Prepend(candidates)
                .Prepend(withoutFallbacks)
                .FirstOrDefault(HasConstructor)
                ?? throw new NotSupportedException($"'{type.ToDisplayString()}' has no constructor that takes the values that are read and assigns them to their members. The constructor must be public or internal, and that of a class or struct also needs [DynamoDBMarshallerConstructor].");

            var resolve = assignments
                .GroupJoin(
                    arguments,
                    x => x.DDB.DataMember.Name,
                    x => x.DataMember,
                    (x, y) => (x.MethodCall, x.DDB, ParameterName: (string?)y.Select(z => z.ParameterName).FirstOrDefault(), HasFallback: y.Any(z => z.HasFallback))
                )
                // The compiler demands that `required` members are set, and a fallback in the constructor would replace a saved null.
                .SelectMany(x => x.ParameterName is not null && (x.DDB.DataMember.IsRequired || (x.HasFallback && type.DeclaringSyntaxReferences.IsEmpty is false))
                    ? new[] { x, x with { ParameterName = null } }
                    : new[] { x })
                .GroupBy(x => x.ParameterName is not null)
                .OrderByDescending(x => x.Key)
                .Select(x =>
                {
                    return x.Key
                        ? (x.Key, x.Select(z => $"{z.ParameterName} : {z.MethodCall}"))
                        : (x.Key, x.Where(z => z.DDB.DataMember.IsAssignable).Select(z => $"{z.DDB.DataMember.NameAsIdentifier} = {z.MethodCall}"));
                });

            foreach (var valueTuple in resolve)
                yield return valueTuple;

            // Several constructors of a record can take different members, and those that are left out are set afterwards.
            IEnumerable<(string DataMember, string ParameterName, bool HasFallback, bool IsAssignable)[]> ArgumentsPerConstructor() => type is INamedTypeSymbol { IsRecord: true } record
                ? record.InstanceConstructors
                    .Select(x => candidates.ToLookup(y => x.Parameters.Any(z => z.Name == y.ParameterName.TrimStart('@'))))
                    .Where(x => x[false].All(y => y.IsAssignable))
                    .Select(x => x[true].ToArray())
                : Enumerable.Empty<(string, string, bool, bool)[]>();

            bool HasConstructor((string DataMember, string ParameterName, bool HasFallback, bool IsAssignable)[] arguments)
            {
                return type is not INamedTypeSymbol named || named.InstanceConstructors.Any(x => IsCallable(x) && LeavesReadOnlyMembersUnset(x, named) is false);

                bool IsCallable(IMethodSymbol constructor) =>
                    options.IsAccessible(constructor)
                    && arguments.All(x => constructor.Parameters.Any(y => y.Name == x.ParameterName.TrimStart('@') && options.IsImplicit(assignments.First(z => z.DDB.DataMember.Name == x.DataMember).DDB.DataMember.TypeIdentifier.TypeSymbol, y.Type)))
                    && constructor.Parameters.All(x => arguments.Any(y => y.ParameterName.TrimStart('@') == x.Name) || ((x.IsOptional || x.IsParams) && SetsReadOnlyMember(constructor, x.Name, new HashSet<(IMethodSymbol, string)>()) is false));

                // Every struct has this constructor, so its presence does not mean that the default values are intended.
                bool LeavesReadOnlyMembersUnset(IMethodSymbol constructor, INamedTypeSymbol named) =>
                    named.IsValueType
                    && constructor.IsImplicitlyDeclared
                    && named.InstanceConstructors.Any(x => x.Parameters.Any(y => SetsReadOnlyMember(x, y.Name, new HashSet<(IMethodSymbol, string)>())));

                // Its value would be saved, but replaced by the default of the parameter when it is read.
                bool SetsReadOnlyMember(IMethodSymbol constructor, string parameter, HashSet<(IMethodSymbol, string)> visited) => assignments
                    .Select(x => x.DDB.DataMember)
                    .Where(x => x.IsAssignable is false && x.IsComputed is false && arguments.All(y => y.DataMember != x.Name))
                    .Any(x => string.Equals(x.Name, parameter, StringComparison.OrdinalIgnoreCase)
                              || AssignedMembers(constructor).Any(y => y.Member == x.Name && y.Value.DescendantNodesAndSelf().OfType<IdentifierNameSyntax>().Any(z => z.Identifier.ValueText == parameter)))
                    // Constructors that call each other in a circle are only reported by the compiler.
                    || PassedOn(constructor, parameter, options)
                        .Where(visited.Add)
                        .Any(x => SetsReadOnlyMember(x.Constructor, x.Parameter, visited));
            }
        }

    }
    internal static IEnumerable<string> CreateClass(DynamoDBMarshallerArguments[] arguments, MarshallerOptions options)
    {
        return $"file static class {UnMarshallerClass}".CreateScope(CreateTypeContents(arguments, options));
    }
    private static bool HasTupleSyntax(ITypeSymbol type) => type is INamedTypeSymbol { IsTupleType: true, TupleElements.Length: > 1 };

    private static CodeFactory CreateCode(TypeIdentifier typeIdentifier, MarshallerOptions options)
    {
        var assignments = options.GetDynamoDbProperties(typeIdentifier.TypeSymbol)
            .Select(x => (DDB: x, MethodCall: InvokeUnmarshallMethod(x.DataMember.TypeIdentifier, $"{AttributeValueUtilityFactory.GetAttributeValueOrNull}({Dict}, {x.AttributeNameLiteral})", $"\"{x.DataMember.Name}\"", options)))
            .ToArray();

        if (assignments
                .GroupBy(x => x.DDB.AttributeName, x => x.DDB.DataMember.Name)
                .FirstOrDefault(x => x.Count() > 1) is { } shared)
            throw new NotSupportedException($"'{typeIdentifier.TypeSymbol.ToDisplayString()}' has several members with the attribute name '{shared.Key}': {string.Join(", ", shared)}");

        var blockBody =
            $"if ({Dict} is null)"
                .CreateScope(typeIdentifier.ReturnNullOrThrow(DataMember)).Concat(
                    Assignments(typeIdentifier, assignments, TryGetMatchedConstructorArguments(typeIdentifier.TypeSymbol).ToArray(), options)
                        .AllAndLast(x => ObjectAssignmentBlock(x.useParentheses, x.assignments, false), x => ObjectAssignmentBlock(x.useParentheses, x.assignments, true))
                        .SelectMany(x => x)
                        .DefaultIfEmpty("();")
                        // Is needed in order to not perform new entity? where '?' is not allowed in the end of the string.
                        .Prepend(HasTupleSyntax(typeIdentifier.TypeSymbol) ? "return" : $"return new {typeIdentifier.AnnotatedString.TrimEnd('?')}")
                );

        var method = CreateSignature(typeIdentifier, $"{Constants.AWSSDKDynamoDBv2.AttributeValues}? {Dict}", options).CreateScope(blockBody);

        return new CodeFactory(method, assignments.Select(x => x.DDB.DataMember.TypeIdentifier));

    }
    private static CodeFactory CreateMethod(TypeIdentifier typeIdentifier, MarshallerOptions options)
    {
        if (options.TryReadConversion(typeIdentifier, Value) is {} conversion)
            return Method($"{conversion} ?? {ThrowNotReadable}").ToConversion();

        return typeIdentifier switch
        {
            SingleGeneric x => x.Type switch
            {
                SingleGeneric.SupportedType.Nullable =>
                    Method(InvokeUnmarshallMethod(x.T, Value, DataMember, options)).ToConversion(x.T),
                SingleGeneric.SupportedType.List => ToElements(AttributeValueUtilityFactory.ToList, "L", x.T),
                SingleGeneric.SupportedType.ICollection when GenericDefinition(x) is SpecialType.System_Collections_Generic_ICollection_T or SpecialType.System_Collections_Generic_IList_T || ConvertsFrom(x, SingleGeneric.SupportedType.List)
                    => ToElements(AttributeValueUtilityFactory.ToList, "L", x.T),
                SingleGeneric.SupportedType.Array or SingleGeneric.SupportedType.IEnumerable => ToElements(AttributeValueUtilityFactory.ToArray, "L", x.T),
                SingleGeneric.SupportedType.IReadOnlyCollection when GenericDefinition(x) is SpecialType.System_Collections_Generic_IReadOnlyCollection_T or SpecialType.System_Collections_Generic_IReadOnlyList_T || ConvertsFrom(x, SingleGeneric.SupportedType.Array)
                    => ToElements(AttributeValueUtilityFactory.ToArray, "L", x.T),
                SingleGeneric.SupportedType.Set when IsReadableSet(x) is false => throw NotSupported(x),
                SingleGeneric.SupportedType.Set when x.T.TypeSymbol.SpecialType is SpecialType.System_String => ToSet("String", "SS", x.T, null),
                SingleGeneric.SupportedType.Set when x.T.IsNumeric => ToSet("Number", "NS", x.T, $"<{x.T.UnannotatedString}>"),
                _ => throw NotSupported(x)
            },
            KeyValueGeneric x => x.Type switch
            {
                KeyValueGeneric.SupportedType.Dictionary => ToElements(AttributeValueUtilityFactory.ToDictionary, "M", x.TValue),
                KeyValueGeneric.SupportedType.LookUp => ToElements(AttributeValueUtilityFactory.ToLookup, "M", x.TValue),
                _ => throw x.UncoveredConversionException()
            },
            UnknownType => CreateCode(typeIdentifier, options),
            _ => throw typeIdentifier.UncoveredConversionException()
        };

        static SpecialType GenericDefinition(TypeIdentifier type) => type.TypeSymbol.OriginalDefinition.SpecialType;

        static bool ConvertsFrom(TypeIdentifier type, SingleGeneric.SupportedType source) => type.TypeSymbol
            .GetMembers(WellKnownMemberNames.ImplicitConversionName)
            .OfType<IMethodSymbol>()
            .Any(x => SingleGeneric.CreateInstance(x.Parameters[0].Type)?.Type == source);

        static bool IsReadableSet(TypeIdentifier type) => type.TypeSymbol.OriginalDefinition.ToDisplayString()
            is "System.Collections.Generic.ISet<T>"
            or "System.Collections.Generic.IReadOnlySet<T>"
            or "System.Collections.Generic.HashSet<T>"
            or "System.Collections.Generic.SortedSet<T>";

        static NotSupportedException NotSupported(TypeIdentifier type) =>
            new($"'{type.TypeSymbol.ToDisplayString()}' is not supported, add a custom converter for it");

        IEnumerable<string> Method(string expression) =>
            CreateSignature(typeIdentifier, $"{Constants.AWSSDKDynamoDBv2.AttributeValue}? {Value}", options).CreateScope(
                $"if ({IsNull(typeIdentifier)})"
                    .CreateScope(typeIdentifier.ReturnNullOrThrow(DataMember))
                    .Append($"return {expression};")
            );

        static string IsNull(TypeIdentifier type) => type switch
        {
            { IsSupposedToBeNull: false } => $"{Value} is null",
            _ => $"{AttributeValueUtilityFactory.IsNullOrEmpty}({Value})"
        };

        static string ReadCollection(string attribute) =>
            $"{Value}.{attribute} is {{ Count: > 0 }} elements ? elements : {AttributeValueUtilityFactory.EmptyOrThrow}({Value}.{attribute}, {Value}.Is{attribute}Set, {Value}, {DataMember})";

        CodeFactory ToElements(string factoryMethod, string attribute, TypeIdentifier element) =>
            Method($"{factoryMethod}({ReadCollection(attribute)}, {MarshallerOptions.ParamReference}, {DataMember}, static (a, o) => {InvokeUnmarshallMethod(element, "a", "null", options, "o")})")
                .ToConversion(element);

        CodeFactory ToSet(string elementKind, string attribute, TypeIdentifier element, string? typeArgument) =>
            Method($"{AttributeValueUtilityFactory.ClassName}.To{(element.IsSupposedToBeNull ? "Nullable" : null)}{elementKind}{(typeIdentifier.TypeSymbol.Name is "SortedSet" ? "SortedSet" : "HashSet")}{typeArgument}({ReadCollection(attribute)}, {DataMember})")
                .ToConversion();
    }

    private static string CreateSignature(TypeIdentifier typeIdentifier, string parameter, MarshallerOptions options)
    {
        return $"public static {typeIdentifier.AnnotatedString} {typeIdentifier.AnnotatedName}({parameter}, {options.FullName} {MarshallerOptions.ParamReference}, string? {DataMember} = null)";
    }
    
    private static IEnumerable<string> CreateTypeContents(IEnumerable<DynamoDBMarshallerArguments> arguments, MarshallerOptions options) =>
        CodeFactory.Create(arguments.Select(x => x.EntityTypeSymbol), x => x.AnnotatedString, x => CreateMethod(x, options));
    
    private static string InvokeUnmarshallMethod(TypeIdentifier typeIdentifier, string paramReference, string dataMember, MarshallerOptions options, string marshallerOptionsReference = MarshallerOptions.ParamReference)
    {
        var parameter = options.IsUnknown(typeIdentifier)
            ? $"{AttributeValueUtilityFactory.GetMapOrNull}({paramReference}, {dataMember})"
            : paramReference;

        return $"{typeIdentifier.AnnotatedName}({parameter}, {marshallerOptionsReference}, {dataMember})";
    }
    private static IEnumerable<string> ObjectAssignmentBlock(bool useParentheses, IEnumerable<string> assignments, bool applySemiColon)
    {
        var (open, close) = useParentheses ? ("(", ")") : ("{", "}");

        return assignments
            .AllAndLast(x => $"{x},", x => x)
            .Prepend(open)
            .Append(applySemiColon ? $"{close};" : close);
    }

    internal static IEnumerable<string> RootSignature(TypeIdentifier typeIdentifier, MarshallerOptions options)
    {
        return $"public {typeIdentifier.AnnotatedString} {Marshaller.UnmarshalMethodName}({Constants.AWSSDKDynamoDBv2.AttributeValues} attributes)".CreateScope(
            "global::System.ArgumentNullException.ThrowIfNull(attributes);",
            $"return {options.NamespacePrefix}{UnMarshallerClass}.{typeIdentifier.AnnotatedName}(attributes, {MarshallerOptions.FieldReference});");
    }
    internal static IEnumerable<(string DataMember, string ParameterName, bool HasFallback)> TryGetMatchedConstructorArguments(ITypeSymbol typeSymbol)
    {

        if (typeSymbol is not INamedTypeSymbol namedTypeSymbol)
            return Enumerable.Empty<(string, string, bool)>();

        if (namedTypeSymbol.OriginalDefinition.ToDisplayString() is "System.Collections.Generic.KeyValuePair<TKey, TValue>")
            return new[] { ("Key", "key", false), ("Value", "value", false) };

        var marked = namedTypeSymbol.InstanceConstructors
            .FirstOrDefault(x => x.GetAttributes().Any(y => y.IsGeneratorAttribute(Constants.DynamoDBGenerator.Attribute.DynamoDBMarshallerConstructor)));

        // Should not need to be looked at when it's a RecordDeclarationSyntax
        return namedTypeSymbol switch
        {
            _ when marked is { } ctor && (namedTypeSymbol.IsRecord && ctor.DeclaringSyntaxReferences.All(x => x.GetSyntax() is TypeDeclarationSyntax)) is false => AssignedMembers(ctor)
                .SelectMany(x => (x.Value is BinaryExpressionSyntax { RawKind: (int)SyntaxKind.CoalesceExpression } coalesce ? coalesce.Left : x.Value) is IdentifierNameSyntax { Identifier: var parameter }
                                 && ctor.Parameters.Any(y => y.Name == parameter.ValueText)
                    ? new[] { (MemberName: x.Member, ParameterName: parameter.Text, HasFallback: x.Value is BinaryExpressionSyntax) }
                    : Array.Empty<(string MemberName, string ParameterName, bool HasFallback)>()),
            {IsRecord: true} when namedTypeSymbol.InstanceConstructors.FirstOrDefault()?
                .DeclaringSyntaxReferences
                .Select(x => x.GetSyntax())
                .OfType<RecordDeclarationSyntax>()
                .FirstOrDefault() is { } record => record
                .DescendantNodes(x => x == record || x is ParameterListSyntax or ConstructorDeclarationSyntax)
                .OfType<ParameterSyntax>()
                .Where(x => marked is null || x.Parent?.Parent == record)
                .Select(x => (Parameter: x, IsStored: IsStored(record, x)))
                .Where(x => x.IsStored || IsReadOnly(x.Parameter.Identifier.ValueText) is false)
                // Members that a constructor does not store are set after it, as those with a fallback.
                .OrderBy(x => x.IsStored)
                .GroupBy(x => x.Parameter.Identifier.ValueText, (_, x) => x.First())
                .Select(x => (MemberName: x.Parameter.Identifier.ValueText, ParameterName: x.Parameter.Identifier.Text, HasFallback: x.IsStored is false)),
            {IsRecord: true, DeclaringSyntaxReferences.IsEmpty: true} => namedTypeSymbol.InstanceConstructors
                .Where(x => x.DeclaredAccessibility is Accessibility.Public)
                .Where(x => x.Parameters.All(y => namedTypeSymbol.GetMembersToObject().OfType<IPropertySymbol>().Any(z => z.Name == y.Name && SymbolEqualityComparer.Default.Equals(z.Type, y.Type))))
                .OrderByDescending(x => x.Parameters.Count(y => IsReadOnly(y.Name)))
                .ThenByDescending(x => SymbolEqualityComparer.Default.Equals(x, marked))
                .ThenByDescending(IsPrimary)
                .ThenBy(x => x.Parameters.Length)
                .Take(1)
                .SelectMany(x => x.Parameters)
                // The constructor can't be read, so it could have a fallback.
                .Select(x => (MemberName: x.Name, ParameterName: x.Name.ToEscapedIdentifier(), HasFallback: true)),
            _ => Array.Empty<(string, string, bool)>()
        };

        ISymbol? MemberOrNull(string name) => namedTypeSymbol.GetMembersToObject().FirstOrDefault(x => x.Name == name && x is IPropertySymbol or IFieldSymbol);

        bool IsReadOnly(string name) => MemberOrNull(name) is { } member && Types.DataMember.FromSymbol(member).IsAssignable is false;

        // The compiler does not store a parameter in a member that is declared in another way.
        bool IsStored(RecordDeclarationSyntax record, ParameterSyntax parameter)
        {
            var name = parameter.Identifier.ValueText;

            if (MemberOrNull(name) is not { } member || member.DeclaringSyntaxReferences.Any(x => x.GetSyntax() == parameter))
                return true;

            if (parameter.Parent?.Parent is ConstructorDeclarationSyntax constructor)
                return UsesParameter(constructor.Initializer)
                       || constructor.DescendantNodes().OfType<InvocationExpressionSyntax>().Any(x => UsesParameter(x.ArgumentList) && CanAssign(x.Expression))
                       // A read-only member can't be set afterwards, so any use counts.
                       || ((IsReadOnly(name) || AssignsMember(constructor) || AssignedMembers(constructor).Any(IsValueOfMember)) && (UsesParameter(constructor.Body) || UsesParameter(constructor.ExpressionBody)));

            if (SymbolEqualityComparer.Default.Equals(member.ContainingType, namedTypeSymbol) is false)
                return UsesParameter(record.BaseList);

            var initialized = namedTypeSymbol.DeclaringSyntaxReferences.SelectMany(x => AssignedMembers(x.GetSyntax())).Where(x => UsesParameter(x.Value));
            var dataMember = Types.DataMember.FromSymbol(member);

            return dataMember.IsComputed is false
                ? initialized.Any(x => x.Member == name)
                // Its value comes from the members that it uses.
                : dataMember.IsAssignable is false || UsesParameter(record.BaseList) || initialized.Any(IsValueOfMember);

            bool UsesParameter(SyntaxNode? node) => Uses(node, name);

            static bool Uses(SyntaxNode? node, string name) => node?.DescendantNodesAndSelf().OfType<IdentifierNameSyntax>().Any(x => x.Identifier.ValueText == name) is true;

            bool IsValueOfMember((string Member, ExpressionSyntax) assigned) => assigned.Member != name && member.DeclaringSyntaxReferences.Any(x => Uses(x.GetSyntax(), assigned.Member));

            bool CanAssign(ExpressionSyntax method) => method switch
            {
                IdentifierNameSyntax x => IsInstanceMethod(x),
                MemberAccessExpressionSyntax { Expression: ThisExpressionSyntax or BaseExpressionSyntax } x => IsInstanceMethod(x.Name),
                _ => false
            };

            bool IsInstanceMethod(SimpleNameSyntax method) => namedTypeSymbol.GetMembersToObject().Any(x => x is IMethodSymbol { IsStatic: false } && x.Name == method.Identifier.ValueText);

            // The parameter has the same name, so the member needs `this`.
            bool AssignsMember(SyntaxNode node) => node.DescendantNodes().OfType<MemberAccessExpressionSyntax>().Any(x => x.Expression is ThisExpressionSyntax or BaseExpressionSyntax && x.Name.Identifier.ValueText == name);
        }

        // The compiler gives records a `Deconstruct` with the parameters of the primary constructor.
        bool IsPrimary(IMethodSymbol constructor) => namedTypeSymbol.GetMembers("Deconstruct")
            .OfType<IMethodSymbol>()
            .Any(x => x.Parameters.Select(y => y.Name).SequenceEqual(constructor.Parameters.Select(y => y.Name))
                      && x.Parameters.Select(y => y.Type).SequenceEqual(constructor.Parameters.Select(y => y.Type), SymbolEqualityComparer.Default));
    }

    private static IEnumerable<(IMethodSymbol Constructor, string Parameter)> PassedOn(IMethodSymbol constructor, string parameter, MarshallerOptions options)
    {
        return constructor.DeclaringSyntaxReferences
            .Select(x => x.GetSyntax())
            .SelectMany(x => x switch
            {
                ConstructorDeclarationSyntax { Initializer: { } y } => Parameters(y, y.ArgumentList),
                TypeDeclarationSyntax { BaseList: { } y } => y.Types.OfType<PrimaryConstructorBaseTypeSyntax>().SelectMany(z => Parameters(z, z.ArgumentList)),
                _ => Enumerable.Empty<(IMethodSymbol, string)>()
            });

        IEnumerable<(IMethodSymbol, string)> Parameters(SyntaxNode call, ArgumentListSyntax list) => options.CalledMethodOrNull(call) is { Parameters.IsEmpty: false } called
            ? list.Arguments
                .Select((x, i) => (Argument: x, Name: x.NameColon?.Name.Identifier.ValueText ?? called.Parameters[Math.Min(i, called.Parameters.Length - 1)].Name))
                .Where(x => x.Argument.Expression.DescendantNodesAndSelf().OfType<IdentifierNameSyntax>().Any(y => y.Identifier.ValueText == parameter))
                .Select(x => (called, x.Name))
            : Enumerable.Empty<(IMethodSymbol, string)>();
    }

    private static IEnumerable<(string Member, ExpressionSyntax Value)> AssignedMembers(IMethodSymbol constructor) =>
        constructor.DeclaringSyntaxReferences
            // Every part of a type can use the parameters of its primary constructor.
            .SelectMany(x => x.GetSyntax() is TypeDeclarationSyntax ? constructor.ContainingType.DeclaringSyntaxReferences : ImmutableArray.Create(x))
            .SelectMany(x => AssignedMembers(x.GetSyntax()));

    private static IEnumerable<(string Member, ExpressionSyntax Value)> AssignedMembers(SyntaxNode declaration)
    {
        return declaration switch
        {
            ConstructorDeclarationSyntax x => x.DescendantNodes().OfType<AssignmentExpressionSyntax>().SelectMany(y => Assigned(y.Left, y.Right)),
            TypeDeclarationSyntax x => x.Members.SelectMany(Initialized),
            _ => Enumerable.Empty<(string, ExpressionSyntax)>()
        };

        static IEnumerable<(string, ExpressionSyntax)> Assigned(ExpressionSyntax target, ExpressionSyntax value) => (target, value) switch
        {
            (TupleExpressionSyntax x, TupleExpressionSyntax y) => x.Arguments.Zip(y.Arguments, (a, b) => Assigned(a.Expression, b.Expression)).SelectMany(z => z),
            _ => AssignedMember(target) is { } member ? new[] { (member, value) } : Enumerable.Empty<(string, ExpressionSyntax)>()
        };

        static IEnumerable<(string, ExpressionSyntax)> Initialized(MemberDeclarationSyntax member) => member switch
        {
            PropertyDeclarationSyntax { Initializer: { } x } property => new[] { (property.Identifier.ValueText, x.Value) },
            FieldDeclarationSyntax field => field.Declaration.Variables.SelectMany(x => x.Initializer is { } y ? new[] { (x.Identifier.ValueText, y.Value) } : Enumerable.Empty<(string, ExpressionSyntax)>()),
            _ => Enumerable.Empty<(string, ExpressionSyntax)>()
        };

        static string? AssignedMember(ExpressionSyntax expression) => expression switch
        {
            IdentifierNameSyntax x => x.Identifier.ValueText,
            MemberAccessExpressionSyntax { Expression: ThisExpressionSyntax } x => x.Name.Identifier.ValueText,
            _ => null
        };
    }
}
