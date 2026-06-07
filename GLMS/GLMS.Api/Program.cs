using System.Text;
using GLMS.Api.Auth;
using GLMS.Api.Repositories;
using GLMS.Api.Services;
using GLMS.Data;
using Microsoft.AspNetCore.Authentication.JwtBearer;
using Microsoft.EntityFrameworkCore;
using Microsoft.IdentityModel.Tokens;
using Microsoft.OpenApi.Models;

// part 3 - api startup. only this project hits sql (mvc uses httpclient to call here)
var builder = WebApplication.CreateBuilder(args);

// Testing env = in-memory db for integration tests (avoids needing sql server in dotnet test)
if (builder.Environment.IsEnvironment("Testing"))
{
    builder.Services.AddDbContext<GlmsDbContext>(options =>
        options.UseInMemoryDatabase("GlmsIntegrationTests"));
}
else
{
    builder.Services.AddDbContext<GlmsDbContext>(options =>
        options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));
}

builder.Services.AddScoped<IContractRepository, ContractRepository>();
builder.Services.AddScoped<IClientRepository, ClientRepository>();
builder.Services.AddScoped<IServiceRequestRepository, ServiceRequestRepository>();
builder.Services.AddScoped<IContractService, ContractService>();
builder.Services.AddScoped<IClientService, ClientService>();
builder.Services.AddScoped<IServiceRequestService, ServiceRequestService>();
builder.Services.AddScoped<ServiceRequestWorkflowService>();
builder.Services.AddSingleton<FileTypeValidator>();
builder.Services.AddSingleton<CurrencyCalculator>();
builder.Services.AddScoped<SignedAgreementStorageService>();
builder.Services.AddScoped<UsdZarExchangeService>();
builder.Services.AddSingleton<JwtTokenService>();

var exchangeApiBase = builder.Configuration["ExchangeRateApi:BaseUrl"]
    ?? "https://api.frankfurter.app/";
builder.Services.AddHttpClient(UsdZarExchangeService.HttpClientName, client =>
{
    client.BaseAddress = new Uri(exchangeApiBase);
    client.Timeout = TimeSpan.FromSeconds(20);
});

// jwt so mvc can call api with bearer token (part 3 brief)
var jwtKey = builder.Configuration["Jwt:Key"]!;
builder.Services.AddAuthentication(JwtBearerDefaults.AuthenticationScheme)
    .AddJwtBearer(options =>
    {
        options.TokenValidationParameters = new TokenValidationParameters
        {
            ValidateIssuer = true,
            ValidateAudience = true,
            ValidateLifetime = true,
            ValidateIssuerSigningKey = true,
            ValidIssuer = builder.Configuration["Jwt:Issuer"],
            ValidAudience = builder.Configuration["Jwt:Audience"],
            IssuerSigningKey = new SymmetricSecurityKey(Encoding.UTF8.GetBytes(jwtKey))
        };
    });
builder.Services.AddAuthorization();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
// swagger jwt button - paste token from login into Authorize
builder.Services.AddSwaggerGen(options =>
{
    options.AddSecurityDefinition("Bearer", new OpenApiSecurityScheme
    {
        Name = "Authorization",
        Type = SecuritySchemeType.Http,
        Scheme = "bearer",
        BearerFormat = "JWT",
        In = ParameterLocation.Header,
        Description = "Run POST /api/auth/login first, then paste the token value here."
    });
    options.AddSecurityRequirement(new OpenApiSecurityRequirement
    {
        {
            new OpenApiSecurityScheme
            {
                Reference = new OpenApiReference
                {
                    Type = ReferenceType.SecurityScheme,
                    Id = "Bearer"
                }
            },
            Array.Empty<string>()
        }
    });
});

var app = builder.Build();

// docker stack - apply ef migrations once sql container is up
if (app.Environment.IsEnvironment("Docker"))
{
    using var scope = app.Services.CreateScope();
    var db = scope.ServiceProvider.GetRequiredService<GlmsDbContext>();
    db.Database.Migrate();
}

if (app.Environment.IsDevelopment() || app.Environment.IsEnvironment("Docker"))
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

if (!app.Environment.IsEnvironment("Docker"))
    app.UseHttpsRedirection();
app.UseAuthentication();
app.UseAuthorization();
app.MapControllers();

app.Run();

// lets WebApplicationFactory spin up the api in integration tests
public partial class Program { }

// References (accessed 4-5 Jun 2026):
// - ASP.NET Core minimal hosting / Program.cs: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/overview
// - DbContext DI setup: https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/
// - Dependency injection lifetimes (Scoped): https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection
// - JWT bearer authentication: https://learn.microsoft.com/en-us/aspnet/core/security/authentication/jwt-authn
// - Swashbuckle / Swagger in ASP.NET Core: https://learn.microsoft.com/en-us/aspnet/core/tutorials/web-api-help-pages-using-swagger
