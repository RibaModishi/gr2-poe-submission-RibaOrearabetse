using GLMS.ApiClients;
using GLMS.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GLMS.Controllers;

// part 3 - no db here, calls glms.api for contracts, fx rate, and service request create
[Authorize]
public class ServiceRequestController : Controller
{
    private readonly GlmsApiClient _api;

    public ServiceRequestController(GlmsApiClient api) => _api = api;

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new CreateServiceRequestViewModel();
        await PopulateContractDropdownAsync(model);
        return View(model);
    }

    // js on create page still calls this mvc action, mvc proxies to api exchange-rates endpoint
    [HttpGet]
    public async Task<IActionResult> UsdToZarRate(CancellationToken ct)
    {
        var rate = await _api.GetUsdToZarRateAsync(ct);
        if (rate is null)
            return StatusCode(503, new { error = "Could not load USD/ZAR rate from external API." });

        return Json(new { zarPerUsd = rate.Value });
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateServiceRequestViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateContractDropdownAsync(model);
            return View(model);
        }

        try
        {
            await _api.CreateServiceRequestAsync(new
            {
                model.ContractId,
                model.Description,
                CostUsd = model.CostUsd,
                model.Status
            }, HttpContext.RequestAborted);

            TempData["Message"] = "Service request saved.";
            return RedirectToAction(nameof(Create));
        }
        catch (GlmsApiException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateContractDropdownAsync(model);
            return View(model);
        }
    }

    private async Task PopulateContractDropdownAsync(CreateServiceRequestViewModel vm)
    {
        try
        {
            var contracts = await _api.GetContractsAsync(null, null, null, HttpContext.RequestAborted);
            var items = contracts
                .OrderByDescending(c => c.ContractId)
                .Select(c => new
                {
                    c.ContractId,
                    Label = "#" + c.ContractId + " — " + c.ClientName + " (" + c.Status + ")"
                })
                .ToList();

            vm.ContractId = vm.ContractId == 0 && items.Any() ? items.First().ContractId : vm.ContractId;
            ViewBag.ContractId = new SelectList(items, "ContractId", "Label", vm.ContractId);
        }
        catch (GlmsApiException ex)
        {
            ViewBag.ApiError = ex.Message;
            ViewBag.ContractId = new SelectList(Array.Empty<object>(), "ContractId", "Label");
        }
    }
}

// References (accessed 5 Jun 2026):
// - HttpClient in ASP.NET Core: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-requests
// - MVC controller actions: https://learn.microsoft.com/en-us/aspnet/core/mvc/controllers/actions
// - Returning JSON from MVC: https://learn.microsoft.com/en-us/aspnet/core/web-api/advanced/formatting
