using System.ComponentModel.DataAnnotations;
using GLMS.Models;

namespace GLMS.Api.Dtos;

// dtos = shapes for json over the wire (not the same as ef entity classes)

public record ContractResponseDto(
    int ContractId,
    int ClientId,
    string ClientName,
    DateTime StartDate,
    DateTime EndDate,
    ContractStatus Status,
    string ServiceLevel,
    string? SignedAgreementFileName);

public class CreateContractRequestDto
{
    [Required]
    public int ClientId { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    [Required]
    [StringLength(100)]
    public string ServiceLevel { get; set; } = string.Empty;

    public ContractStatus Status { get; set; } = ContractStatus.Draft;
}

public class UpdateContractStatusRequestDto
{
    [Required]
    public ContractStatus Status { get; set; }
}

// mvc edit form maps to this (all fields, not just status)
public class UpdateContractRequestDto
{
    [Required]
    public int ClientId { get; set; }

    [Required]
    public DateTime StartDate { get; set; }

    [Required]
    public DateTime EndDate { get; set; }

    [Required]
    public ContractStatus Status { get; set; }

    [Required]
    [StringLength(100)]
    public string ServiceLevel { get; set; } = string.Empty;
}

// References (accessed 4 Jun 2026):
// - Data transfer objects / API models: https://learn.microsoft.com/en-us/aspnet/core/web-api/advanced/formatting
// - record types for response dto: https://learn.microsoft.com/en-us/dotnet/csharp/language-reference/builtin-types/record
// - DataAnnotations validation: https://learn.microsoft.com/en-us/aspnet/core/mvc/models/validation
// - [Required] and [StringLength]: https://learn.microsoft.com/en-us/dotnet/api/system.componentmodel.dataannotations.requiredattribute
// - JSON serialization in minimal APIs / controllers: https://learn.microsoft.com/en-us/aspnet/core/web-api/advanced/formatting#format-response-data
