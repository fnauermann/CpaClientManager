using OrchardCore.Security.Permissions;

namespace CpaClientManager.Core;

public sealed class Permissions : IPermissionProvider
{
    // The right to see the client list
    public static readonly Permission ViewClients = new("ViewClients", "View clients");

    public Task<IEnumerable<Permission>> GetPermissionsAsync() =>
    Task.FromResult<IEnumerable<Permission>>(new[] { ViewClients });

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
