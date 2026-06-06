using GLMS.Api.Services;
using GLMS.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.AspNetCore.TestHost;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace GLMS.Tests.Infrastructure;

// spins up GLMS.Api in memory for integration tests (no real sql server needed)
public class GlmsApiFactory : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        builder.UseEnvironment("Testing");

        builder.ConfigureTestServices(services =>
        {
            services.AddHttpClient(UsdZarExchangeService.HttpClientName)
                .ConfigurePrimaryHttpMessageHandler(() => new FakeFrankfurterHandler());
        });
    }

    public void ResetDatabase()
    {
        using var scope = Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<GlmsDbContext>();
        db.Database.EnsureCreated();
    }
}

// References (accessed 8 Jun 2026):
// - Integration tests with WebApplicationFactory: https://learn.microsoft.com/en-us/aspnet/core/test/integration-tests
// - EF Core InMemory provider: https://learn.microsoft.com/en-us/ef/core/testing/testing-with-the-inmemory
