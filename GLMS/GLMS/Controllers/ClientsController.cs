using GLMS.Data;
using GLMS.Models;
using GLMS.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GLMS.Controllers;

[Authorize]
public class ClientsController : Controller
{
    private readonly GlmsDbContext _db;

    public ClientsController(GlmsDbContext db)
    {
        _db = db;
    }

    [HttpGet]
    public IActionResult Create() => View(new CreateClientViewModel());

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateClientViewModel model)
    {
        if (!ModelState.IsValid)
            return View(model);

        var client = new Client
        {
            Name = model.Name,
            ContactDetails = model.ContactDetails,
            Region = model.Region
        };

        _db.Clients.Add(client);
        await _db.SaveChangesAsync();

        TempData["Message"] = "Client added.";
        return RedirectToAction("Create", "Contracts");
    }
}
