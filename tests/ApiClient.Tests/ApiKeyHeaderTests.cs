using NUnit.Framework;
using WireMock.Server;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using ApiClientLib;

namespace ApiClient.Tests;

[TestFixture]
public class ApiKeyHeaderTests
{
    private WireMockServer _server = default!;
    private HttpApiClient _client = default!;
    private const string Header = "X-API-Key";
    private const string Key = "k-123";

    [SetUp]
    public void Setup()
    {
        _server = WireMockServer.Start();
        var http = new HttpClient { BaseAddress = new Uri(_server.Urls[0]) };
        _client = new HttpApiClient(http);
    }

    [TearDown]
    public void Teardown() => _server.Dispose();

    [Test, Description("Sends API key header")]
    public async Task Sends_Api_Key_Header()
    {
        _server.Given(Request.Create().WithPath("/secure").UsingGet()
                              .WithHeader(Header, Key))
               .RespondWith(Response.Create().WithStatusCode(200));

        var res = await _client.GetWithApiKeyAsync("/secure", Header, Key);
        Assert.That((int)res.StatusCode, Is.EqualTo(200));
    }
}
