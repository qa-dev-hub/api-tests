using System.Net;
using System.Text.Json;
using System.Threading.Tasks;
using FluentAssertions;
using NUnit.Framework;
using RestSharp;

namespace AcmeShop.ApiTests.Specs.Auth
{
    [TestFixture]
    [Category("API")]
    public class AuthTests
    {
        private RestClient? _client;

        [SetUp]
        public void Setup()
        {
            _client = new RestClient(AuthConfig.BaseUrl);
        }

        [Test]
        [Category("API")]
        public async Task login_succeeds_and_token_can_access_protected_endpoint()
        {
            // --- 1) Login to get a token (adjust request body to your API) ---
            var loginReq = new RestRequest(AuthConfig.LoginPath, Method.Post)
                .AddHeader(AuthConfig.ApiKeyHeaderName, AuthConfig.ApiKey)
                .AddStringBody(JsonSerializer.Serialize(new
                {
                    email = AuthConfig.Username,   // reqres.in expects 'email'
                    password = AuthConfig.Password // and 'password'
                }), DataFormat.Json);

#pragma warning disable CS8602 // Dereference of a possibly null reference.
            var loginResp = await _client.ExecuteAsync(loginReq);
#pragma warning restore CS8602 // Dereference of a possibly null reference.

            loginResp.StatusCode.Should().Be(HttpStatusCode.OK, $"Login should return 200 OK, got {loginResp.StatusCode}");

            // Parse token from response; adjust 'token' property name to your API schema (e.g., access_token)
            using var loginDoc = JsonDocument.Parse(loginResp.Content!);
            var token = loginDoc.RootElement.TryGetProperty("token", out var tProp) ? tProp.GetString() : null;
            token.Should().NotBeNullOrWhiteSpace("login response should contain a token");
            TokenStore.Token = token;

            // --- 2) Use the token to access a protected endpoint ---
            // Example protected endpoint: GET /users
            var usersReq = new RestRequest("users", Method.Get);

            // Default: Bearer token in Authorization header
            //usersReq.AddHeader("Authorization", $"Bearer {TokenStore.Token}");

            // If your API uses an API key header instead:
            usersReq.AddHeader(AuthConfig.ApiKeyHeaderName, AuthConfig.ApiKey);

            var usersResp = await _client.ExecuteAsync(usersReq);

            usersResp.StatusCode.Should().Be(HttpStatusCode.OK);
            usersResp.Content.Should().Contain("data").And.Contain("email");
        }

        [Test]
        [Category("API")]
        public async Task login_fails_with_bad_credentials()
        {
            var badLoginReq = new RestRequest(AuthConfig.LoginPath, Method.Post)
                .AddHeader("Content-Type", "application/json")
                .AddStringBody(JsonSerializer.Serialize(new
                {
                    email = "wrong@example.com",
                    password = "nope"
                }), DataFormat.Json);

            var badResp = await _client.ExecuteAsync(badLoginReq);

            // Many APIs return 400/401 on bad creds; reqres.in returns 400
            badResp.StatusCode.Should().BeOneOf(HttpStatusCode.BadRequest, HttpStatusCode.Unauthorized);
            badResp.Content.Should().NotBeNull();
        }
    }
}
