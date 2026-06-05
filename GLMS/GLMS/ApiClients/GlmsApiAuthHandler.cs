using System.Net.Http.Headers;

namespace GLMS.ApiClients;

// attaches bearer token to every api call from mvc
public class GlmsApiAuthHandler : DelegatingHandler
{
    private readonly GlmsApiAuthService _auth;

    public GlmsApiAuthHandler(GlmsApiAuthService auth) => _auth = auth;

    protected override async Task<HttpResponseMessage> SendAsync(
        HttpRequestMessage request,
        CancellationToken cancellationToken)
    {
        var token = await _auth.GetTokenAsync(cancellationToken);
        request.Headers.Authorization = new AuthenticationHeaderValue("Bearer", token);
        return await base.SendAsync(request, cancellationToken);
    }
}

// References (accessed 5 Jun 2026):
// - DelegatingHandler: https://learn.microsoft.com/en-us/dotnet/api/system.net.http.delegatinghandler
// - AddHttpMessageHandler: https://learn.microsoft.com/en-us/dotnet/core/extensions/httpclient-factory#configure-the-httpmessagehandler
// - AuthenticationHeaderValue Bearer: https://learn.microsoft.com/en-us/dotnet/api/system.net.http.headers.authenticationheadervalue
