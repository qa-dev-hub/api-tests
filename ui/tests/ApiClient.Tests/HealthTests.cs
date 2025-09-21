using WireMock.Server;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using System;
using System.Net.Http;
using System.Threading.Tasks;
using NUnit.Framework;

public class HealthTests : IDisposable
{
    private readonly WireMockServer _server;
    private readonly ApiClient _client;

    public HealthTests()
    {
        _server = WireMockServer.Start();
        _server.Given(Request.Create().WithPath("/health").UsingGet())
               .RespondWith(Response.Create().WithStatusCode(200));

        var http = new HttpClient { BaseAddress = new Uri(_server.Urls[0]) };
        _client = new ApiClient(http);
    }

    [Test(Description = "Health returns true on 200")]
    public async Task Health_Ok() => Assert.That(await _client.HealthAsync());

    public void Dispose() => _server.Stop();
}
