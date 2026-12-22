**Use the low-level DynamoDB client without writing the mapping code by hand.**

Install both packages:

```shell
dotnet add package DynamoDBGenerator
dotnet add package DynamoDBGenerator.SourceGenerator
```

Add `[DynamoDBMarshaller]` to a type, and a C# source generator writes the code at compile time:

```csharp
[DynamoDBMarshaller]
public partial record Person(string Id, string Name);

var item = Person.PersonMarshaller.Marshall(new Person("1", "John"));
Person person = Person.PersonMarshaller.Unmarshall(item);
```

See the [README on GitHub](https://github.com/inputfalken/DynamoDB.SourceGenerator#readme) for examples, supported types
and configuration.
