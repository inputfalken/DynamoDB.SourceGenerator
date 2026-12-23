# DynamoDB.SourceGenerator

[![NuGet version](https://img.shields.io/nuget/v/DynamoDBGenerator?label=NuGet)](https://www.nuget.org/packages/DynamoDBGenerator)
[![NuGet downloads](https://img.shields.io/nuget/dt/DynamoDBGenerator?label=downloads)](https://www.nuget.org/packages/DynamoDBGenerator)
[![Build status](https://img.shields.io/github/actions/workflow/status/inputfalken/DynamoDB.SourceGenerator/dotnet.yml?branch=main&label=build)](https://github.com/inputfalken/DynamoDB.SourceGenerator/actions/workflows/dotnet.yml)
[![Benchmarks against the AWS SDK](https://img.shields.io/badge/benchmarks-vs_AWS_SDK-blue)](https://inputfalken.github.io/DynamoDB.SourceGenerator/)
[![License](https://img.shields.io/github/license/inputfalken/DynamoDB.SourceGenerator)](LICENSE)

**Use the low-level DynamoDB client without writing the mapping code by hand.** Add `[DynamoDBMarshaller]` to a type,
and a C# source generator writes the code at compile time:

```mermaid
flowchart LR
    type["[DynamoDBMarshaller]<br>record Person"] -->|generates| marshaller["Person.PersonMarshaller"]
    marshaller --> items["Marshall, Unmarshall<br>Save and load items"]
    marshaller --> expressions["ToAttributeExpression<br>Update and query"]
    marshaller --> keys["PrimaryKeyMarshaller, IndexKeyMarshaller<br>Create keys"]
```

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

## Example

```csharp
using Amazon.DynamoDBv2.DataModel;
using DynamoDBGenerator.Attributes;

[DynamoDBMarshaller]
public partial record Person([property: DynamoDBHashKey] string Id, string Name);
```

```csharp
using DynamoDBGenerator.Extensions;

var john = new Person("1", "John");

// Save and load
var item = Person.PersonMarshaller.Marshall(john); // { "Id": { "S": "1" }, "Name": { "S": "John" } }
var person = Person.PersonMarshaller.Unmarshall(item);

// Create a key
var key = Person.PersonMarshaller.PrimaryKeyMarshaller.PartitionKey("1"); // { "Id": { "S": "1" } }

// Write an update
var update = Person.PersonMarshaller.ToAttributeExpression(
    john,
    (db, arg) => $"SET {db.Name} = {arg.Name}" // SET #Name = :p1
);
```

The results fit directly into requests for `AmazonDynamoDBClient`, such as `PutItemRequest` and `UpdateItemRequest`.

## Documentation

The [wiki](https://github.com/inputfalken/DynamoDB.SourceGenerator/wiki) has diagrams and more examples:

| You want to | Read |
|---|---|
| Write updates, conditions and queries | [Expressions](https://github.com/inputfalken/DynamoDB.SourceGenerator/wiki/Expressions) |
| Create keys for tables and indexes | [Keys](https://github.com/inputfalken/DynamoDB.SourceGenerator/wiki/Keys) |
| See how types are stored | [Type mapping](https://github.com/inputfalken/DynamoDB.SourceGenerator/wiki/Type-mapping) |
| Store enums as names | [Configuration](https://github.com/inputfalken/DynamoDB.SourceGenerator/wiki/Configuration) |
| Support another type | [Custom converters](https://github.com/inputfalken/DynamoDB.SourceGenerator/wiki/Custom-converters) |

There are also complete [samples](samples).

## Performance

Converting items is about 8 times as fast as with `DynamoDBContext`, the object mapper in the AWS SDK. See the
[latest results](https://inputfalken.github.io/DynamoDB.SourceGenerator/) and
[how they are measured](tests/DynamoDBGenerator.SourceGenerator.Benchmarks).
