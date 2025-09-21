using System;

namespace AcmeShop.ApiTests
{
    public static class ApiConfig
    {
        public static string BaseUrl =>
            Environment.GetEnvironmentVariable("API_BASE_URL") ?? "https://reqres.in/api/";
        public static string ApiKey =>
            Environment.GetEnvironmentVariable("API_KEY") ?? "reqres-free-v1";
    }
}