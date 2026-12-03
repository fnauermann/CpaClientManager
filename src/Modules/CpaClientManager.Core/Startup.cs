using CpaClientManager.Core.Drivers;
using CpaClientManager.Core.Handlers;
using CpaClientManager.Core.Models;
using Microsoft.Extensions.DependencyInjection;
using OrchardCore.ContentManagement;
using OrchardCore.ContentManagement.Display.ContentDisplay;
using OrchardCore.Data.Migration;
using OrchardCore.Modules;
using OrchardCore.Security.Permissions;

namespace CpaClientManager.Core;

// Registers the services of this module with Orchard
public sealed class Startup : StartupBase
{
    public override void ConfigureServices(IServiceCollection services)
    {
        // Makes the C#-class ClientPart known to Orchard as a content part and adds driver and handler
        services.AddContentPart<ClientPart>().UseDisplayDriver<ClientPartDisplayDriver>().AddHandler<ClientPartHandler>();

        // Registers the migration that creates the "Client" content type
        services.AddDataMigration<Migrations>();

        // Registers the ViewClients permission so it can be assigned to roles in the admin
        services.AddPermissionProvider<Permissions>();
    }
}
