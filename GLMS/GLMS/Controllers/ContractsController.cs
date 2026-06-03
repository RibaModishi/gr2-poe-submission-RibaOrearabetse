using GLMS.Data;
using GLMS.Models;
using GLMS.Services;
using GLMS.ViewModels;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;

namespace GLMS.Controllers;

[Authorize]
public class ContractsController : Controller
{
    private readonly GlmsDbContext _db;
    private readonly SignedAgreementStorageService _pdfStorage;

    public ContractsController(GlmsDbContext db, SignedAgreementStorageService pdfStorage)
    {
        _db = db;
        _pdfStorage = pdfStorage;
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

        string storedName;
        try
        {
            storedName = await _pdfStorage.SavePdfAsync(model.SignedAgreement!, HttpContext.RequestAborted);
        }
        catch (ArgumentException ex)
        {
            ModelState.AddModelError(nameof(model.SignedAgreement), ex.Message);
            await PopulateClientDropdownAsync(model.ClientId);
            return View(model);
        }

        var contract = new Contract
        {
            ClientId = model.ClientId,
            StartDate = model.StartDate,
            EndDate = model.EndDate,
            Status = model.Status,
            ServiceLevel = model.ServiceLevel,
            SignedAgreementFileName = storedName
        };

        _db.Contracts.Add(contract);
        await _db.SaveChangesAsync();

        TempData["Message"] = "Contract saved with signed agreement.";
        return RedirectToAction(nameof(Edit), new { id = contract.ContractId });
    }

    [HttpGet]
    public async Task<IActionResult> Edit(int id)
    {
        var contract = await _db.Contracts.FindAsync(id);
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

        var contract = await _db.Contracts.FindAsync(id);
        if (contract is null)
            return NotFound();

        contract.ClientId = model.ClientId;
        contract.StartDate = model.StartDate;
        contract.EndDate = model.EndDate;
        contract.Status = model.Status;
        contract.ServiceLevel = model.ServiceLevel;

        if (model.SignedAgreement is not null && model.SignedAgreement.Length > 0)
        {
            try
            {
                var newName = await _pdfStorage.SavePdfAsync(model.SignedAgreement, HttpContext.RequestAborted);
                _pdfStorage.TryDelete(contract.SignedAgreementFileName);
                contract.SignedAgreementFileName = newName;
                model.CurrentSignedAgreementFileName = newName;
            }
            catch (ArgumentException ex)
            {
                ModelState.AddModelError(nameof(model.SignedAgreement), ex.Message);
                await PopulateClientDropdownAsync(model.ClientId);
                return View(model);
            }
        }

        await _db.SaveChangesAsync();
        TempData["Message"] = "Contract updated.";
        return RedirectToAction(nameof(Edit), new { id });
    }

    [HttpGet]
    public async Task<IActionResult> Download(int id)
    {
        var contract = await _db.Contracts.AsNoTracking().FirstOrDefaultAsync(c => c.ContractId == id);
        if (contract is null)
            return NotFound();

        var fullPath = _pdfStorage.GetFullPath(contract.SignedAgreementFileName);
        if (fullPath is null)
            return NotFound();

        var downloadName = $"contract-{contract.ContractId}-signed.pdf";
        return PhysicalFile(fullPath, "application/pdf", downloadName);
    }

    private async Task PopulateClientDropdownAsync(int selectedClientId)
    {
        var clients = await _db.Clients
            .OrderBy(c => c.Name)
            .Select(c => new { c.ClientId, c.Name })
            .ToListAsync();

        ViewBag.ClientId = new SelectList(clients, "ClientId", "Name", selectedClientId);
    }
}
