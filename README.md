# DynamoDB.SourceGenerator

[![DynamoDBGenerator](https://img.shields.io/nuget/v/DynamoDBGenerator.svg?label=DynamoDBGenerator)](https://www.nuget.org/packages/DynamoDBGenerator)
[![DynamoDBGenerator.SourceGenerator](https://img.shields.io/nuget/v/DynamoDBGenerator.SourceGenerator.svg?label=DynamoDBGenerator.SourceGenerator)](https://www.nuget.org/packages/DynamoDBGenerator.SourceGenerator)

**Use the low-level DynamoDB client without writing the mapping code by hand.** Add an attribute to a type, and the C#
source generator writes the code at compile time.

```mermaid
flowchart LR
    Type["Your type"] -->|"[DynamoDBMarshaller]"| Marshaller["Generated marshaller"]
    Marshaller --> Items & Expressions & Keys
    Items & Expressions & Keys --> Client["DynamoDB client"]
```

| You want to                   | You call                                                      |
|-------------------------------|---------------------------------------------------------------|
| Turn an object into an item   | [`Marshall`](#write-and-read-items)                           |
| Turn an item into an object   | [`Unmarshall`](#write-and-read-items)                         |
| Write conditions and updates  | [`ToAttributeExpression`](#build-expressions)                 |
| Look up by table or index key | [`PrimaryKeyMarshaller`, `IndexKeyMarshaller`](#marshal-keys) |

The generated code uses no reflection, which makes it [fast](#performance) and a good fit for
[Native AOT](https://learn.microsoft.com/dotnet/core/deploying/native-aot/).

> [!TIP]
> Looking for a higher-level API with request builders? See [Dynatello](https://github.com/inputfalken/Dynatello), which
> is built on this library.

## Installation

Requires .NET 10. Install both packages:

```shell
dotnet add package DynamoDBGenerator
dotnet add package DynamoDBGenerator.SourceGenerator
```

## Getting started

Mark a `public partial` class, record or struct with `[DynamoDBMarshaller]`. Keys, attribute names and ignored members use
the attributes from the AWS SDK.

```csharp
using Amazon.DynamoDBv2.DataModel;
using DynamoDBGenerator.Attributes;

[DynamoDBMarshaller]
[DynamoDBMarshaller(AccessName = "UpdateEmail", ArgumentType = typeof((string Id, string Email)))]
public partial record Person(
    [property: DynamoDBHashKey("PK")] string Id,
    string Name,
    [property: DynamoDBProperty("Contact")] string Email
);
```

Each attribute generates a marshaller as a static property on the type:

| Option         | Purpose                                                  | Default                     |
|----------------|----------------------------------------------------------|-----------------------------|
| `AccessName`   | Name of the generated property                           | Type name + `Marshaller`    |
| `ArgumentType` | Input to your expressions, such as a named tuple         | The type being marshalled   |
| `EntityType`   | Type to marshal, when the attribute sits on another type | The type with the attribute |

### Write and read items

```csharp
var put = new PutItemRequest
{
    TableName = "People",
    Item = Person.PersonMarshaller.Marshall(new Person("1", "John", "john@example.com"))
};

var get = new GetItemRequest
{
    TableName = "People",
    Key = Person.PersonMarshaller.PrimaryKeyMarshaller.PartitionKey("1")
};

GetItemResponse response = await client.GetItemAsync(get);
Person person = Person.PersonMarshaller.Unmarshall(response.Item);
```

### Build expressions

`ToAttributeExpression` takes the argument followed by one or more expressions. In each, the first parameter refers to
attributes in the table and the second to values in your argument.

```csharp
using DynamoDBGenerator.Extensions;

var expression = Person.UpdateEmail.ToAttributeExpression(
    ("1", "new@example.com"),
    (db, arg) => $"{db.Id} = {arg.Id}",
    (db, arg) => $"SET {db.Email} = {arg.Email}"
);

var update = new UpdateItemRequest
{
    TableName = "People",
    Key = Person.UpdateEmail.PrimaryKeyMarshaller.PartitionKey("1"),
    ConditionExpression = expression.Expressions[0],
    UpdateExpression = expression.Expressions[1],
    ExpressionAttributeNames = expression.Names,
    ExpressionAttributeValues = expression.Values
};
```

### Marshal keys

Use `PrimaryKeyMarshaller` for the table and `IndexKeyMarshaller` for a global or local secondary index:

```csharp
[DynamoDBMarshaller]
public partial record Order(
    [property: DynamoDBHashKey] string Id,
    [property: DynamoDBGlobalSecondaryIndexHashKey("ByCustomer")] string CustomerId
);

var tableKey = Order.OrderMarshaller.PrimaryKeyMarshaller.PartitionKey("1");
var indexKey = Order.OrderMarshaller.IndexKeyMarshaller("ByCustomer").PartitionKey("42");
```

| Method             | Marshals           |
|--------------------|--------------------|
| `PartitionKey(pk)` | Only partition key |
| `RangeKey(rk)`     | Only range key     |
| `Keys(pk, rk)`     | Both keys          |

A value that does not have the type of the key property throws a `DynamoDBMarshallingException`.

## Type mapping

| .NET type                                                        | DynamoDB type                   |
|------------------------------------------------------------------|---------------------------------|
| `string`, `char`, `Guid`                                         | `S`                             |
| `DateTime`, `DateTimeOffset`, `DateOnly`, `TimeOnly`, `TimeSpan` | `S` (ISO 8601)                  |
| Integer types, `decimal`, `double`, `float`                      | `N`                             |
| Enums                                                            | `N`, or `S` [by choice](#enums) |
| `bool`                                                           | `BOOL`                          |
| `MemoryStream`                                                   | `B`                             |
| Arrays and collections, such as `List<T>` and `IEnumerable<T>`   | `L`                             |
| Sets of `string`, such as `HashSet<string>`                      | `SS`                            |
| Sets of numbers, such as `ISet<int>`                             | `NS`                            |
| Dictionaries and `ILookup<TKey, TElement>` with `string` keys    | `M`                             |
| Any other type, including tuples                                 | `M`                             |

### Nullability

[Nullable reference types](https://learn.microsoft.com/dotnet/csharp/nullable-references) decide what is required:

| Declaration                       | When the value is missing             |
|-----------------------------------|---------------------------------------|
| `string`                          | Throws `DynamoDBMarshallingException` |
| `string?`                         | `null`                                |
| `string` without nullable enabled | `null`                                |

> [!IMPORTANT]
> DynamoDB does not allow empty sets or sets containing `null`, so marshalling one throws. To store no values, make the
> set nullable and leave it `null`.

### Constructors

Items are read through object initializers or record constructors. To use a constructor on a class, mark it with
`[DynamoDBMarshallerConstructor]`.

## Configuration

`[DynamoDbMarshallerOptions]` applies to every marshaller declared on the same type.

### Enums

Enums are stored as numbers by default. Use `EnumConversion` to store names instead:

```csharp
[DynamoDbMarshallerOptions(EnumConversion = EnumConversion.Name)]
```

### Custom converters

Replace a default conversion, or add one for your own type, by implementing `IValueTypeConverter<T>` or
`IReferenceTypeConverter<T>` and exposing it from a converters class:

```csharp
public class UnixEpochDateTimeConverter : IValueTypeConverter<DateTime>
{
    // Return null when the value can't be read.
    public DateTime? Read(AttributeValue value) => long.TryParse(value.N, out var epoch)
        ? DateTimeOffset.FromUnixTimeSeconds(epoch).UtcDateTime
        : null;

    public AttributeValue Write(DateTime value) =>
        new() { N = new DateTimeOffset(value).ToUnixTimeSeconds().ToString() };
}

public class MyConverters : AttributeValueConverters
{
    public MyConverters() => DateTimeConverter = new UnixEpochDateTimeConverter();
}

[DynamoDbMarshallerOptions(Converters = typeof(MyConverters))]
[DynamoDBMarshaller]
public partial record Event([property: DynamoDBHashKey] string Id, DateTime Timestamp);
```

<details>
<summary>Converters with dependencies</summary>

If the converters class has constructor parameters, the marshaller becomes a method that takes the options. Call it once
and keep the result. If your type already has a member named `MarshallerOptions`, the options type is named
`GeneratedMarshallerOptions`:

```csharp
var marshaller = Event.EventMarshaller(new Event.MarshallerOptions(new MyConverters(dependency)));
```

</details>

## Performance

Compared with the object mapper in the AWS SDK, for a sample `Person` type:

| Operation | This library    | AWS SDK            |
|-----------|-----------------|--------------------|
| Read      | 656 ns, 696 B   | 4,929 ns, 10,041 B |
| Write     | 548 ns, 3,840 B | 4,397 ns, 12,084 B |

See the [benchmarks](tests/DynamoDBGenerator.SourceGenerator.Benchmarks) for the setup and how to run them.

## Samples

* [Requests and responses](samples/RequestAndResponseObjects)
* [Primary and index keys](samples/KeyConversion)
* [Constructors and initializers](samples/Initialisation)
* [Classes, records and structs](samples/TypeSupport)
* [Converters and enums](samples/Configuration)
