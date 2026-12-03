using CpaClientManager.Core.Models;
using CpaClientManager.Core.ViewModels;
using OrchardCore.ContentManagement.Display.ContentDisplay;
using OrchardCore.ContentManagement.Display.Models;
using OrchardCore.DisplayManagement.Views;

namespace CpaClientManager.Core.Drivers;

// Connects ClientPart with its admin editor and frontend display
public sealed class ClientPartDisplayDriver : ContentPartDisplayDriver<ClientPart>
{
    // Builds the admin edit form and fills it with the stored values
    public override IDisplayResult Edit(ClientPart part, BuildPartEditorContext context)
    {
        return Initialize<ClientPartViewModel>(GetEditorShapeType(context), vm =>
        {
            vm.LegalName = part.LegalName;
            vm.TaxId = part.TaxId;
            vm.Email = part.Email;
        });
    }

    // Reads the submitted form into the view model
    public override async Task<IDisplayResult> UpdateAsync(ClientPart part, UpdatePartEditorContext context)
    {
        var vm = new ClientPartViewModel();
        await context.Updater.TryUpdateModelAsync(vm, Prefix); // Prefix keeps field names unique per part

        // Copies the submitted values into the part
        part.LegalName = vm.LegalName;
        part.TaxId = vm.TaxId;
        part.Email = vm.Email;

        // Re-renders the editor so validation errors are shown
        return Edit(part, context);
    }

    // Display client in frontend
    public override IDisplayResult Display(ClientPart part, BuildPartDisplayContext context)
    {
        return Initialize<ClientPartViewModel>(GetDisplayShapeType(context), vm =>
        {
            vm.LegalName = part.LegalName;
            vm.TaxId = part.TaxId;
            vm.Email = part.Email;
        })
        .Location("Detail", "Content:1");
    }
}