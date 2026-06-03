using System.Text.Json;

namespace GLMS.Services;

// section 3: pull usd/zar rate from frankfurter api using IHttpClientFactory (named client in program.cs)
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
            if (rate <= 0)
            {
                _logger.LogWarning("Exchange API returned invalid rate {Rate}", rate);
                return null;
            }

            return rate;
        }
        catch (HttpRequestException ex)
        {
            _logger.LogWarning(ex, "HTTP error calling exchange API");
            return null;
        }
        catch (TaskCanceledException ex)
        {
            _logger.LogWarning(ex, "Exchange API call timed out or was cancelled");
            return null;
        }
        catch (JsonException ex)
        {
            _logger.LogWarning(ex, "Could not parse exchange API response");
            return null;
        }
    }
}
