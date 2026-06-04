namespace GLMS.Models;

// client row - contracts link back via ClientId fk
public class Client
{
    public int ClientId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? ContactDetails { get; set; }
    public string? Region { get; set; }
    public ICollection<Contract> Contracts { get; set; } = new List<Contract>();
}

// References (accessed 4 Jun 2026):
// - EF Core entity types: https://learn.microsoft.com/en-us/ef/core/modeling/entity-types
// - One-to-many relationships: https://learn.microsoft.com/en-us/ef/core/modeling/relationships/one-to-many
// - ICollection navigation properties: https://learn.microsoft.com/en-us/ef/core/modeling/relationships/navigations
