using DynamoDBGenerator.SourceGenerator.Extensions;
using DynamoDBGenerator.SourceGenerator.Types;
using Microsoft.CodeAnalysis;
using static DynamoDBGenerator.SourceGenerator.Constants.DynamoDBGenerator;
namespace DynamoDBGenerator.SourceGenerator.Generations.Marshalling;

internal static partial class Marshaller
{
    private const string ClassName = "___AttributeValueMarshaller___";
    private const string DataMember = "dataMember";
    private const string DictionaryReference = "attributeValues";
    private const string ParamReference = "entity";

    internal static IEnumerable<string> CreateClass(DynamoDBMarshallerArguments[] arguments, MarshallerOptions options)
    {
        return $"file static class {ClassName}".CreateScope(TypeContent(arguments, options));
    }
    private static CodeFactory CreateDictionaryMethod(TypeIdentifier typeIdentifier, MarshallerOptions options)
    {
        var properties = options.GetDynamoDbProperties(typeIdentifier.TypeSymbol)
            .Select(x =>
            {
                var accessPattern = $"{ParamReference}.{x.DataMember.NameAsIdentifier}";

                var marshallerInvocation = InvokeMarshallerMethod(x.DataMember.TypeIdentifier, accessPattern, $"\"{x.DataMember.Name}\"", options);

                var assignment = x.DataMember.TypeIdentifier.IsSupposedToBeNull
                    ? $"if ({x.DataMember.NameAsLocalVariable} is not null)"
                        .CreateScope($"{DictionaryReference}[\"{x.AttributeName}\"] = {x.DataMember.NameAsLocalVariable};")
                        .Prepend($"var {x.DataMember.NameAsLocalVariable} = {marshallerInvocation};")
                    : new[] { $"{DictionaryReference}[\"{x.AttributeName}\"] = {marshallerInvocation};" };
                
                return (
                    dictionaryAssignment: assignment,
                    capacityTernary: x.DataMember.TypeIdentifier.IsSupposedToBeNull ? $"({accessPattern} is not null ? 1 : 0)" : "1",
                    x.DataMember
                );
            })
            .ToArray();

        var body = NullGuard(typeIdentifier)
            .Concat(InitializeDictionary(properties.Select(x => x.capacityTernary)))
            .Concat(properties.SelectMany(x => x.dictionaryAssignment))
            .Append($"return {DictionaryReference};");

        var code =
            CreateSignature($"Dictionary<string, {Constants.AWSSDKDynamoDBv2.AttributeValue}>", typeIdentifier, options)
                .CreateScope(body);

        return new CodeFactory(code, properties.Select(y => y.DataMember.TypeIdentifier));

    }

