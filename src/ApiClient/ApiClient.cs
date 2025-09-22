using System.Net.Http.Headers;
using System.Net.Http.Json;

namespace ApiClientLib;

public sealed class HttpApiClient(HttpClient http)
{
    private readonly HttpClient _http = http ?? throw new ArgumentNullException(nameof(http));

    public async Task<bool> HealthAsync(CancellationToken ct = default)
    {
        var res = await _http.GetAsync("/health", ct);
        return res.IsSuccessStatusCode;
    }

    public async Task<string> LoginAsync(string path, string user, string pass, CancellationToken ct = default)
    {
        var payload = new { username = user, password = pass };
        var res = await _http.PostAsJsonAsync(path, payload, ct);
        res.EnsureSuccessStatusCode();
        var token = await res.Content.ReadAsStringAsync(ct);
        if (string.IsNullOrWhiteSpace(token)) throw new InvalidOperationException("Empty token");
        return token;
    }

    public async Task<HttpResponseMessage> GetWithApiKeyAsync(string path, string headerName, string key, CancellationToken ct = default)
    {
        using var req = new HttpRequestMessage(HttpMethod.Get, path);
        req.Headers.TryAddWithoutValidation(headerName, key);
        return await _http.SendAsync(req, ct);
    }
}
