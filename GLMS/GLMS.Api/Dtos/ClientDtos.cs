using System.ComponentModel.DataAnnotations;

namespace GLMS.Api.Dtos;

// client json for mvc dropdowns and create redirect
public record ClientResponseDto(
    int ClientId,
    string Name,
    string? ContactDetails,
    string? Region);

public class CreateClientRequestDto
{
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    public string? ContactDetails { get; set; }

    [StringLength(100)]
    public string? Region { get; set; }
}

// References (accessed 5 Jun 2026):
// - DataAnnotations validation: https://learn.microsoft.com/en-us/aspnet/core/mvc/models/validation
// - record types: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/record
