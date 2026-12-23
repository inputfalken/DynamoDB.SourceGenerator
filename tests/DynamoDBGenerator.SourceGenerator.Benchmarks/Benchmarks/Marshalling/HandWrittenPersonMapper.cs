using System.Globalization;
using Amazon.DynamoDBv2.Model;
using DynamoDBGenerator.SourceGenerator.Benchmarks.Models;

namespace DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling;

internal static class HandWrittenPersonMapper
{
    public static Dictionary<string, AttributeValue> Marshall(Person person)
    {
        var item = new Dictionary<string, AttributeValue>(capacity: 11)
        {
            [nameof(Person.Id)] = new() { S = person.Id },
            [nameof(Person.Strings)] = new() { L = person.Strings.ConvertAll(x => new AttributeValue { S = x }) },
            [nameof(Person.Numbers)] = new() { L = person.Numbers.ConvertAll(x => new AttributeValue { N = x.ToString(CultureInfo.InvariantCulture) }) },
            [nameof(Person.Neighbours)] = FromPeople(person.Neighbours),
            [nameof(Person.Firstname)] = new() { S = person.Firstname },
            [nameof(Person.Lastname)] = new() { S = person.Lastname },
            [nameof(Person.BirthDate)] = FromDateTime(person.BirthDate),
            [nameof(Person.UpdatedAt)] = FromDateTime(person.UpdatedAt),
            [nameof(Person.InsertedAt)] = FromDateTime(person.InsertedAt),
            [nameof(Person.Address)] = new() { M = FromAddress(person.Address) }
        };

        if (person.DeletedAt is { } deletedAt)
            item[nameof(Person.DeletedAt)] = FromDateTime(deletedAt);

        return item;
    }

    public static Person Unmarshall(Dictionary<string, AttributeValue> item) => new()
    {
        Id = item[nameof(Person.Id)].S,
        Strings = item[nameof(Person.Strings)].L.ConvertAll(x => x.S),
        Numbers = item[nameof(Person.Numbers)].L.ConvertAll(x => int.Parse(x.N, CultureInfo.InvariantCulture)),
        Neighbours = ToPeople(item[nameof(Person.Neighbours)]),
        Firstname = item[nameof(Person.Firstname)].S,
        Lastname = item[nameof(Person.Lastname)].S,
        BirthDate = ToDateTime(item[nameof(Person.BirthDate)]),
        UpdatedAt = ToDateTime(item[nameof(Person.UpdatedAt)]),
        InsertedAt = ToDateTime(item[nameof(Person.InsertedAt)]),
        DeletedAt = item.TryGetValue(nameof(Person.DeletedAt), out var deletedAt) ? ToDateTime(deletedAt) : null,
        Address = ToAddress(item[nameof(Person.Address)].M)
    };

    private static Dictionary<string, AttributeValue> FromAddress(Address address)
    {
        var item = new Dictionary<string, AttributeValue>(capacity: 4)
        {
            [nameof(Address.Id)] = new() { S = address.Id },
            [nameof(Address.PostalCode)] = new()
            {
                M = new Dictionary<string, AttributeValue>(capacity: 2)
                {
                    [nameof(PostalCode.ZipCode)] = new() { S = address.PostalCode.ZipCode },
                    [nameof(PostalCode.Town)] = new() { S = address.PostalCode.Town }
                }
            },
            [nameof(Address.Neighbours)] = FromPeople(address.Neighbours)
        };

        if (address.Street is not null)
            item[nameof(Address.Street)] = new AttributeValue { S = address.Street };

        return item;
    }

    private static Address ToAddress(Dictionary<string, AttributeValue> item) => new()
    {
        Id = item[nameof(Address.Id)].S,
        Street = item.TryGetValue(nameof(Address.Street), out var street) ? street.S : null,
        PostalCode = new PostalCode
        {
            ZipCode = item[nameof(Address.PostalCode)].M[nameof(PostalCode.ZipCode)].S,
            Town = item[nameof(Address.PostalCode)].M[nameof(PostalCode.Town)].S
        },
        Neighbours = ToPeople(item[nameof(Address.Neighbours)])
    };

    private static AttributeValue FromPeople(List<Person> people) => new() { L = people.ConvertAll(x => new AttributeValue { M = Marshall(x) }) };

    private static List<Person> ToPeople(AttributeValue value) => value.L.ConvertAll(x => Unmarshall(x.M));

    private static AttributeValue FromDateTime(DateTime value) => new() { S = value.ToString("O", CultureInfo.InvariantCulture) };

    private static DateTime ToDateTime(AttributeValue value) => DateTime.Parse(value.S, CultureInfo.InvariantCulture, DateTimeStyles.RoundtripKind);
}
