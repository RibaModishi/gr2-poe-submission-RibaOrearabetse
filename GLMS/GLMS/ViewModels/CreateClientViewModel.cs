using System.ComponentModel.DataAnnotations;

namespace GLMS.ViewModels;

public class CreateClientViewModel
{
    [Required]
    [StringLength(200)]
    public string Name { get; set; } = string.Empty;

    [StringLength(500)]
    [Display(Name = "Contact details")]
    public string? ContactDetails { get; set; }

    [StringLength(100)]
    public string? Region { get; set; }
}
