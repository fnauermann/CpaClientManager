using CpaClientManager.Core.Models;
using CpaClientManager.Core.ViewModels;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Authorization;
using OrchardCore.ContentManagement;
using OrchardCore.ContentManagement.Records;
using YesSql;

namespace CpaClientManager.Core.Controllers;

// Controller for the Client List Page
public sealed class ClientController : Controller
{
    private readonly ISession _session;

    private readonly IAuthorizationService _authorizationService;

    public ClientController(ISession session, IAuthorizationService authorizationService)
    {
        _session = session;
        _authorizationService = authorizationService;
    }

    [Route("clients")]
    public async Task<IActionResult> Index()
    {
        // Denies access before any data is queried
        if (!await _authorizationService.AuthorizeAsync(User, Permissions.ViewClients))
        {
            return Forbid();
        }

        var contentItems = await _session
            .Query<ContentItem, ContentItemIndex>(index => index.ContentType == "Client" && index.Published)
            .ListAsync();

        var viewModels = contentItems.Select(item =>
        {
            var part = item.As<ClientPart>();
            return new ClientListItemViewModel
            {
                ContentItemId = item.ContentItemId,
                LegalName = part.LegalName,
                TaxId = part.TaxId,
                Email = part.Email
            };
        }).ToList();

        return View(viewModels);
    }
}