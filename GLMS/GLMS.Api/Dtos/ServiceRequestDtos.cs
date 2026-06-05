using System.ComponentModel.DataAnnotations;
using GLMS.Models;

namespace GLMS.Api.Dtos;

// CostUsd comes from mvc form - api converts to zar before save
public record ServiceRequestResponseDto(
    int ServiceRequestId,
    int ContractId,
    string Description,
    decimal Cost,
    ServiceRequestStatus Status);

public class CreateServiceRequestRequestDto
{
    [Required]
    public int ContractId { get; set; }

    [Required]
    [StringLength(2000)]
    public string Description { get; set; } = string.Empty;

    [Range(0, double.MaxValue)]
    public decimal CostUsd { get; set; }

    public ServiceRequestStatus Status { get; set; } = ServiceRequestStatus.Draft;
}

// References (accessed 5 Jun 2026):
// - Web API model validation: https://learn.microsoft.com/en-us/aspnet/core/web-api/#model-validation
