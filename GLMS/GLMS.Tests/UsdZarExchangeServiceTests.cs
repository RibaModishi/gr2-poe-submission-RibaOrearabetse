using System.Net;
using System.Text;
using GLMS.Api.Services;
using Microsoft.Extensions.Logging.Abstractions;

namespace GLMS.Tests;

public class UsdZarExchangeServiceTests
{
    [Fact]
    public async Task GetUsdToZarAsync_ReturnsRate_WhenApiReturnsValidJson()
    {
        var handler = new StubHttpMessageHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("""{"rates":{"ZAR":18.25}}""", Encoding.UTF8, "application/json")
            });

        var factory = new StubHttpClientFactory(handler, "https://api.frankfurter.app/");
        var service = new UsdZarExchangeService(factory, NullLogger<UsdZarExchangeService>.Instance);

        var rate = await service.GetUsdToZarAsync();

        Assert.Equal(18.25m, rate);
    }

    [Fact]
    public async Task GetUsdToZarAsync_ReturnsNull_WhenApiFails()
    {
        var handler = new StubHttpMessageHandler(_ =>
            new HttpResponseMessage(HttpStatusCode.ServiceUnavailable));

        var factory = new StubHttpClientFactory(handler, "https://api.frankfurter.app/");
        var service = new UsdZarExchangeService(factory, NullLogger<UsdZarExchangeService>.Instance);

        var rate = await service.GetUsdToZarAsync();

        Assert.Null(rate);
    }

    private sealed class StubHttpMessageHandler : HttpMessageHandler
    {
        private readonly Func<HttpRequestMessage, HttpResponseMessage> _responder;

        public StubHttpMessageHandler(Func<HttpRequestMessage, HttpResponseMessage> responder) =>
            _responder = responder;

        protected override Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken) =>
            Task.FromResult(_responder(request));
    }

    private sealed class StubHttpClientFactory : IHttpClientFactory
    {
        private readonly HttpClient _client;

        public StubHttpClientFactory(HttpMessageHandler handler, string baseAddress)
        {
            _client = new HttpClient(handler) { BaseAddress = new Uri(baseAddress) };
        }

        public HttpClient CreateClient(string name) => _client;
    }
}
