using DynamoDBGenerator.SourceGenerator.Extensions;
using DynamoDBGenerator.SourceGenerator.Types;
using Microsoft.CodeAnalysis;
using static DynamoDBGenerator.SourceGenerator.Constants.DynamoDBGenerator;

namespace DynamoDBGenerator.SourceGenerator.Generations.Marshalling;

internal static partial class Marshaller
{
    internal static class KeyMarshaller
    {
        private const string DictionaryName = "attributeValues";
        private const string EnforcePkReference = "isPartitionKey";
        private const string EnforceRkReference = "isRangeKey";

        private const string PkReference = "partitionKey";
        private const string RkReference = "rangeKey";

        private static IEnumerable<string> CreateAssignment(string validateReference, string keyReference,
            DynamoDbDataMember dataMember, MarshallerOptions options)
        {
            var member = dataMember.DataMember;
            var type = member.TypeIdentifier.UnannotatedString;
            var key = $@"{keyReference} is {type} value ? value : throw {ExceptionHelper.KeysInvalidArgumentExceptionMethod}(""{member.Name}"", ""{keyReference}"", {keyReference}, typeof({type}))";

            return $"if ({validateReference})".CreateScope(
                $@"{DictionaryName}.Add({dataMember.AttributeNameLiteral}, {InvokeMarshallerMethod(member.TypeIdentifier, key, $@"""{member.Name}""", options)});");
        }

        private static IEnumerable<string> MethodBody(ITypeSymbol typeSymbol, MarshallerOptions options)
        {
            var keySchemas = DynamoDbDataMember.GetKeySchemas(options.GetDynamoDbProperties(typeSymbol), options);
            if (keySchemas.Length is 0)
            {
                yield return @$"throw {ExceptionHelper.NoDynamoDBKeyAttributesExceptionMethod}(""{typeSymbol}"");";

                yield break;
            }

            yield return $"var {DictionaryName} = new {Constants.AWSSDKDynamoDBv2.AttributeValues}(2);";

            var switchBody = keySchemas
                .SelectMany(x => $"case {(x.IndexName is null ? "null" : @$"""{x.IndexName}""")}:"
                    .CreateScope(Assignments(EnforcePkReference, PkReference, x.PartitionKeys, options).Concat(Assignments(EnforceRkReference, RkReference, x.SortKeys, options)))
                    .Append("break;"))
                .Append($"default: throw {ExceptionHelper.MismatchedIndexNameExceptionMethod}(index);");

            foreach (var s in "switch (index)".CreateScope(switchBody))
                yield return s;

            yield return $"return {DictionaryName};";
        }

        internal static IEnumerable<string> CreateKeys(IEnumerable<DynamoDBMarshallerArguments> arguments, MarshallerOptions options) =>
            CodeFactory.Create(arguments.Select(x => x.EntityTypeSymbol), x => x.AnnotatedString, x => StaticAttributeValueDictionaryKeys(x, options));

        private static IEnumerable<string> Assignments(string validateReference, string keyReference, DynamoDbDataMember[] dataMembers, MarshallerOptions options) => dataMembers switch
        {
            { Length: 1 } => CreateAssignment(validateReference, keyReference, dataMembers[0], options),
            { Length: 0 } => $"if ({validateReference})".CreateScope(
                $"throw {ExceptionHelper.KeysValueWithNoCorrespondenceMethod}(\"{keyReference}\");"),
            _ => $"if ({validateReference})".CreateScope($"throw {ExceptionHelper.KeyHasSeveralAttributesExceptionMethod}(index, \"{keyReference}\");")
        };

        internal static IEnumerable<string> IndexKeyMarshallerRootSignature()
        {
            return
                $"public {Constants.DynamoDBGenerator.Marshaller.IndexKeyMarshallerInterface} IndexKeyMarshaller(string index)"
                    .CreateScope(
                        "global::System.ArgumentNullException.ThrowIfNull(index);",
                        $"return new {IndexKeyMarshallerImplementationTypeName}({KeysReference}, index);"
                    );
        }

        private const string PrimaryKeyMarshallerReference = "PrimaryKeyMarshaller";
        private const string KeysReference = "___keys___";

        public const string KeysDeclaration =
            $"private readonly global::System.Func<object?, object?, bool, bool, string?, {Constants.AWSSDKDynamoDBv2.AttributeValues}> {KeysReference};";

        public const string PrimaryKeyMarshallerDeclaration =
            $"public {Constants.DynamoDBGenerator.Marshaller.KeyMarshallerInterface} {PrimaryKeyMarshallerReference} {{ get; }}";

        internal static IEnumerable<string> ConstructorAssignments(TypeIdentifier typeIdentifier, MarshallerOptions options)
        {
            yield return $"{KeysReference} = (pk, rk, ipk, irk, index) => {options.NamespacePrefix}{ClassName}.{typeIdentifier.AnnotatedName}({MarshallerOptions.FieldReference}, pk, rk, ipk, irk, index);";
            yield return $"{PrimaryKeyMarshallerReference} = new {KeyMarshallerImplementationTypeName}({KeysReference});";
        }

        private static CodeFactory StaticAttributeValueDictionaryKeys(TypeIdentifier typeIdentifier, MarshallerOptions options)
        {
            var code =
                $"public static {Constants.AWSSDKDynamoDBv2.AttributeValues} {typeIdentifier.AnnotatedName}({options.FullName} {MarshallerOptions.ParamReference}, object? {PkReference}, object? {RkReference}, bool {EnforcePkReference}, bool {EnforceRkReference}, string? index)"
                    .CreateScope(MethodBody(typeIdentifier.TypeSymbol, options));

            return code.ToConversion();
        }
    }
}