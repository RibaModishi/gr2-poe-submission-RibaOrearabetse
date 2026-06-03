using System.ComponentModel.DataAnnotations;
using GLMS.Models;

namespace GLMS.ViewModels;

public class CreateContractViewModel
{
    [Required]
    [Display(Name = "Client")]
    public int ClientId { get; set; }

    [Required]
    [DataType(DataType.Date)]
    public DateTime StartDate { get; set; } = DateTime.Today;

    [Required]
    [DataType(DataType.Date)]
    public DateTime EndDate { get; set; } = DateTime.Today.AddYears(1);

    [Required]
    public ContractStatus Status { get; set; } = ContractStatus.Draft;

    [Required]
    [StringLength(100)]
    [Display(Name = "Service level")]
    public string ServiceLevel { get; set; } = string.Empty;

    [Required(ErrorMessage = "Signed agreement PDF is required.")]
    [Display(Name = "Signed agreement (PDF only)")]
    public IFormFile? SignedAgreement { get; set; }
}
