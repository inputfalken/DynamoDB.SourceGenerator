using System.Net;
using System.Text;
using System.Text.Json;
using Amazon;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Runtime;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Exceptions;

namespace DynamoDBGenerator.SourceGenerator.Tests.DynamoDBDocumentTests.Deserialize;

// The setting is shared by the process.
[CollectionDefinition(nameof(InitializeCollectionsTests), DisableParallelization = true)]
[Collection(nameof(InitializeCollectionsTests))]
[DynamoDBMarshaller(EntityType = typeof(StoredCollections))]
[DynamoDBMarshaller(EntityType = typeof(StoredOptionals))]
public sealed partial class InitializeCollectionsTests : IDisposable
{
    private readonly bool _initializeCollections = AWSConfigs.InitializeCollections;

    public InitializeCollectionsTests() => AWSConfigs.InitializeCollections = true;

    public void Dispose() => AWSConfigs.InitializeCollections = _initializeCollections;

    public static TheoryData<string> Members => [.. typeof(StoredCollections).GetProperties().Select(x => x.Name)];

    public static TheoryData<string> OptionalMembers => ["List", "Array", "Sequence", "Set", "Numbers", "Dictionary", "Lookup", "Child"];

    [Theory]
    [MemberData(nameof(Members))]
    public async Task Unmarshall_StoredAsOtherType_ReportsMember(string name)
    {
        foreach (var stored in new[] { """{"S":"a"}""", """{"BOOL":false}""", """{"BS":["AQ=="]}""", name is "Map" or "Lookup" or "Child" ? """{"L":[]}""" : """{"M":{}}""" })
        {
            var item = await Read(name, stored);

            var act = () => StoredCollectionsMarshaller.Unmarshall(item);

            act.Should().Throw<DynamoDBMarshallingException>(stored).WithMessage("The stored value can not be converted*").Which.MemberName.Should().Be(name);
        }
    }

    [Theory]
    [MemberData(nameof(Members))]
    public async Task Unmarshall_StoredAsNull_ReportsMember(string name)
    {
        var item = await Read(name, """{"NULL":true}""");

        var act = () => StoredCollectionsMarshaller.Unmarshall(item);

        act.Should().Throw<DynamoDBMarshallingException>().WithMessage("The data member is not supposed to be null*").Which.MemberName.Should().Be(name);
    }

    [Theory]
    [MemberData(nameof(OptionalMembers))]
    public async Task Unmarshall_OptionalMember_ReadsNullAndReportsOtherType(string name)
    {
        var other = await Send(new() { [name] = """{"S":"a"}""" });

        var act = () => StoredOptionalsMarshaller.Unmarshall(other);

        act.Should().Throw<DynamoDBMarshallingException>().Which.MemberName.Should().Be(name);
        StoredOptionalsMarshaller.Unmarshall(await Send(new() { [name] = """{"NULL":true}""" })).Should().Be(new StoredOptionals());
    }

    [Fact]
    public async Task Unmarshall_LookupElementStoredAsOtherType_ReportsKey()
    {
        var item = await Read("Lookup", """{"M":{"a":{"S":"b"}}}""");

        var act = () => StoredCollectionsMarshaller.Unmarshall(item);

        act.Should().Throw<DynamoDBMarshallingException>().Which.MemberName.Should().Be("Lookup[a]");
    }

    [Fact]
    public async Task Unmarshall_StoredAsEmpty_IsEmpty() => AssertEmpty(StoredCollectionsMarshaller.Unmarshall(await Read()));

    [Fact]
    public void Unmarshall_EmptyCreatedByHand_IsEmpty() => AssertEmpty(StoredCollectionsMarshaller.Unmarshall(new Dictionary<string, AttributeValue>
    {
        ["List"] = new() { L = [] },
        ["Array"] = new() { L = [] },
        ["Sequence"] = new() { L = [] },
        ["Texts"] = new() { SS = [] },
        ["Numbers"] = new() { NS = [] },
        ["Map"] = new() { M = [] },
        ["Lookup"] = new() { M = new() { ["a"] = new() { L = [] } } },
        ["Child"] = new() { M = [] }
    }));

