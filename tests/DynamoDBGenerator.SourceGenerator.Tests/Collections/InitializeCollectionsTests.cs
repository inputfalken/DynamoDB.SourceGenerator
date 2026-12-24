using System.Net;
using System.Text;
using System.Text.Json;
using Amazon;
using Amazon.DynamoDBv2;
using Amazon.DynamoDBv2.Model;
using Amazon.Runtime;
using DynamoDBGenerator.Attributes;
using DynamoDBGenerator.Exceptions;

namespace DynamoDBGenerator.SourceGenerator.Tests.Collections;

// The setting is shared by the process.
[CollectionDefinition(nameof(InitializeCollectionsTests), DisableParallelization = true)]
[Collection(nameof(InitializeCollectionsTests))]
[DynamoDBMarshaller(EntityType = typeof(Required))]
[DynamoDBMarshaller(EntityType = typeof(Optional))]
public sealed partial class InitializeCollectionsTests : IDisposable
{
    private readonly bool _initializeCollections = AWSConfigs.InitializeCollections;

    public InitializeCollectionsTests() => AWSConfigs.InitializeCollections = true;

    public void Dispose() => AWSConfigs.InitializeCollections = _initializeCollections;

    private static readonly string[] Members = ["List", "Array", "Sequence", "Texts", "Numbers", "Map", "Lookup", "Child"];

    public static TheoryData<string> MemberNames => [.. Members];

    public static MatrixTheoryData<string, string> MembersStoredAsOtherTypes =>
        new(Members, ["""{"S":"a"}""", """{"BOOL":false}""", """{"BS":["AQ=="]}"""]);

    [Theory]
    [MemberData(nameof(MembersStoredAsOtherTypes))]
    [InlineData("List", """{"M":{}}""")]
    [InlineData("Array", """{"M":{}}""")]
    [InlineData("Sequence", """{"M":{}}""")]
    [InlineData("Texts", """{"M":{}}""")]
    [InlineData("Numbers", """{"M":{}}""")]
    [InlineData("Map", """{"L":[]}""")]
    [InlineData("Lookup", """{"L":[]}""")]
    [InlineData("Child", """{"L":[]}""")]
    public async Task Unmarshall_StoredAsOtherType_ReportsMemberAsUnreadable(string name, string stored)
    {
        var item = await Get(name, stored);

        var required = () => RequiredMarshaller.Unmarshall(item);
        var optional = () => OptionalMarshaller.Unmarshall(item);

        required.Should().ThrowExactly<DynamoDBMarshallingException>().WithMessage("The stored value can not be converted*").Which.MemberName.Should().Be(name);
        optional.Should().ThrowExactly<DynamoDBMarshallingException>().WithMessage("The stored value can not be converted*").Which.MemberName.Should().Be(name);
    }

    [Theory]
    [MemberData(nameof(MemberNames))]
    public async Task Unmarshall_RequiredMemberStoredAsNull_ReportsMemberAsNull(string name)
    {
        var item = await Get(name, """{"NULL":true}""");

        var act = () => RequiredMarshaller.Unmarshall(item);

        act.Should().ThrowExactly<DynamoDBMarshallingException>().WithMessage("The data member is not supposed to be null*").Which.MemberName.Should().Be(name);
    }

    [Theory]
    [MemberData(nameof(MemberNames))]
    public async Task Unmarshall_OptionalMemberStoredAsNull_ReadsNull(string name) =>
        OptionalMarshaller.Unmarshall(await Get(name, """{"NULL":true}""")).Should().BeEquivalentTo(
            OptionalMarshaller.Unmarshall(await Get(name, null))
        );

    [Fact]
    public async Task Unmarshall_LookupGroupStoredAsOtherType_ReportsKeyAsUnreadable()
    {
        var item = await Get("Lookup", """{"M":{"a":{"S":"b"}}}""");

        var act = () => RequiredMarshaller.Unmarshall(item);

        act.Should().ThrowExactly<DynamoDBMarshallingException>().WithMessage("The stored value can not be converted*").Which.MemberName.Should().Be("Lookup[a]");
    }

