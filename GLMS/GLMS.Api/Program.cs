using GLMS.Api.Repositories;
using GLMS.Api.Services;
using GLMS.Data;
using Microsoft.EntityFrameworkCore;

// part 3 - api startup. only this project hits sql for contract endpoints (mvc still has its own dbcontext until next refactor)
var builder = WebApplication.CreateBuilder(args);

// ef + connection string from appsettings.json (same GLMS db as part 2)
builder.Services.AddDbContext<GlmsDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("DefaultConnection")));

// repo + service pattern from rubric - scoped = one per http request which is what you want with ef
builder.Services.AddScoped<IContractRepository, ContractRepository>();
builder.Services.AddScoped<IContractService, ContractService>();

builder.Services.AddControllers();
builder.Services.AddEndpointsApiExplorer();
builder.Services.AddSwaggerGen(); // brief wants swagger so i can test endpoints in the browser

var app = builder.Build();

if (app.Environment.IsDevelopment())
{
    app.UseSwagger();
    app.UseSwaggerUI();
}

app.UseHttpsRedirection();
app.UseAuthorization();
app.MapControllers();

app.Run();

// References (accessed 4 Jun 2026):
// - ASP.NET Core minimal hosting / Program.cs: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/minimal-apis/overview
// - DbContext DI setup: https://learn.microsoft.com/en-us/ef/core/dbcontext-configuration/
// - SQL Server provider for EF: https://learn.microsoft.com/en-us/ef/core/providers/sql-server/
// - Dependency injection lifetimes (Scoped): https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection
// - Swashbuckle / Swagger in ASP.NET Core: https://learn.microsoft.com/en-us/aspnet/core/tutorials/web-api-help-pages-using-swagger
// - MapControllers middleware: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/routing
