using System.Net;

namespace GLMS.ApiClients;

// thrown when api returns 4xx/5xx - controllers catch this and show message on the form
public class GlmsApiException : Exception
{
    public HttpStatusCode StatusCode { get; }

    public GlmsApiException(HttpStatusCode statusCode, string message)
        : base(message)
    {
        StatusCode = statusCode;
    }
}

// References (accessed 5 Jun 2026):
// - HttpClient error handling: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-requests#httpclient-and-error-handling
// - HttpStatusCode enum: https://learn.microsoft.com/en-us/dotnet/api/system.net.httpstatuscode
