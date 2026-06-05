using GLMS.ApiClients;
using GLMS.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GLMS.Controllers;

// thin controller - posts to api/clients then redirects to contract create
[Authorize]
public class ClientsController : Controller
{
    private readonly GlmsApiClient _api;

    public ClientsController(GlmsApiClient api) => _api = api;

    [HttpGet]
    public IActionResult Create() => View(new CreateClientViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateClientViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        try
        {
            await _api.CreateClientAsync(new
            {
                model.Name,
                model.ContactDetails,
                model.Region
            }, HttpContext.RequestAborted);
        }
        catch (GlmsApiException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(model);
        }

        TempData["Message"] = "Client added.";
        return RedirectToAction("Create", "Contracts");
    }
}

// References (accessed 5 Jun 2026):
// - HttpClient from MVC: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-requests
// - MVC model validation: https://learn.microsoft.com/en-us/aspnet/core/mvc/models/validation
