using OrchardCore.Security.Permissions;

namespace CpaClientManager.Core;

// Declares permissions of this module so they appear in the role settings
public sealed class Permissions : IPermissionProvider
{
    // The right to see the client list
    public static readonly Permission ViewClients = new("ViewClients", "View clients");

    // Tells Orchard which permissions this module offers
    public Task<IEnumerable<Permission>> GetPermissionsAsync() =>
    Task.FromResult<IEnumerable<Permission>>(new[] { ViewClients });

    // By default only the Administrator role gets this permission
    public IEnumerable<PermissionStereotype> GetDefaultStereotypes() =>
        new[]
        {
        new PermissionStereotype
        {
            Name = "Administrator",
            Permissions = new[] { ViewClients }
        }
        };
}
