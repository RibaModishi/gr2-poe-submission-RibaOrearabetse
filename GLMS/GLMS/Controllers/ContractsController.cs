using GLMS.ApiClients;
using GLMS.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;

namespace GLMS.Controllers;

// part 3 refactor - no dbcontext, all data via glms.api httpclient
[Authorize]
public class ContractsController : Controller
{
    private readonly GlmsApiClient _api;
    private readonly Services.FileTypeValidator _pdfValidator; // still check pdf extension before upload

    public ContractsController(GlmsApiClient api, Services.FileTypeValidator pdfValidator)
    {
        _api = api;
        _pdfValidator = pdfValidator;
    }

    [HttpGet]
    public async Task<IActionResult> Create()
    {
        var model = new CreateContractViewModel();
        await PopulateClientDropdownAsync(model.ClientId);
        return View(model);
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Create(CreateContractViewModel model)
    {
        if (!ModelState.IsValid)
        {
            await PopulateClientDropdownAsync(model.ClientId);
            return View(model);
        }

        try
        {
            _pdfValidator.EnsurePdfOnly(model.SignedAgreement!.FileName);
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(nameof(model.SignedAgreement), ex.Message);
            await PopulateClientDropdownAsync(model.ClientId);
            return View(model);
        }

        try
        {
            // step 1: create contract json, step 2: upload pdf to api (same as part 2 flow but over http)
            var created = await _api.CreateContractAsync(new
            {
                model.ClientId,
                model.StartDate,
                model.EndDate,
                model.ServiceLevel,
                model.Status
            }, HttpContext.RequestAborted);

            await _api.UploadSignedAgreementAsync(created.ContractId, model.SignedAgreement!, HttpContext.RequestAborted);

            TempData["Message"] = "Contract saved with signed agreement.";
            return RedirectToAction(nameof(Edit), new { id = created.ContractId });
        }
        catch (GlmsApiException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateClientDropdownAsync(model.ClientId);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        try
        {
            var contract = await _api.GetContractAsync(id, HttpContext.RequestAborted);
            if (contract is null)
                return NotFound();

            var model = new EditContractViewModel
            {
                ContractId = contract.ContractId,
                ClientId = contract.ClientId,
                StartDate = contract.StartDate,
                EndDate = contract.EndDate,
                Status = contract.Status,
                ServiceLevel = contract.ServiceLevel,
                CurrentSignedAgreementFileName = contract.SignedAgreementFileName
            };

            await PopulateClientDropdownAsync(model.ClientId);
            return View(model);
        }
        catch (GlmsApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return NotFound();
        }
    }

    [HttpPost]
    [ValidateAntiForgeryToken]
    public async Task<IActionResult> Edit(int id, EditContractViewModel model)
    {
        if (id != model.ContractId)
            return BadRequest();

        if (!ModelState.IsValid)
        {
            await PopulateClientDropdownAsync(model.ClientId);
            return View(model);
        }

        if (model.SignedAgreement is not null && model.SignedAgreement.Length > 0)
        {
            try
            {
                _pdfValidator.EnsurePdfOnly(model.SignedAgreement.FileName);
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(nameof(model.SignedAgreement), ex.Message);
                await PopulateClientDropdownAsync(model.ClientId);
                return View(model);
            }
        }

        try
        {
            var updated = await _api.UpdateContractAsync(id, new
            {
                model.ClientId,
                model.StartDate,
                model.EndDate,
                model.Status,
                model.ServiceLevel
            }, HttpContext.RequestAborted);

            if (model.SignedAgreement is not null && model.SignedAgreement.Length > 0)
            {
                await _api.UploadSignedAgreementAsync(id, model.SignedAgreement, HttpContext.RequestAborted);
                model.CurrentSignedAgreementFileName = updated.SignedAgreementFileName;
            }

            TempData["Message"] = "Contract updated.";
            return RedirectToAction(nameof(Edit), new { id });
        }
        catch (GlmsApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return NotFound();
        }
        catch (GlmsApiException ex)
        {
            ModelState.AddModelError(string.Empty, ex.Message);
            await PopulateClientDropdownAsync(model.ClientId);
            return View(model);
        }
    }

    [HttpGet]
    public async Task<IActionResult> Download(int id)
    {
        try
        {
            var contract = await _api.GetContractAsync(id, HttpContext.RequestAborted);
            if (contract is null || string.IsNullOrEmpty(contract.SignedAgreementFileName))
                return NotFound();

            var stream = await _api.DownloadSignedAgreementAsync(id, HttpContext.RequestAborted);
            var downloadName = $"contract-{contract.ContractId}-signed.pdf";
            return File(stream, "application/pdf", downloadName);
        }
        catch (GlmsApiException ex) when (ex.StatusCode == System.Net.HttpStatusCode.NotFound)
        {
            return NotFound();
        }
    }

    private async Task PopulateClientDropdownAsync(int selectedClientId)
    {
        try
        {
            var clients = await _api.GetClientsAsync(HttpContext.RequestAborted);
            ViewBag.ClientId = new SelectList(clients, "ClientId", "Name", selectedClientId);
        }
        catch (GlmsApiException ex)
        {
            ViewBag.ApiError = ex.Message;
            ViewBag.ClientId = new SelectList(Array.Empty<object>(), "ClientId", "Name");
        }
    }
}

// References (accessed 5 Jun 2026):
// - HttpClient typed client: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-requests
// - MVC controller actions: https://learn.microsoft.com/en-us/aspnet/core/mvc/controllers/actions
// - File uploads in MVC: https://learn.microsoft.com/en-us/aspnet/core/mvc/models/file-uploads
// - Anti-forgery tokens: https://learn.microsoft.com/en-us/aspnet/core/security/anti-request-forgery
