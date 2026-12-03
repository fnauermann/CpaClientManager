namespace CpaClientManager.Core.ViewModels;

// Holds client values for client list
public class ClientListItemViewModel
{
    public string ContentItemId { get; set; } = string.Empty;
    public string LegalName { get; set; } = string.Empty;
    public string TaxId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}