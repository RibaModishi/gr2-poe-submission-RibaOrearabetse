using System.Text.Json;

namespace GLMS.Api.Services;

public class UsdZarExchangeService
{
    public const string HttpClientName = "FrankfurterExchangeApi";

    private readonly IHttpClientFactory _httpClientFactory;
    private readonly ILogger<UsdZarExchangeService> _logger;

    public UsdZarExchangeService(IHttpClientFactory httpClientFactory, ILogger<UsdZarExchangeService> logger)
    {
        _httpClientFactory = httpClientFactory;
        _logger = logger;
    }

    public async Task<decimal?> GetUsdToZarAsync(CancellationToken ct = default)
    {
        var http = _httpClientFactory.CreateClient(HttpClientName);

        try
        {
            using var response = await http.GetAsync("latest?from=USD&to=ZAR", ct);
            if (!response.IsSuccessStatusCode)
            {
                _logger.LogWarning("Exchange API returned {StatusCode}", response.StatusCode);
                return null;
            }

            await using var stream = await response.Content.ReadAsStreamAsync(ct);
            using var doc = await JsonDocument.ParseAsync(stream, cancellationToken: ct);

            if (!doc.RootElement.TryGetProperty("rates", out var rates)
                || !rates.TryGetProperty("ZAR", out var zar))
            {
                _logger.LogWarning("Exchange API JSON missing rates.ZAR");
                return null;
            }

            var rate = zar.GetDecimal();
            return rate <= 0 ? null : rate;
        }
        catch (Exception ex) when (ex is HttpRequestException or TaskCanceledException or JsonException)
        {
            _logger.LogWarning(ex, "Exchange API call failed");
            return null;
        }
    }
}

// References (accessed 5 Jun 2026):
// - IHttpClientFactory: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-requests