    [Fact]
    public async Task Unmarshall_StoredAsEmpty_ReadsEmpty() =>
        RequiredMarshaller.Unmarshall(await Get("Lookup", """{"M":{"a":{"L":[]}}}""")).Should().BeEquivalentTo(Empty);

    [Fact]
    public void Unmarshall_EmptyCollectionsSetByHand_ReadsEmpty() =>
        RequiredMarshaller.Unmarshall(new()
        {
            ["List"] = new() { L = [] },
            ["Array"] = new() { L = [] },
            ["Sequence"] = new() { L = [] },
            ["Texts"] = new() { SS = [] },
            ["Numbers"] = new() { NS = [] },
            ["Map"] = new() { M = [] },
            ["Lookup"] = new() { M = new() { ["a"] = new() { L = [] } } },
            ["Child"] = new() { M = [] }
        }).Should().BeEquivalentTo(Empty);

    public static IEnumerable<TheoryDataRow<IEnumerable<string>>> EmptySequences =>
    [
        new(Enumerable.Range(0, 1).Where(x => x > 0).Select(x => $"{x}")) { Label = "Lazy" },
        new(new List<string>()) { Label = "List" }
    ];

    [Theory]
    [MemberData(nameof(EmptySequences))]
    public async Task Marshall_EmptyCollections_SendsTheirType(IEnumerable<string> sequence)
    {
        using var handler = new StubHandler("{}");
        using var client = CreateClient(handler);

        await client.PutItemAsync(
            "table",
            RequiredMarshaller.Marshall(Empty with { Sequence = sequence, Texts = ["a"], Numbers = [1] }),
            TestContext.Current.CancellationToken
        );

        using var request = JsonDocument.Parse(handler.Request);
        request.RootElement.GetProperty("Item").EnumerateObject().ToDictionary(x => x.Name, x => x.Value.GetRawText()).Should().BeEquivalentTo(new Dictionary<string, string>
        {
            ["List"] = """{"L":[]}""",
            ["Array"] = """{"L":[]}""",
            ["Sequence"] = """{"L":[]}""",
            ["Texts"] = """{"SS":["a"]}""",
            ["Numbers"] = """{"NS":["1"]}""",
            ["Map"] = """{"M":{}}""",
            ["Lookup"] = """{"M":{}}""",
            ["Child"] = """{"M":{}}"""
        });
    }

    private static Required Empty => new([], [], [], [], [], [], Array.Empty<string>().ToLookup(x => x), new(null));

    private static async Task<Dictionary<string, AttributeValue>> Get(string name, string? stored)
    {
        var attributes = new Dictionary<string, string?>
        {
            ["List"] = """{"L":[]}""",
            ["Array"] = """{"L":[]}""",
            ["Sequence"] = """{"L":[]}""",
            ["Texts"] = """{"SS":[]}""",
            ["Numbers"] = """{"NS":[]}""",
            ["Map"] = """{"M":{}}""",
            ["Lookup"] = """{"M":{}}""",
            ["Child"] = """{"M":{}}""",
            [name] = stored
        };
        using var handler = new StubHandler($$$"""{"Item":{{{{string.Join(',', attributes.Where(x => x.Value is not null).Select(x => $"\"{x.Key}\":{x.Value}"))}}}}}""");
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

    public sealed record Required(
        List<string> List,
        string[] Array,
        IEnumerable<string> Sequence,
        HashSet<string> Texts,
        SortedSet<int> Numbers,
        Dictionary<string, string> Map,
        ILookup<string, string> Lookup,
        Child Child
    );

    public sealed record Optional(
        List<string>? List,
        string[]? Array,
        IEnumerable<string>? Sequence,
        HashSet<string>? Texts,
        SortedSet<int>? Numbers,
        Dictionary<string, string>? Map,
        ILookup<string, string>? Lookup,
        Child? Child
    );

    public sealed record Child(string? Name);
}
