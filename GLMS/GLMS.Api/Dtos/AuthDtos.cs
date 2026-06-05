using System.ComponentModel.DataAnnotations;

namespace GLMS.Api.Dtos;

// POST api/auth/login body
public class LoginRequestDto
{
    [Required]
    public string Username { get; set; } = string.Empty;

    [Required]
    public string Password { get; set; } = string.Empty;
}

public record LoginResponseDto(string Token);

// References (accessed 5 Jun 2026):
// - JWT auth in ASP.NET Core: https://learn.microsoft.com/en-us/aspnet/core/security/authentication/jwt-authn
