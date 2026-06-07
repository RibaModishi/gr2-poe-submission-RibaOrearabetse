using GLMS.ApiClients;
using GLMS.Auth;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Negotiate;
using Microsoft.AspNetCore.Authorization;

namespace GLMS
{
    public class Program
    {
        public static void Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);

            // part 3 refactor - mvc is presentation only, glms.api owns sql + business rules
            builder.Services.AddSingleton<Services.FileTypeValidator>();

            var apiBase = builder.Configuration["GlmsApi:BaseUrl"]
                ?? throw new InvalidOperationException("GlmsApi:BaseUrl is not configured.");
            if (!apiBase.EndsWith('/'))
                apiBase += "/";

            // separate httpclient for login (no bearer handler on that one)
            builder.Services.AddSingleton<GlmsApiAuthService>();
            builder.Services.AddTransient<GlmsApiAuthHandler>();
            builder.Services.AddHttpClient(GlmsApiAuthService.AuthHttpClientName, client =>
            {
                client.BaseAddress = new Uri(apiBase);
                client.Timeout = TimeSpan.FromSeconds(60);
            });
            // typed client used by all controllers - handler adds jwt automatically
            builder.Services.AddHttpClient<GlmsApiClient>(client =>
            {
                client.BaseAddress = new Uri(apiBase);
                client.Timeout = TimeSpan.FromSeconds(60);
            }).AddHttpMessageHandler<GlmsApiAuthHandler>();

            builder.Services.AddControllersWithViews();

            // docker = linux container, negotiate (windows) auth wont work there
            if (builder.Environment.IsEnvironment("Docker"))
            {
                builder.Services.AddAuthentication("Docker")
                    .AddScheme<AuthenticationSchemeOptions, DockerAuthHandler>("Docker", _ => { });
                builder.Services.AddAuthorization(options =>
                {
                    options.FallbackPolicy = options.DefaultPolicy;
                });
            }
            else
            {
                builder.Services.AddAuthentication(NegotiateDefaults.AuthenticationScheme)
                    .AddNegotiate();

                builder.Services.AddAuthorization(options =>
                {
                    options.FallbackPolicy = options.DefaultPolicy;
                });
            }
            builder.Services.AddRazorPages();

            var app = builder.Build();

            if (!app.Environment.IsDevelopment())
            {
                app.UseExceptionHandler("/Home/Error");
                app.UseHsts();
            }

            if (!app.Environment.IsEnvironment("Docker"))
                app.UseHttpsRedirection();
            app.UseRouting();

            app.UseAuthentication();
            app.UseAuthorization();

            app.MapStaticAssets();
            app.MapControllerRoute(
                name: "default",
                pattern: "{controller=Home}/{action=Index}/{id?}")
                .WithStaticAssets();

            app.Run();
        }
    }
}

// References (accessed 5 Jun 2026):
// - IHttpClientFactory in ASP.NET Core: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-requests
// - Typed HttpClient with DI: https://learn.microsoft.com/en-us/dotnet/core/extensions/httpclient-factory#typed-clients
// - JWT from MVC to API: https://learn.microsoft.com/en-us/aspnet/core/security/authentication/jwt-authn
// - Authorization in ASP.NET Core: https://learn.microsoft.com/en-us/aspnet/core/security/authorization/introduction
