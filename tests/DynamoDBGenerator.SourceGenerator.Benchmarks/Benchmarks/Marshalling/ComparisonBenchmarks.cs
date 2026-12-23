using Amazon;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.DataModel;
using Amazon.DynamoDBv2.DocumentModel;
using Amazon.DynamoDBv2.Model;
using BenchmarkDotNet.Attributes;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.SourceGenerator.Benchmarks.Models;

namespace DynamoDBGenerator.SourceGenerator.Benchmarks.Benchmarks.Marshalling;

[DynamoDBMarshaller(EntityType = typeof(Person))]
public partial class ComparisonBenchmarks
{
    private readonly DynamoDBContext _context = new DynamoDBContextBuilder()
        .WithDynamoDBClient(() => new AmazonDynamoDBClient(RegionEndpoint.EUWest1))
        .ConfigureContext(x => x.Conversion = DynamoDBEntryConversion.V2)
        .Build();

    private readonly Person _person = CreatePerson([]);
    private readonly Person _large = CreatePerson([.. Enumerable.Range(0, 25).Select(_ => CreatePerson([]))]);

    private readonly Dictionary<string, AttributeValue> _personItem;
    private readonly Dictionary<string, AttributeValue> _largeItem;

    public ComparisonBenchmarks()
    {
        _personItem = Marshall_Person_DTO();
        _largeItem = Marshall_Large_Person_DTO();
    }

    [Benchmark]
    public Person Unmarshall_Person_DTO() => PersonMarshaller.Unmarshall(_personItem);

    [Benchmark]
    public Person HandWritten_Unmarshall_Person_DTO() => HandWrittenPersonMapper.Unmarshall(_personItem);

    [Benchmark]
    public Person Amazon_Unmarshall_Person_DTO() => _context.FromDocument<Person>(Document.FromAttributeMap(_personItem));

    [Benchmark]
    public Dictionary<string, AttributeValue> Marshall_Person_DTO() => PersonMarshaller.Marshall(_person);

    [Benchmark]
    public Dictionary<string, AttributeValue> HandWritten_Marshall_Person_DTO() => HandWrittenPersonMapper.Marshall(_person);

    [Benchmark]
    public Dictionary<string, AttributeValue> Amazon_Marshall_Person_DTO() => _context.ToDocument(_person).ToAttributeMap(DynamoDBEntryConversion.V2);

    [Benchmark]
    public Person Unmarshall_Large_Person_DTO() => PersonMarshaller.Unmarshall(_largeItem);

    [Benchmark]
    public Person HandWritten_Unmarshall_Large_Person_DTO() => HandWrittenPersonMapper.Unmarshall(_largeItem);

    [Benchmark]
    public Person Amazon_Unmarshall_Large_Person_DTO() => _context.FromDocument<Person>(Document.FromAttributeMap(_largeItem));

    [Benchmark]
    public Dictionary<string, AttributeValue> Marshall_Large_Person_DTO() => PersonMarshaller.Marshall(_large);

    [Benchmark]
    public Dictionary<string, AttributeValue> HandWritten_Marshall_Large_Person_DTO() => HandWrittenPersonMapper.Marshall(_large);

    [Benchmark]
    public Dictionary<string, AttributeValue> Amazon_Marshall_Large_Person_DTO() => _context.ToDocument(_large).ToAttributeMap(DynamoDBEntryConversion.V2);

    private static Person CreatePerson(List<Person> neighbours) => new()
    {
        Id = "Id8f6c1f0e-3b0c-4a59-9a43-5f6d2c1b7e90",
        Strings = ["Red", "Green", "Blue"],
        Numbers = [12, 123, 234],
        Neighbours = neighbours,
        Firstname = "Astrid",
        Lastname = "Lindgren",
        BirthDate = new DateTime(1990, 11, 14, 0, 0, 0, DateTimeKind.Utc),
        UpdatedAt = new DateTime(2026, 1, 2, 3, 4, 5, 678, DateTimeKind.Utc),
        InsertedAt = new DateTime(2025, 6, 7, 8, 9, 10, 123, DateTimeKind.Utc),
        DeletedAt = null,
        Address = new Address
        {
            Id = "Id1d2b7a64-90f1-4c3e-8b75-c2a9e4f60d18",
            Street = "Dalagatan 46",
            PostalCode = new PostalCode { ZipCode = "113 24", Town = "Stockholm" },
            Neighbours = []
        }
    };
}
