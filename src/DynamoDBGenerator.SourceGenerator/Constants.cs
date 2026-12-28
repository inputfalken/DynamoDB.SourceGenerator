namespace DynamoDBGenerator.SourceGenerator;

internal static class Constants
{
    public static class DynamoDBGenerator
    {
        public static class Attribute
        {
            public const string DynamoDBMarshallerConstructor = "DynamoDBMarshallerConstructorAttribute";
            public const string DynamoDBMarshaller = "DynamoDBMarshallerAttribute";
            public const string DynamoDbMarshallerOptions = "DynamoDbMarshallerOptionsAttribute";

            public static class DynamoDBMarshallerArgument
            {
                public const string EntityType = "EntityType";
                public const string AccessName = "AccessName";
                public const string ArgumentType = "ArgumentType";
            }
            public static class DynamoDbMarshallerOptionsArgument
            {
                public const string Converters = "Converters";
                public const string EnumConversionStrategy = "EnumConversion";
                
                public static class ConversionStrategy
                {
                    public const int Number = 1;
                    public const int Name = 2;
                    public const int NameCI = 3;
                    public const int LowerCase = 4;
                    public const int UpperCase = 5;
                }
            }
        }

        public const string AssemblyName = "DynamoDBGenerator";
        public const string DynamoDBMarshallerFullname = $"{Namespace.AttributesFullName}.{Attribute.DynamoDBMarshaller}";

        public const string DynamoDBConverterFullName = $"{AssemblyName}.{Namespace.Options}.{Converter.AttributeValueConverters}";

        public static class Namespace
        {
            public const string Root = AssemblyName;
            public const string Attributes = "Attributes";
            public const string AttributesFullName = $"{AssemblyName}.{Attributes}";
            public const string InternalFullName = $"{AssemblyName}.Internal";
            public const string Converters = "Converters";
            public const string Options = "Options";
        }
        public static class Converter
        {
            public const string AttributeValueConverters = "AttributeValueConverters";
            public const string ReferenceType = "IReferenceTypeConverter";
            public const string ValueType = "IValueTypeConverter";
        }

        public static class Marshaller
        {
            public const string KeyMarshallerInterface = $"global::{Namespace.Root}.IDynamoDBKeyMarshaller";
            public const string Interface = $"global::{Namespace.Root}.IDynamoDBMarshaller";
            public const string IndexKeyMarshallerInterface = $"global::{Namespace.Root}.IDynamoDBIndexKeyMarshaller";

            public const string AttributeExpressionNameTrackerInterface = $"global::{Namespace.Root}.IAttributeExpressionNameTracker";
            public const string AttributeExpressionNameTrackerMethodName = "AttributeExpressionNameTracker";

            public const string AttributeExpressionValueTrackerInterface = $"global::{Namespace.Root}.IAttributeExpressionValueTracker";
            public const string AttributeExpressionValueTrackerMethodName = "AttributeExpressionValueTracker";

            public const string AttributeExpressionNameTrackerInterfaceAccessedNames = "AccessedNames";
            public const string AttributeExpressionNameTrackerInterfacePartitionKey = "PartitionKey";
            public const string AttributeExpressionNameTrackerInterfaceRangeKey = "RangeKey";
            public const string AttributeExpressionValueTrackerAccessedValues = "AccessedValues";

            public const string UnmarshalMethodName = "Unmarshall";
            public const string MarshallMethodName = "Marshall";
        }


