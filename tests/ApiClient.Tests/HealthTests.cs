using NUnit.Framework;
using WireMock.Server;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using ApiClientLib;

namespace ApiClient.Tests;

[TestFixture]
public class HealthTests
{
    private WireMockServer _server = default!;
    private HttpApiClient _client = default!;

    [SetUp]
    public void Setup()
    {
        _server = WireMockServer.Start();
        var http = new HttpClient { BaseAddress = new Uri(_server.Urls[0]) };
        _client = new HttpApiClient(http);
    }

    [TearDown]
    public void Teardown() => _server.Dispose();

    [Test, Description("Health returns true on 200")]
    public async Task Health_Returns_True_On_200()
    {
        _server.Given(Request.Create().WithPath("/health").UsingGet())
               .RespondWith(Response.Create().WithStatusCode(200));

        Assert.That(await _client.HealthAsync());
    }
}
