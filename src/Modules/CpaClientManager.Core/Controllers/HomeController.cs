using Microsoft.AspNetCore.Mvc;

namespace CpaClientManager.Core.Controllers;

// Controller for the Home Page 
public sealed class HomeController : Controller
{
    [Route("")]
    public IActionResult Index()
    {
        return View();
    }
}