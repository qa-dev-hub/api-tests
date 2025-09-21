using NUnit.Framework;
using RestSharp;
using FluentAssertions;
using System.Threading.Tasks;

namespace AcmeShop.ApiTests.Specs
{
    [TestFixture]
    [Category("API")]
    public class UserTests
    {
        private RestClient _client;

        [SetUp]
        public void Setup()
        {
            _client = new RestClient(ApiConfig.BaseUrl);
        }

        [Test]
        public async Task get_users_returns_list()
        {
            var request = new RestRequest("users", Method.Get);

            if (!string.IsNullOrEmpty(ApiConfig.ApiKey))
            {
                request.AddHeader("x-api-key", ApiConfig.ApiKey);
                // or request.AddHeader("x-api-key", ApiConfig.ApiKey); depending on API spec
            }

            var response = await _client.ExecuteAsync(request);

            response.StatusCode.Should().Be(System.Net.HttpStatusCode.OK);
            response.Content.Should().Contain("email");
        }
    }
}