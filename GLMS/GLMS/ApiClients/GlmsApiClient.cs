using System.Net.Http.Json;
using System.Text.Json;
using GLMS.ApiClients.Models;
using GLMS.Models;

namespace GLMS.ApiClients;

// part 3 mvc refactor - all get/post/put go through here instead of dbcontext
public class GlmsApiClient
{
    private readonly HttpClient _http;

    public GlmsApiClient(HttpClient http) => _http = http;

    public async Task<IReadOnlyList<ClientDto>> GetClientsAsync(CancellationToken ct = default) =>
        await GetAsync<List<ClientDto>>("api/clients", ct);

    public async Task<ClientDto> CreateClientAsync(object request, CancellationToken ct = default)
    {
        using var response = await _http.PostAsJsonAsync("api/clients", request, ct);
        await EnsureSuccessAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<ClientDto>(cancellationToken: ct))!;
    }

    public async Task<IReadOnlyList<ContractDto>> GetContractsAsync(
        ContractStatus? status,
        DateTime? from,
        DateTime? to,
        CancellationToken ct = default)
    {
        var query = new List<string>();
        if (status.HasValue)
            query.Add($"status={status.Value}");
        if (from.HasValue)
            query.Add($"from={from.Value:yyyy-MM-dd}");
        if (to.HasValue)
            query.Add($"to={to.Value:yyyy-MM-dd}");

        var url = query.Count == 0 ? "api/contracts" : $"api/contracts?{string.Join("&", query)}";
        return await GetAsync<List<ContractDto>>(url, ct);
    }

    public async Task<ContractDto?> GetContractAsync(int id, CancellationToken ct = default)
    {
        using var response = await _http.GetAsync($"api/contracts/{id}", ct);
        if (response.StatusCode == System.Net.HttpStatusCode.NotFound)
            return null;

        await EnsureSuccessAsync(response, ct);
        return await response.Content.ReadFromJsonAsync<ContractDto>(cancellationToken: ct);
    }

    // json create first, then upload pdf separately (matches mvc create flow)
    public async Task<ContractDto> CreateContractAsync(object request, CancellationToken ct = default)
    {
        using var response = await _http.PostAsJsonAsync("api/contracts", request, ct);
        await EnsureSuccessAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<ContractDto>(cancellationToken: ct))!;
    }

    public async Task<ContractDto> UpdateContractAsync(int id, object request, CancellationToken ct = default)
    {
        using var response = await _http.PutAsJsonAsync($"api/contracts/{id}", request, ct);
        await EnsureSuccessAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<ContractDto>(cancellationToken: ct))!;
    }

    // multipart upload - api expects form field name "file"
    public async Task UploadSignedAgreementAsync(int contractId, IFormFile file, CancellationToken ct = default)
    {
        using var content = new MultipartFormDataContent();
        await using var stream = file.OpenReadStream();
        content.Add(new StreamContent(stream), "file", file.FileName);

        using var response = await _http.PostAsync($"api/contracts/{contractId}/signed-agreement", content, ct);
        await EnsureSuccessAsync(response, ct);
    }

    public async Task<Stream> DownloadSignedAgreementAsync(int contractId, CancellationToken ct = default)
    {
        var response = await _http.GetAsync($"api/contracts/{contractId}/signed-agreement", HttpCompletionOption.ResponseHeadersRead, ct);
        await EnsureSuccessAsync(response, ct);
        return await response.Content.ReadAsStreamAsync(ct);
    }

    public async Task CreateServiceRequestAsync(object request, CancellationToken ct = default)
    {
        using var response = await _http.PostAsJsonAsync("api/service-requests", request, ct);
        await EnsureSuccessAsync(response, ct);
    }

    public async Task<decimal?> GetUsdToZarRateAsync(CancellationToken ct = default)
    {
        using var response = await _http.GetAsync("api/exchange-rates/usd-zar", ct);
        if (response.StatusCode == System.Net.HttpStatusCode.ServiceUnavailable)
            return null;

        await EnsureSuccessAsync(response, ct);
        using var doc = await JsonDocument.ParseAsync(await response.Content.ReadAsStreamAsync(ct), cancellationToken: ct);
        if (doc.RootElement.TryGetProperty("zarPerUsd", out var rate))
            return rate.GetDecimal();

        return null;
    }

    private async Task<T> GetAsync<T>(string url, CancellationToken ct) where T : class
    {
        using var response = await _http.GetAsync(url, ct);
        await EnsureSuccessAsync(response, ct);
        return (await response.Content.ReadFromJsonAsync<T>(cancellationToken: ct))!;
    }

    // tries to pull { "error": "..." } out of api json body for nicer messages on forms
    private static async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken ct)
    {
        if (response.IsSuccessStatusCode)
            return;

        var body = await response.Content.ReadAsStringAsync(ct);
        string message = body;
        try
        {
            using var doc = JsonDocument.Parse(body);
            if (doc.RootElement.TryGetProperty("error", out var err))
                message = err.GetString() ?? body;
        }
        catch (JsonException)
        {
            // keep raw body
        }

        throw new GlmsApiException(response.StatusCode, message);
    }
}

// References (accessed 5 Jun 2026):
// - HttpClient in ASP.NET Core: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-requests
// - Typed HttpClient: https://learn.microsoft.com/en-us/dotnet/core/extensions/httpclient-factory#typed-clients
// - PostAsJsonAsync / ReadFromJsonAsync: https://learn.microsoft.com/en-us/dotnet/api/system.net.http.json.httpclientjsonextensions
// - MultipartFormDataContent: https://learn.microsoft.com/en-us/dotnet/api/system.net.http.multipartformdatacontent
// - Call REST API from .NET: https://learn.microsoft.com/en-us/dotnet/csharp/tutorials/console-webapiclient