    [Fact]
    public async Task Marshall_Empty_SendsType()
    {
        using var handler = new StubHandler("{}");
        using var client = CreateClient(handler);

        await client.PutItemAsync(
            "table",
            StoredCollectionsMarshaller.Marshall(new StoredCollections([], [], Enumerable.Range(0, 1).Where(x => x > 0).Select(x => $"{x}"), ["a"], [1], [], Array.Empty<string>().ToLookup(x => x), new StoredChild(null))),
            TestContext.Current.CancellationToken
        );

        using var request = JsonDocument.Parse(handler.Request);
        request.RootElement.GetProperty("Item").EnumerateObject().Select(x => $"{x.Name} {x.Value.GetRawText()}").Should().BeEquivalentTo(
            """List {"L":[]}""",
            """Array {"L":[]}""",
            """Sequence {"L":[]}""",
            """Texts {"SS":["a"]}""",
            """Numbers {"NS":["1"]}""",
            """Map {"M":{}}""",
            """Lookup {"M":{}}""",
            """Child {"M":{}}"""
        );
    }

    private static void AssertEmpty(StoredCollections actual)
    {
        actual.List.Should().BeEmpty();
        actual.Array.Should().BeEmpty();
        actual.Sequence.Should().BeEmpty();
        actual.Texts.Should().BeEmpty();
        actual.Numbers.Should().BeEmpty();
        actual.Map.Should().BeEmpty();
        actual.Lookup.Should().BeEmpty();
        actual.Child.Should().Be(new StoredChild(null));
    }

    private static async Task<Dictionary<string, AttributeValue>> Read(string? name = null, string? stored = null)
    {
        var attributes = new Dictionary<string, string>
        {
            ["List"] = """{"L":[]}""",
            ["Array"] = """{"L":[]}""",
            ["Sequence"] = """{"L":[]}""",
            ["Texts"] = """{"SS":[]}""",
            ["Numbers"] = """{"NS":[]}""",
            ["Map"] = """{"M":{}}""",
            ["Lookup"] = """{"M":{"a":{"L":[]}}}""",
            ["Child"] = """{"M":{}}"""
        };
        if (name is not null && stored is not null)
            attributes[name] = stored;

        return await Send(attributes);
    }

    private static async Task<Dictionary<string, AttributeValue>> Send(Dictionary<string, string> attributes)
    {
        using var handler = new StubHandler("""{"Item":{""" + string.Join(',', attributes.Select(x => $"\"{x.Key}\":{x.Value}")) + "}}");
        using var client = CreateClient(handler);

        return (await client.GetItemAsync("table", new() { ["Id"] = new() { S = "1" } }, TestContext.Current.CancellationToken)).Item;
    }

    private static AmazonDynamoDBClient CreateClient(StubHandler handler) => new(
        new BasicAWSCredentials("fake", "fake"),
        new AmazonDynamoDBConfig { ServiceURL = "http://localhost", HttpClientFactory = new StubFactory(handler) }
    );

    private sealed class StubFactory(StubHandler handler) : HttpClientFactory
    {
        public override HttpClient CreateHttpClient(IClientConfig clientConfig) => new(handler, disposeHandler: false);

        public override bool UseSDKHttpClientCaching(IClientConfig clientConfig) => false;
    }

    private sealed class StubHandler(string body) : HttpMessageHandler
    {
        public string Request { get; private set; } = "";

        protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
        {
            Request = request.Content is { } content ? await content.ReadAsStringAsync(cancellationToken) : "";

            return new HttpResponseMessage(HttpStatusCode.OK) { Content = new StringContent(body, Encoding.UTF8, "application/x-amz-json-1.0") };
        }
    }
}

public record StoredCollections(
    List<string> List,
    string[] Array,
    IEnumerable<string> Sequence,
    HashSet<string> Texts,
    SortedSet<int> Numbers,
    Dictionary<string, string> Map,
    ILookup<string, string> Lookup,
    StoredChild Child
);

public record StoredChild(string? Name);
