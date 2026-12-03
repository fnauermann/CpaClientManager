using System.ComponentModel.DataAnnotations;
namespace CpaClientManager.Core.ViewModels;

// Holds client values for edit form and detail page, including validation rules
public class ClientPartViewModel
{
    [Required]
    [Display(Name = "Legal Name")]
    public string LegalName { get; set; } = string.Empty;
    
    [Required]
    [Display(Name = "Tax Id")]
    public string TaxId { get; set; } = string.Empty;
    
    [Required]
    // A regex is used because the [EmailAddress] attribute did not reject invalid input in this setup
    [RegularExpression(@"^[^@\s]+@[^@\s]+\.[^@\s]+$", ErrorMessage = "Please enter a valid email address.")]
    public string Email { get; set; } = string.Empty;
}