        public const string KeyMarshallerImplementationTypeName = $"global::{Namespace.InternalFullName}.DynamoDBKeyMarshallerDelegator";
        public const string IndexKeyMarshallerImplementationTypeName = $"global::{Namespace.InternalFullName}.IndexDynamoDBMarshallerDelegator";
        public const string DistinctNamesTypeName = $"global::{Namespace.InternalFullName}.DistinctNames";

        
        public static class AttributeValueUtilityFactory
        {
            public const string ClassName = $"global::{Namespace.InternalFullName}.MarshallHelper";
            public const string ToAttributeValue = $"{ClassName}.ToAttributeValue";
            public const string Null = $"{ClassName}.Null";
            public const string Write = $"{ClassName}.Write";
            public const string ToList = $"{ClassName}.ToList";
            public const string ToArray = $"{ClassName}.ToArray";
            public const string FromEnumerable = $"{ClassName}.FromEnumerable";
            public const string FromList = $"{ClassName}.FromList";
            public const string FromDictionary = $"{ClassName}.FromDictionary";
            public const string ToDictionary = $"{ClassName}.ToDictionary";
            public const string ToLookup = $"{ClassName}.ToLookup";
            public const string FromLookup = $"{ClassName}.FromLookup";
            public const string FromStringSet = $"{ClassName}.FromStringSet";
            public const string FromNumberSet = $"{ClassName}.FromNumberSet";
            public const string FromNullableNumberSet = $"{ClassName}.FromNullableNumberSet";
            public const string GetAttributeValueOrNull = $"{ClassName}.GetAttributeValueOrNull";
            public const string GetMapOrNull = $"{ClassName}.GetMapOrNull";
            public const string IsNullOrEmpty = $"{ClassName}.IsNullOrEmpty";
            public const string GetMap = $"{ClassName}.GetMap";
            public const string CreateValuePlaceholders = $"{ClassName}.CreateValuePlaceholders";
            public const string UsedNames = $"{ClassName}.UsedNames";
            public const string ValuesOfNull = $"{ClassName}.ValuesOfNull";
            public const string FromNumber = $"{ClassName}.FromNumber";
            public const string ToEnumFromNumber = $"{ClassName}.ToEnumFromNumber";
            public const string ToEnumFromName = $"{ClassName}.ToEnumFromName";
        }
        public static class ExceptionHelper
        {
            private const string ExceptionHelperClass = $"global::{Namespace.InternalFullName}.ExceptionHelper";
            public const string NullExceptionMethod = $"{ExceptionHelperClass}.NotNull";
            public const string NotReadableExceptionMethod = $"{ExceptionHelperClass}.NotReadable";
            public const string ExpressionArgumentNullExceptionMethod = $"{ExceptionHelperClass}.ExpressionArgumentNotNull";
            public const string KeysInvalidArgumentExceptionMethod = $"{ExceptionHelperClass}.KeysInvalidArgument";
            public const string KeysValueWithNoCorrespondenceMethod = $"{ExceptionHelperClass}.KeysValueWithNoCorrespondence";
            public const string KeyHasSeveralAttributesExceptionMethod = $"{ExceptionHelperClass}.KeyHasSeveralAttributes";
            public const string MismatchedIndexNameExceptionMethod = $"{ExceptionHelperClass}.MismatchedIndex";
            public const string NoDynamoDBKeyAttributesExceptionMethod = $"{ExceptionHelperClass}.NoDynamoDBAttributes";
            public const string NoPartitionKeyExceptionMethod = $"{ExceptionHelperClass}.NoPartitionKey";
        }


    }

    public static class AWSSDKDynamoDBv2
    {
        public const string AttributeValue = $"global::{Namespace.ModelFullName}.AttributeValue";
        public const string AttributeValues = $"global::System.Collections.Generic.Dictionary<string, {AttributeValue}>";
        public const string AssemblyName = "AWSSDK.DynamoDBv2";

        public static class Namespace
        {
            public const string Model = "Model";
            public const string ModelFullName = $"Amazon.DynamoDBv2.{Model}";
        }

        public static class Attribute
        {
            public const string DynamoDBIgnore = "DynamoDBIgnoreAttribute";
            public const string IndexNamesArgument = "IndexNames";
            public const string DynamoDBHashKey = "DynamoDBHashKeyAttribute";
            public const string DynamoDBRangeKey = "DynamoDBRangeKeyAttribute";
            public const string DynamoDBProperty = "DynamoDBPropertyAttribute";
            public const string DynamoDBLocalSecondaryIndexRangeKey = "DynamoDBLocalSecondaryIndexRangeKeyAttribute";
            public const string DynamoDBGlobalSecondaryIndexHashKey = "DynamoDBGlobalSecondaryIndexHashKeyAttribute";
            public const string DynamoDBGlobalSecondaryIndexRangeKey = "DynamoDBGlobalSecondaryIndexRangeKeyAttribute";
            public const string AttributeNameArgument = "AttributeName";
            public const string ConverterArgument = "Converter";
            public const string StoreAsEpochArgument = "StoreAsEpoch";
            public const string StoreAsEpochLongArgument = "StoreAsEpochLong";
        }

    }

    public const string NewLine = @"
";
}
