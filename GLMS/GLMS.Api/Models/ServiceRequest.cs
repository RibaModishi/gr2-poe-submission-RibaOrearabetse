namespace GLMS.Models;

// kept in api project so ef schema matches part 2 db (service request endpoints can come later)
public class ServiceRequest
{
    public int ServiceRequestId { get; set; }
    public int ContractId { get; set; }
    public Contract Contract { get; set; } = null!;
    public string Description { get; set; } = string.Empty;
    public decimal Cost { get; set; }
    public ServiceRequestStatus Status { get; set; }
}

// no api endpoints for this yet - just here so migrations match part 2 db
// References (accessed 4 Jun 2026):
// - EF Core relationships (contract has many service requests): https://learn.microsoft.com/en-us/ef/core/modeling/relationships
// - decimal/precision for Cost column: https://learn.microsoft.com/en-us/ef/core/modeling/entity-properties#precision-and-scale
