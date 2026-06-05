using GLMS.Api.Auth;
using GLMS.Api.Dtos;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GLMS.Api.Controllers;

// part 3 jwt login - mvc uses service account from appsettings (not windows negotiate on api)
[ApiController]
[Route("api/auth")]
public class AuthController : ControllerBase
{
    private readonly IConfiguration _config;
    private readonly JwtTokenService _tokens;

    public AuthController(IConfiguration config, JwtTokenService tokens)
    {
        _config = config;
        _tokens = tokens;
    }

    // mvc calls this to get a bearer token before other api requests
    [HttpPost("login")]
    [AllowAnonymous]
    [ProducesResponseType(typeof(LoginResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status401Unauthorized)]
    public ActionResult<LoginResponseDto> Login([FromBody] LoginRequestDto request)
    {
        var expectedUser = _config["ApiAuth:Username"];
        var expectedPass = _config["ApiAuth:Password"];

        // simple dev credentials in appsettings - fine for coursework hand-in
        if (request.Username != expectedUser || request.Password != expectedPass)
            return Unauthorized(new { error = "Invalid username or password." });

        return Ok(new LoginResponseDto(_tokens.CreateToken(request.Username)));
    }
}

// References (accessed 5 Jun 2026):
// - JWT auth in ASP.NET Core: https://learn.microsoft.com/en-us/aspnet/core/security/authentication/jwt-authn
// - AllowAnonymous: https://learn.microsoft.com/en-us/aspnet/core/security/authorization/simple
