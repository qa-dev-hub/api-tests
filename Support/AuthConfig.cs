using System;

namespace AcmeShop.ApiTests
{
    public static class AuthConfig
    {
        // e.g., "https://api.example.com/"
        public static string BaseUrl =>
            Environment.GetEnvironmentVariable("API_BASE_URL") ?? "https://reqres.in/api/";

        // e.g., "login", "auth/token", etc.
        public static string LoginPath =>
            Environment.GetEnvironmentVariable("API_LOGIN_PATH") ?? "login";

        // Credentials for password grant
        public static string Username =>
            Environment.GetEnvironmentVariable("API_USERNAME") ?? "";

        public static string Password =>
            Environment.GetEnvironmentVariable("API_PASSWORD") ?? "";

        // If your API expects a non-Bearer header (e.g., x-api-key), flip the usage in tests accordingly
        public static string ApiKey =>
            Environment.GetEnvironmentVariable("API_KEY") ?? "";

        // Name of the header for API key-based auth, if used (defaults to Authorization: Bearer)
        public static string ApiKeyHeaderName =>
            Environment.GetEnvironmentVariable("API_KEY_HEADER") ?? "Authorization";
    }
}
