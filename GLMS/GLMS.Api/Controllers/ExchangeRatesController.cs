using GLMS.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GLMS.Api.Controllers;

// frankfurter api wrapper - mvc create page calls this via glmsapiclient
[ApiController]
[Authorize]
[Route("api/exchange-rates")]
public class ExchangeRatesController : ControllerBase
{
    private readonly UsdZarExchangeService _fx;

    public ExchangeRatesController(UsdZarExchangeService fx) => _fx = fx;

    [HttpGet("usd-zar")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status503ServiceUnavailable)]
    public async Task<IActionResult> GetUsdToZar(CancellationToken ct)
    {
        var rate = await _fx.GetUsdToZarAsync(ct);
        if (rate is null)
            return StatusCode(503, new { error = "Could not load USD/ZAR rate from external API." });

        return Ok(new { zarPerUsd = rate.Value });
    }
}

// References (accessed 5 Jun 2026):
// - HttpClient external API: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-requests
