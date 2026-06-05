using GLMS.ApiClients;
using GLMS.Models;
using GLMS.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GLMS.Controllers;

// admin contract search - data comes from api now not ef
[Authorize]
public class AdminContractsController : Controller
{
    private readonly GlmsApiClient _api;

    public AdminContractsController(GlmsApiClient api) => _api = api;

    [HttpGet]
    public async Task<IActionResult> Index(ContractStatus? status, DateTime? from, DateTime? to)
    {
        ViewBag.Status = new SelectList(Enum.GetValues<ContractStatus>(), status);
        ViewBag.From = from?.ToString("yyyy-MM-dd");
        ViewBag.To = to?.ToString("yyyy-MM-dd");

        try
        {
            // same filter params as before - api runs the query now not ContractQueryService
            var rows = await _api.GetContractsAsync(status, from, to, HttpContext.RequestAborted);
            var list = rows.Select(c => new ContractListItemVm
            {
                ContractId = c.ContractId,
                ClientName = c.ClientName,
                StartDate = c.StartDate,
                EndDate = c.EndDate,
                Status = c.Status,
                ServiceLevel = c.ServiceLevel,
                SignedAgreementFileName = c.SignedAgreementFileName
            }).ToList();

            return View(list);
        }
        catch (GlmsApiException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            return View(Array.Empty<ContractListItemVm>());
        }
    }
}

// References (accessed 5 Jun 2026):
// - HttpClient from MVC: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-requests
// - Query string binding: https://learn.microsoft.com/en-us/aspnet/core/mvc/models/model-binding
