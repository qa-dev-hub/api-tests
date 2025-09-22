using NUnit.Framework;
using WireMock.Server;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using ApiClientLib;

namespace ApiClient.Tests;

[TestFixture]
public class LoginTests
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

    [Test, Description("Login returns token string on 200")]
    public async Task Login_Returns_Token()
    {
        _server.Given(Request.Create().WithPath("/auth/login").UsingPost())
               .RespondWith(Response.Create().WithStatusCode(200).WithBody("fake-token-123"));

        var token = await _client.LoginAsync("/auth/login", "user", "pass");
        Assert.That(token, Is.EqualTo("fake-token-123"));
    }

    [Test, Description("Login throws on 401")]
    public void Login_Throws_On_401()
    {
        _server.Given(Request.Create().WithPath("/auth/login").UsingPost())
               .RespondWith(Response.Create().WithStatusCode(401));

        Assert.ThrowsAsync<HttpRequestException>(async () =>
            await _client.LoginAsync("/auth/login", "bad", "creds"));
    }
}