    private static IEnumerable<string> TypeContent(DynamoDBMarshallerArguments[] arguments, MarshallerOptions options)
    {
        var hashset = new HashSet<ITypeSymbol>(SymbolEqualityComparer.IncludeNullability);

        return arguments
            .SelectMany(x => new[] { x.EntityTypeSymbol, x.ArgumentType })
            .SelectMany(x => CodeFactory.Create(x, y => CreateMethod(y, options), hashset))
            .Concat(KeyMarshaller.CreateKeys(arguments, options));
    }
    private static CodeFactory CreateMethod(TypeIdentifier typeIdentifier, MarshallerOptions options)
    {
        if (options.TryWriteConversion(typeIdentifier.TypeSymbol, ParamReference) is {} conversion)
            return Method(conversion).ToConversion();

        return typeIdentifier switch
        {
            SingleGeneric x => Method(x.Type switch
            {
                SingleGeneric.SupportedType.Nullable => InvokeMarshallerMethod(x.T, $"{ParamReference}.Value", DataMember, options),
                SingleGeneric.SupportedType.Array => FromElements(AttributeValueUtilityFactory.FromArray, x.T),
                SingleGeneric.SupportedType.List => FromElements(AttributeValueUtilityFactory.FromList, x.T),
                SingleGeneric.SupportedType.IReadOnlyCollection
                    or SingleGeneric.SupportedType.IEnumerable
                    or SingleGeneric.SupportedType.ICollection => FromElements(AttributeValueUtilityFactory.FromEnumerable, x.T),
                SingleGeneric.SupportedType.Set when x.T.TypeSymbol.SpecialType is SpecialType.System_String
                    => $"{(x.T.IsSupposedToBeNull ? AttributeValueUtilityFactory.FromNullableStringSet : AttributeValueUtilityFactory.FromStringSet)}({ParamReference}, {DataMember})",
                SingleGeneric.SupportedType.Set when x.T.IsNumeric
                    => $"{(x.T.IsSupposedToBeNull ? AttributeValueUtilityFactory.FromNullableNumberSet : AttributeValueUtilityFactory.FromNumberSet)}({ParamReference}, {DataMember})",
                SingleGeneric.SupportedType.Set => throw new NotSupportedException($"'{x.TypeSymbol.ToDisplayString()}' is not supported, only sets of strings or numbers are"),
                _ => throw x.UncoveredConversionException()
            }).ToConversion(x.T),
            KeyValueGeneric {TKey.SpecialType: not SpecialType.System_String} x => throw new NotSupportedException($"'{x.TypeSymbol.ToDisplayString()}' is not supported, only string keys are"),
            KeyValueGeneric x => Method(x.Type switch
            {
                KeyValueGeneric.SupportedType.Dictionary => FromElements(AttributeValueUtilityFactory.FromDictionary, x.TValue),
                KeyValueGeneric.SupportedType.LookUp => FromElements(AttributeValueUtilityFactory.FromLookup, x.TValue),
                _ => throw x.UncoveredConversionException()
            }).ToConversion(x.TValue),
            UnknownType => CreateDictionaryMethod(typeIdentifier, options),
            _ => throw typeIdentifier.UncoveredConversionException()
        };

        IEnumerable<string> Method(string expression) =>
            CreateSignature(Constants.AWSSDKDynamoDBv2.AttributeValue, typeIdentifier, options).CreateScope(NullGuard(typeIdentifier).Append($"return {expression};"));

        string FromElements(string factoryMethod, TypeIdentifier element) =>
            $"{factoryMethod}({ParamReference}, {MarshallerOptions.ParamReference}, {DataMember}, static (a, o, d) => {InvokeMarshallerMethod(element, "a", "d", options, "o")}{(element.IsSupposedToBeNull ? $" ?? {AttributeValueUtilityFactory.Null}" : null)})";
    }

    private static IEnumerable<string> NullGuard(TypeIdentifier typeIdentifier) =>
        typeIdentifier.CanBeNull
            ? $"if ({ParamReference} is null)".CreateScope(typeIdentifier.ReturnNullOrThrow(DataMember))
            : Enumerable.Empty<string>();

    private static string CreateSignature(string returnType, TypeIdentifier typeIdentifier, MarshallerOptions options)
    {
        return $"public static {returnType}{(typeIdentifier.IsSupposedToBeNull ? '?' : null)} {typeIdentifier.AnnotatedName}({typeIdentifier.AnnotatedString} {ParamReference}, {options.FullName} {MarshallerOptions.ParamReference}, string? {DataMember} = null)";
    }

    private static IEnumerable<string> InitializeDictionary(IEnumerable<string> capacityCalculations)
    {
        var capacityCalculation = string.Join(" + ", capacityCalculations);
        if (capacityCalculation is "")
        {
            yield return $"var {DictionaryReference} = new Dictionary<string, {Constants.AWSSDKDynamoDBv2.AttributeValue}>(0);";
        }
        else
        {
            yield return $"var capacity = {capacityCalculation};";
            yield return $"var {DictionaryReference} = new Dictionary<string, {Constants.AWSSDKDynamoDBv2.AttributeValue}>(capacity);";
        }
    }

    internal static string InvokeMarshallerMethod(TypeIdentifier typeIdentifier, string parameterReference, string dataMember, MarshallerOptions options, string optionParam = MarshallerOptions.ParamReference)
    {
        var invocation = $"{options.QualifyWithNamespace(ClassName)}.{typeIdentifier.AnnotatedName}({parameterReference}, {optionParam}, {dataMember})";

        return options.IsUnknown(typeIdentifier) is false
            ? invocation
            : $"{AttributeValueUtilityFactory.ToAttributeValue}({invocation})";
    }

    internal static IEnumerable<string> RootSignature(TypeIdentifier typeIdentifier, MarshallerOptions options)
    {

        return $"public Dictionary<{nameof(String)}, {Constants.AWSSDKDynamoDBv2.AttributeValue}> {Constants.DynamoDBGenerator.Marshaller.MarshallMethodName}({typeIdentifier.AnnotatedString} {ParamReference})"
            .CreateScope(
                $"ArgumentNullException.ThrowIfNull({ParamReference});",
                $"return {options.QualifyWithNamespace(ClassName)}.{typeIdentifier.AnnotatedName}({ParamReference}, {MarshallerOptions.FieldReference});"
            );
    }
}
