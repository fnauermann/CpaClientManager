using OrchardCore.ContentManagement;

namespace CpaClientManager.Core.Models;

// Data model for a client
public class ClientPart : ContentPart
{
    public string LegalName { get; set; } = string.Empty;
    public string TaxId { get; set; } = string.Empty;
    public string Email { get; set; } = string.Empty;
}