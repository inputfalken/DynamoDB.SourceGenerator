#:package DynamoDBGenerator@$(PackageVersion)
#:property RestoreAdditionalProjectSources=../nupkgs

using DynamoDBGenerator.Attributes;

var person = new Person("1", "John");

return Person.PersonMarshaller.Unmarshall(Person.PersonMarshaller.Marshall(person)) == person ? 0 : 1;

[DynamoDBMarshaller]
public partial record Person(string Id, string Name);
