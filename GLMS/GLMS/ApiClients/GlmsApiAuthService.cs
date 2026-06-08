using System.Net;
using System.Net.Http.Json;
using GLMS.ApiClients.Models;

namespace GLMS.ApiClients;

// gets jwt from api login and caches it for the mvc httpclient handler
public class GlmsApiAuthService
{
    private readonly IHttpClientFactory _httpClientFactory;
    private readonly IConfiguration _config;
    private readonly SemaphoreSlim _lock = new(1, 1);

    private string? _token;
    private DateTime _expiresUtc = DateTime.MinValue;

    public const string AuthHttpClientName = "GlmsApiAuth";

    public GlmsApiAuthService(IHttpClientFactory httpClientFactory, IConfiguration config)
    {
        _httpClientFactory = httpClientFactory;
        _config = config;
    }

    public async Task<string> GetTokenAsync(CancellationToken ct = default)
    {
        // reuse token until near expiry (jwt is 8h in api)
        if (!string.IsNullOrEmpty(_token) && DateTime.UtcNow < _expiresUtc.AddMinutes(-2))
            return _token;

        await _lock.WaitAsync(ct); // only one login at a time if many requests hit together
        try
        {
            if (!string.IsNullOrEmpty(_token) && DateTime.UtcNow < _expiresUtc.AddMinutes(-2))
                return _token;

            var http = _httpClientFactory.CreateClient(AuthHttpClientName);
            var payload = new
            {
                Username = _config["GlmsApi:Username"],
                Password = _config["GlmsApi:Password"]
            };

            try
            {
                using var response = await http.PostAsJsonAsync("api/auth/login", payload, ct);
                if (!response.IsSuccessStatusCode)
                {
                    var body = await response.Content.ReadAsStringAsync(ct);
                    throw new GlmsApiException(response.StatusCode, $"API login failed: {body}");
                }

                var login = await response.Content.ReadFromJsonAsync<LoginResponseDto>(cancellationToken: ct);
                if (login is null || string.IsNullOrWhiteSpace(login.Token))
                    throw new GlmsApiException(response.StatusCode, "API login returned no token.");

                _token = login.Token;
                _expiresUtc = DateTime.UtcNow.AddHours(8);
                return _token;
            }
            catch (HttpRequestException)
            {
                throw new GlmsApiException(HttpStatusCode.ServiceUnavailable,
                    "Cannot reach GLMS API — start GLMS.Api first (https://localhost:7080), then refresh this page.");
            }
        }
        finally
        {
            _lock.Release();
        }
    }
}

// References (accessed 5 Jun 2026):
// - IHttpClientFactory: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-requests
// - JWT bearer from client: https://learn.microsoft.com/en-us/aspnet/core/security/authentication/jwt-authn
// - SemaphoreSlim for async lock: https://learn.microsoft.com/en-us/dotnet/api/system.threading.semaphoreslim
