using GLMS.Models;

namespace GLMS.ViewModels;

// admin search results from api (replaces ef Contract entity on the view)
public class ContractListItemVm
{
    public int ContractId { get; set; }
    public string ClientName { get; set; } = string.Empty;
    public DateTime StartDate { get; set; }
    public DateTime EndDate { get; set; }
    public ContractStatus Status { get; set; }
    public string ServiceLevel { get; set; } = string.Empty;
    public string? SignedAgreementFileName { get; set; }
}

// References (accessed 5 Jun 2026):
// - MVC view models: https://learn.microsoft.com/en-us/aspnet/core/mvc/views/overview#view-data
