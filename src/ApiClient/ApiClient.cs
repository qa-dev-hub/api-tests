using System.Net.Http;
using System.Threading;
using System.Threading.Tasks;

public sealed class ApiClient
{
    private readonly HttpClient _http;
    public ApiClient(HttpClient http) => _http = http;

    public async Task<bool> HealthAsync(CancellationToken ct = default)
    {
        var res = await _http.GetAsync("/health", ct);
        return res.IsSuccessStatusCode;
    }
}