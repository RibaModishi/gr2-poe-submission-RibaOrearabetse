using System.Net;
using System.Text;

namespace GLMS.Tests.Infrastructure;

// stub frankfurter api so integration tests dont need internet
internal sealed class FakeFrankfurterHandler : HttpMessageHandler
{
    protected override Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var json = """{"rates":{"ZAR":18.50}}""";
        return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
        {
            Content = new StringContent(json, Encoding.UTF8, "application/json")
        });
    }
}
