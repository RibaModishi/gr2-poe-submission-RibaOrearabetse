namespace GLMS.Models;

// entity for contracts table - api + ef use this, json uses ContractResponseDto instead
public class Contract
{
    public int ContractId { get; set; }
    public int ClientId { get; set; }
    public Client Client { get; set; } = null!;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public ContractStatus Status { get; set; }
    public string ServiceLevel { get; set; } = string.Empty;
    public string? SignedAgreementFileName { get; set; }
    public ICollection<ServiceRequest> ServiceRequests { get; set; } = new List<ServiceRequest>();
}

// References (accessed 4 Jun 2026):
// - EF Core entity types: https://learn.microsoft.com/en-us/ef/core/modeling/entity-types
// - Foreign keys: https://learn.microsoft.com/en-us/ef/core/modeling/relationships/foreign-and-principal-keys
// - Loading related data (Client name on contract responses): https://learn.microsoft.com/en-us/ef/core/querying/related-data/
