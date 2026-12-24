**Use the low-level DynamoDB client without writing the mapping code by hand.**

Requires .NET 10. Install both packages:

```shell
dotnet add package DynamoDBGenerator
dotnet add package DynamoDBGenerator.SourceGenerator
```

Add `[DynamoDBMarshaller]` to a type, and a C# source generator writes the code at compile time:

```csharp
using DynamoDBGenerator.Attributes;

[DynamoDBMarshaller]
public partial record Person(string Id, string Name);

var item = Person.PersonMarshaller.Marshall(new Person("1", "John"));
Person person = Person.PersonMarshaller.Unmarshall(item);
```

See the [wiki](https://github.com/inputfalken/DynamoDB.SourceGenerator/wiki) for examples, supported types and configuration.

Upgrading from 2.x? Some changes only show in your items, so read [Migrate to 3.0.0](https://github.com/inputfalken/DynamoDB.SourceGenerator/wiki/Migrate-to-3.0.0) first.
