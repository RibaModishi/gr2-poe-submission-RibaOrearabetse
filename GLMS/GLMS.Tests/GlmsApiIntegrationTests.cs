using System.Net;
using System.Net.Http.Headers;
using System.Net.Http.Json;
using GLMS.Api.Dtos;
using GLMS.Models;
using GLMS.Tests.Infrastructure;

namespace GLMS.Tests;

// part 3 section 3 - hit real api endpoints through WebApplicationFactory
public class GlmsApiIntegrationTests : IClassFixture<GlmsApiFactory>
{
    private readonly GlmsApiFactory _factory;

    public GlmsApiIntegrationTests(GlmsApiFactory factory)
    {
        _factory = factory;
        _factory.ResetDatabase();
    }

    [Fact]
    public async Task Login_WithWrongPassword_Returns401()
    {
        using var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login",
            new LoginRequestDto { Username = "glms", Password = "wrong" });

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task Login_WithValidCredentials_ReturnsToken()
    {
        using var client = _factory.CreateClient();

        var response = await client.PostAsJsonAsync("/api/auth/login",
            new LoginRequestDto { Username = "glms", Password = "GlmsDev123" });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var login = await response.Content.ReadFromJsonAsync<LoginResponseDto>();
        Assert.False(string.IsNullOrWhiteSpace(login?.Token));
    }

    [Fact]
    public async Task GetContracts_WithoutToken_Returns401()
    {
        using var client = _factory.CreateClient();

        var response = await client.GetAsync("/api/contracts");

        Assert.Equal(HttpStatusCode.Unauthorized, response.StatusCode);
    }

    [Fact]
    public async Task GetContracts_WithToken_Returns200()
    {
        using var client = await CreateAuthenticatedClientAsync();

        var response = await client.GetAsync("/api/contracts");

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var contracts = await response.Content.ReadFromJsonAsync<List<ContractResponseDto>>();
        Assert.NotNull(contracts);
    }

    [Fact]
    public async Task CreateClient_WithToken_Returns201()
    {
        using var client = await CreateAuthenticatedClientAsync();

        var response = await client.PostAsJsonAsync("/api/clients",
            new CreateClientRequestDto { Name = "Integration Test Client", Region = "GP" });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<ClientResponseDto>();
        Assert.Equal("Integration Test Client", created?.Name);
    }

    [Fact]
    public async Task CreateContract_WithToken_Returns201()
    {
        using var client = await CreateAuthenticatedClientAsync();
        var clientId = await CreateClientAsync(client);

        var response = await client.PostAsJsonAsync("/api/contracts",
            new CreateContractRequestDto
            {
                ClientId = clientId,
                StartDate = new DateTime(2026, 6, 8),
                EndDate = new DateTime(2027, 6, 8),
                ServiceLevel = "Standard",
                Status = ContractStatus.Active
            });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<ContractResponseDto>();
        Assert.Equal(clientId, created?.ClientId);
        Assert.Equal(ContractStatus.Active, created?.Status);
    }

    [Fact]
    public async Task CreateServiceRequest_OnExpiredContract_Returns400()
    {
        using var client = await CreateAuthenticatedClientAsync();
        var clientId = await CreateClientAsync(client);
        var contractId = await CreateContractAsync(client, clientId, ContractStatus.Expired);

        var response = await client.PostAsJsonAsync("/api/service-requests",
            new CreateServiceRequestRequestDto
            {
                ContractId = contractId,
                Description = "Should be blocked",
                CostUsd = 10m
            });

        Assert.Equal(HttpStatusCode.BadRequest, response.StatusCode);
        var body = await response.Content.ReadAsStringAsync();
        Assert.Contains("Expired", body, StringComparison.OrdinalIgnoreCase);
    }

    [Fact]
    public async Task CreateServiceRequest_OnActiveContract_Returns201AndConvertsUsdToZar()
    {
        using var client = await CreateAuthenticatedClientAsync();
        var clientId = await CreateClientAsync(client);
        var contractId = await CreateContractAsync(client, clientId, ContractStatus.Active);

        var response = await client.PostAsJsonAsync("/api/service-requests",
            new CreateServiceRequestRequestDto
            {
                ContractId = contractId,
                Description = "Deliver pallets to JHB",
                CostUsd = 10m
            });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);
        var created = await response.Content.ReadFromJsonAsync<ServiceRequestResponseDto>();
        Assert.Equal(contractId, created?.ContractId);
        Assert.Equal(185.00m, created?.Cost); // 10 usd * 18.50 zar from fake fx handler
    }

    private static async Task<HttpClient> CreateAuthenticatedClientAsync(GlmsApiFactory factory)
    {
        var client = factory.CreateClient();
        var loginResponse = await client.PostAsJsonAsync("/api/auth/login",
            new LoginRequestDto { Username = "glms", Password = "GlmsDev123" });
        loginResponse.EnsureSuccessStatusCode();

        var login = await loginResponse.Content.ReadFromJsonAsync<LoginResponseDto>();
        client.DefaultRequestHeaders.Authorization =
            new AuthenticationHeaderValue("Bearer", login!.Token);

        return client;
    }

    private Task<HttpClient> CreateAuthenticatedClientAsync() =>
        CreateAuthenticatedClientAsync(_factory);

    private static async Task<int> CreateClientAsync(HttpClient client)
    {
        var response = await client.PostAsJsonAsync("/api/clients",
            new CreateClientRequestDto { Name = "Test Client " + Guid.NewGuid().ToString("N")[..8] });
        response.EnsureSuccessStatusCode();
        var created = await response.Content.ReadFromJsonAsync<ClientResponseDto>();
        return created!.ClientId;
    }

    private static async Task<int> CreateContractAsync(
        HttpClient client,
        int clientId,
        ContractStatus status)
    {
        var response = await client.PostAsJsonAsync("/api/contracts",
            new CreateContractRequestDto
            {
                ClientId = clientId,
                StartDate = new DateTime(2026, 6, 8),
                EndDate = new DateTime(2027, 6, 8),
                ServiceLevel = "Standard",
                Status = status
            });
        response.EnsureSuccessStatusCode();
        var created = await response.Content.ReadFromJsonAsync<ContractResponseDto>();
        return created!.ContractId;
    }
}

// References (accessed 8 Jun 2026):
// - Integration tests in ASP.NET Core: https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests
// - HttpClient extensions (PostAsJsonAsync): https://learn.microsoft.com/en-us/dotnet/api/system.net.http.json.httpclientjsonextensions
