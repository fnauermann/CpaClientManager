using CpaClientManager.Core.Models;
using OrchardCore.ContentManagement;
using OrchardCore.ContentManagement.Handlers;

namespace CpaClientManager.Core.Handlers;

// Runs after a client has been updated
public sealed class ClientPartHandler : ContentPartHandler<ClientPart>
{
    public override Task UpdatedAsync(UpdateContentContext context, ClientPart part)
    {
        // Changes DisplayText to LegalName property (instead of TitlePart)
        part.ContentItem.DisplayText = part.LegalName;

        part.Apply(); // writes part change back into the stored content item JSON
        return Task.CompletedTask;
    }
}