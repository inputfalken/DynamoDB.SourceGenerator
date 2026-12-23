# DynamoDB.SourceGenerator

[![NuGet version](https://img.shields.io/nuget/v/DynamoDBGenerator?label=NuGet)](https://www.nuget.org/packages/DynamoDBGenerator)
[![NuGet downloads](https://img.shields.io/nuget/dt/DynamoDBGenerator?label=downloads)](https://www.nuget.org/packages/DynamoDBGenerator)
[![Build status](https://img.shields.io/github/actions/workflow/status/inputfalken/DynamoDB.SourceGenerator/dotnet.yml?branch=main&label=build)](https://github.com/inputfalken/DynamoDB.SourceGenerator/actions/workflows/dotnet.yml)
[![Benchmarks against the AWS SDK](https://img.shields.io/badge/benchmarks-vs_AWS_SDK-blue)](https://inputfalken.github.io/DynamoDB.SourceGenerator/)
[![License](https://img.shields.io/github/license/inputfalken/DynamoDB.SourceGenerator)](LICENSE)

**Use the low-level DynamoDB client without writing the mapping code by hand.** Add `[DynamoDBMarshaller]` to a type,
and a C# source generator writes the code at compile time:

```csharp
[DynamoDBMarshaller]
public partial record Person([property: DynamoDBHashKey] string Id, string Name);

var item = Person.PersonMarshaller.Marshall(new Person("1", "John"));
// { "Id": { "S": "1" }, "Name": { "S": "John" } }

Person person = Person.PersonMarshaller.Unmarshall(item);
```

| You want to                  | You use                                               |
|------------------------------|-------------------------------------------------------|
| Save and load items          | [`Marshall`, `Unmarshall`](#save-and-load-items)      |
| Write updates and conditions | [`ToAttributeExpression`](#update-items)              |
| Query a table or an index    | [`ToAttributeExpression`](#query-items)               |
| Create keys                  | [`PrimaryKeyMarshaller`, `IndexKeyMarshaller`](#keys) |
| Change how values are stored | [`DynamoDbMarshallerOptions`](#configuration)         |

The generated code uses no reflection, so it is [fast](#performance) and works with
[Native AOT](https://learn.microsoft.com/dotnet/core/deploying/native-aot/).

> [!TIP]
> Looking for a higher-level API with request builders? See [Dynatello](https://github.com/inputfalken/Dynatello), which
> is built on this library.

## Installation

Requires .NET 10 and version 4 of the AWS SDK for .NET. Install both packages:

```shell
dotnet add package DynamoDBGenerator
dotnet add package DynamoDBGenerator.SourceGenerator
```

Upgrading from 2.x? See [Migrate to 3.0.0](https://github.com/inputfalken/DynamoDB.SourceGenerator/wiki/Migrate-to-3.0.0).

## Getting started

Mark a top-level `public partial` class, record, struct or `record struct` with `[DynamoDBMarshaller]`
([sample](samples/TypeSupport)). Attributes from the AWS SDK describe its members:

```csharp
using Amazon.DynamoDBv2.DataModel;
using DynamoDBGenerator.Attributes;

[DynamoDBMarshaller]
public partial record Person(
    [property: DynamoDBHashKey("PK")] string Id,
    string Name,
    [property: DynamoDBProperty("Contact")] string Email
);
```

`[DynamoDBHashKey]` and `[DynamoDBRangeKey]` mark the key, `[DynamoDBProperty]` sets the name in the table and
`[DynamoDBIgnore]` leaves a member out. The examples below use the generated `Person.PersonMarshaller`.

### Save and load items

```csharp
using Amazon.DynamoDBv2;

var client = new AmazonDynamoDBClient();

var john = new Person("1", "John", "john@example.com");
await client.PutItemAsync("People", Person.PersonMarshaller.Marshall(john));

var key = Person.PersonMarshaller.PrimaryKeyMarshaller.PartitionKey("1");
var response = await client.GetItemAsync("People", key);
Person? person = response.IsItemSet ? Person.PersonMarshaller.Unmarshall(response.Item) : null;
```

### Update items

An update rarely needs the whole object. Add a marshaller to `Person` that takes only an email:

```csharp
[DynamoDBMarshaller(AccessName = "WithEmail", ArgumentType = typeof(string))]
```

`ToAttributeExpression` takes the email and one lambda per expression. Each lambda combines names in the table with
values from the argument:

```csharp
using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Extensions;

var update = Person.WithEmail.ToAttributeExpression(
    "new@example.com",
    (db, email) => $"SET {db.Email} = {email}", // SET #Contact = :p1
    (db, _) => $"attribute_exists({db.Id})"     // attribute_exists(#PK)
);

await client.UpdateItemAsync(new UpdateItemRequest
{
    TableName = "People",
    Key = key,
    UpdateExpression = update.Expressions[0],
    ConditionExpression = update.Expressions[1],
    ExpressionAttributeNames = update.Names,
    ExpressionAttributeValues = update.Values
});
```

Nested members work too: `db.Address.City` becomes `#Address.#City`. When no expression uses a value, leave out
`ExpressionAttributeValues`, because DynamoDB rejects an empty one.

A `null` in an expression is sent as the DynamoDB type `NULL`, so `SET` stores a `NULL` instead of removing the
attribute. To remove it, use `REMOVE {db.Email}`. To check that it is missing, use `attribute_not_exists({db.Email})`.

### Query items

The same marshaller can query a table or an index:

```csharp
var query = Person.WithEmail.ToAttributeExpression(
    "new@example.com",
    (db, email) => $"{db.Email} = {email}" // #Contact = :p1
);

var result = await client.QueryAsync(new QueryRequest
{
    TableName = "People",
    IndexName = "ByEmail",
    KeyConditionExpression = query.Expressions[0],
    ExpressionAttributeNames = query.Names,
    ExpressionAttributeValues = query.Values
});

var people = result.Items.Select(Person.PersonMarshaller.Unmarshall);
```

### Keys

`PrimaryKeyMarshaller` creates keys for a table, and `IndexKeyMarshaller("ByEmail")` for an index declared with
attributes such as `[DynamoDBGlobalSecondaryIndexHashKey("ByEmail")]` ([sample](samples/KeyConversion)). Both offer
`PartitionKey(pk)`, `RangeKey(rk)` and `Keys(pk, rk)`, which throw when a value has the wrong type.

## Type mapping

| .NET type                                                         | DynamoDB type                            |
|-------------------------------------------------------------------|------------------------------------------|
| `string`, `char`, `Guid`                                          | `S`                                      |
| `DateTime`, `DateTimeOffset`, `DateOnly`, `TimeOnly`, `TimeSpan`  | `S` (ISO 8601)                           |
| Integers up to 64 bits, `decimal`, `double`, `float`              | `N`                                      |
| Enums                                                             | `N`, or `S` if you [store names](#enums) |
| `bool`                                                            | `BOOL`                                   |
| `MemoryStream`                                                    | `B`                                      |
| Arrays, including `byte[]`, and `List<T>` with its interfaces     | `L`                                      |
| `HashSet<T>`, `SortedSet<T>`, `ISet<T>`, `IReadOnlySet<T>`        | `SS` for `string`, `NS` for numbers      |
| `Dictionary<string, T>` with its interfaces, `ILookup<string, T>` | `M`                                      |
| Your own types and tuples                                         | `M`                                      |

> [!NOTE]
> DynamoDB does not allow empty sets or sets containing `null`, so marshalling one throws. To store no values, make the
> set nullable and leave it `null`.

Other .NET types, such as `Uri` and `Queue<T>`, and classes that inherit a .NET collection give a build error until you
add a [custom converter](#custom-converters).

> [!WARNING]
> Moving from `DynamoDBContext`? By default it stores `bool` as `N`, `byte[]` as `B`, and lists of strings or numbers as
> sets. To read those items, add [custom converters](#custom-converters). `Converter` and `StoreAsEpoch` give a build
> error, and `[DynamoDBVersion]` only sets the name.

### Nullability

A member that can't be `null` is required. Without a value, it throws a `DynamoDBMarshallingException`:

| Declaration                                                                                                | Missing when reading | `null` when writing  |
|------------------------------------------------------------------------------------------------------------|----------------------|----------------------|
| `string`, `int`                                                                                            | Throws               | Throws               |
| `string?`, `int?`                                                                                          | `null`               | Left out of the item |
| `string` without [nullable reference types](https://learn.microsoft.com/dotnet/csharp/nullable-references) | `null`               | Left out of the item |

### Members and constructors

Every public property and field is written. A property without a public `set` or `init` is only read back when the
constructor sets it.

Records are created with their primary constructor, other types with an object initializer. To use another constructor,
mark it with `[DynamoDBMarshallerConstructor]` and assign each parameter directly, as in `Id = id;`
([sample](samples/Initialisation)).

## Configuration

A type can have several `[DynamoDBMarshaller]` attributes. Each generates a static property:

| Option         | Purpose                                                      | Default                     |
|----------------|--------------------------------------------------------------|-----------------------------|
| `AccessName`   | Name of the property                                         | `EntityType` + `Marshaller` |
| `ArgumentType` | Type of the values for your expressions, often a named tuple | `EntityType`                |
| `EntityType`   | Type to marshal, when it is not the type with the attribute  | The type with the attribute |

`[DynamoDbMarshallerOptions]` on a class or record applies to all its marshallers ([sample](samples/Configuration)).

### Enums

Enums are stored as numbers. Reading a number outside the range of the enum's underlying type throws. To store names,
set `EnumConversion` to `Name`, `LowerCaseName`, `UpperCaseName` or `CaseInsensitiveName`:

```csharp
[DynamoDbMarshallerOptions(EnumConversion = EnumConversion.Name)]
```

### Custom converters

To support another type, implement `IReferenceTypeConverter<T>` or `IValueTypeConverter<T>` and add it to a class that
inherits `AttributeValueConverters`:

```csharp
using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.Converters;
using DynamoDBGenerator.Options;

public class UriConverter : IReferenceTypeConverter<Uri>
{
    // Return null when the value can't be read.
    public Uri? Read(AttributeValue value) =>
        Uri.TryCreate(value.S, UriKind.Absolute, out var uri) ? uri : null;

    public AttributeValue Write(Uri value) => new() { S = value.AbsoluteUri };
}

public class MyConverters : AttributeValueConverters
{
    public UriConverter UriConverter { get; } = new();
}

[DynamoDbMarshallerOptions(Converters = typeof(MyConverters))]
[DynamoDBMarshaller]
public partial record Link([property: DynamoDBHashKey] string Id, Uri Target);
```

To replace a default instead, assign the inherited property in the constructor, such as `DateTimeConverter` to store
dates as numbers.

If `MyConverters` takes constructor parameters, the marshaller becomes a method. Call it once and keep the result:

```csharp
var marshaller = Link.LinkMarshaller(new Link.MarshallerOptions(new MyConverters(dependency)));
```

If your type already has a member named `MarshallerOptions`, use `GeneratedMarshallerOptions`. Other generated names that
are taken get the same prefix, such as `GeneratedLinkMarshaller`.

## Performance

Converting items is about 8 times as fast as with `DynamoDBContext`, the object mapper in the AWS SDK. See the
[latest results](https://inputfalken.github.io/DynamoDB.SourceGenerator/) and
[how they are measured](tests/DynamoDBGenerator.SourceGenerator.Benchmarks).
