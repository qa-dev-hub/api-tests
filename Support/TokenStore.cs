namespace AcmeShop.ApiTests
{
    // Simple in-memory token cache for a single test run (process)
    public static class TokenStore
    {
        private static string? _token;
        public static bool HasToken => !string.IsNullOrWhiteSpace(_token);
        public static string? Token
        {
            get => _token;
            set => _token = value;
        }
    }
}
