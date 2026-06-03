using System.ComponentModel.DataAnnotations;
using GLMS.Models;

namespace GLMS.ViewModels;

public class EditContractViewModel
{
    public int ContractId { get; set; }

    [Required]
    [Display(Name = "Client")]
    public int ClientId { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime EndDate { get; set; }

    [Required]
    public ContractStatus Status { get; set; }

    [Required]
    [StringLength(100)]
    [Display(Name = "Service level")]
    public string ServiceLevel { get; set; } = string.Empty;

    public string? CurrentSignedAgreementFileName { get; set; }

    [Display(Name = "Replace signed agreement (PDF only)")]
    public IFormFile? SignedAgreement { get; set; }
}
