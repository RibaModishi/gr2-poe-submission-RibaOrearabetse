using GLMS.Api.Dtos;
using GLMS.Api.Services;
using GLMS.Models;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GLMS.Api.Controllers;

// part 3 contract api - thin controller, no dbcontext here (that lives in repository layer)
// [Authorize] = jwt required (mvc sends bearer token)
[ApiController]
[Authorize]
[Route("api/contracts")]
public class ContractsController : ControllerBase
{
    private readonly IContractService _contracts;
    private readonly SignedAgreementStorageService _pdfStorage;

    public ContractsController(IContractService contracts, SignedAgreementStorageService pdfStorage)
    {
        _contracts = contracts;
        _pdfStorage = pdfStorage;
    }

    // GET /api/contracts?status=&from=&to=  (same filter idea as admin page in part 2)
    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ContractResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ContractResponseDto>>> GetContracts(
        [FromQuery] ContractStatus? status,
        [FromQuery] DateTime? from,
        [FromQuery] DateTime? to,
        CancellationToken ct)
    {
        if (from.HasValue && to.HasValue && to.Value.Date < from.Value.Date)
            return BadRequest(new { error = "The 'to' date cannot be before the 'from' date." });

        var list = await _contracts.GetContractsAsync(status, from, to, ct);
        return Ok(list);
    }

    // extra endpoint - handy for CreatedAtAction after POST and for swagger demos
    [HttpGet("{id:int}")]
    [ProducesResponseType(typeof(ContractResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ContractResponseDto>> GetContract(int id, CancellationToken ct)
    {
        var contract = await _contracts.GetContractAsync(id, ct);
        if (contract is null)
            return NotFound(new { error = $"Contract {id} was not found." });

        return Ok(contract);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ContractResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ContractResponseDto>> CreateContract(
        [FromBody] CreateContractRequestDto request,
        CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (result, error) = await _contracts.CreateContractAsync(request, ct);
        if (error is not null)
            return BadRequest(new { error });

        // 201 not 200 - rubric mentions proper status codes
        return CreatedAtAction(nameof(GetContract), new { id = result!.ContractId }, result);
    }

    // PATCH = change one bit (status) without replacing whole contract
    [HttpPatch("{id:int}/status")]
    [ProducesResponseType(typeof(ContractResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ContractResponseDto>> UpdateStatus(
        int id,
        [FromBody] UpdateContractStatusRequestDto request,
        CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (result, error, notFound) = await _contracts.UpdateStatusAsync(id, request, ct);
        if (notFound)
            return NotFound(new { error = $"Contract {id} was not found." });
        if (error is not null)
            return BadRequest(new { error });

        return Ok(result);
    }

    // PUT for mvc edit - replaces whole contract fields
    [HttpPut("{id:int}")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(ContractResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ContractResponseDto>> UpdateContract(
        int id,
        [FromBody] UpdateContractRequestDto request,
        CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (result, error, notFound) = await _contracts.UpdateContractAsync(id, request, ct);
        if (notFound)
            return NotFound(new { error = $"Contract {id} was not found." });
        if (error is not null)
            return BadRequest(new { error });

        return Ok(result);
    }

    // pdf upload - mvc sends multipart after create or on edit
    [HttpPost("{id:int}/signed-agreement")]
    [Consumes("multipart/form-data")]
    [Produces("application/json")]
    [ProducesResponseType(typeof(ContractResponseDto), StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<ActionResult<ContractResponseDto>> UploadSignedAgreement(
        int id,
        IFormFile file,
        CancellationToken ct)
    {
        if (file is null || file.Length == 0)
            return BadRequest(new { error = "A PDF file is required." });

        var (result, error, notFound) = await _contracts.UploadSignedAgreementAsync(id, file, ct);
        if (notFound)
            return NotFound(new { error = $"Contract {id} was not found." });
        if (error is not null)
            return BadRequest(new { error });

        return Ok(result);
    }

    // stream pdf back - mvc download action proxies this
    [HttpGet("{id:int}/signed-agreement")]
    [Produces("application/pdf")]
    [ProducesResponseType(StatusCodes.Status200OK)]
    [ProducesResponseType(StatusCodes.Status404NotFound)]
    public async Task<IActionResult> DownloadSignedAgreement(int id, CancellationToken ct)
    {
        var contract = await _contracts.GetContractAsync(id, ct);
        if (contract is null)
            return NotFound(new { error = $"Contract {id} was not found." });

        var fullPath = _pdfStorage.GetFullPath(contract.SignedAgreementFileName);
        if (fullPath is null)
            return NotFound(new { error = "Signed agreement file was not found." });

        var downloadName = $"contract-{contract.ContractId}-signed.pdf";
        return PhysicalFile(fullPath, "application/pdf", downloadName);
    }
}

// References (accessed 4-5 Jun 2026):
// - Web API controllers: https://learn.microsoft.com/en-us/aspnet/core/web-api/
// - ApiController attribute: https://learn.microsoft.com/en-us/aspnet/core/web-api/#apicontroller-attribute
// - Route templates [Route("api/contracts")]: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/routing
// - HttpGet HttpPost HttpPut HttpPatch: https://learn.microsoft.com/en-us/aspnet/core/web-api/action-return-types
// - [FromQuery] binding for filters: https://learn.microsoft.com/en-us/aspnet/core/mvc/models/model-binding
// - File upload multipart/form-data: https://learn.microsoft.com/en-us/aspnet/core/mvc/models/file-uploads
// - PhysicalFile for pdf download: https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase.physicalfile
// - CreatedAtAction (201 responses): https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase.createdataction
// - ProducesResponseType for swagger: https://learn.microsoft.com/en-us/aspnet/core/web-api/advanced/formatting#response-format-negotiation
// - CancellationToken in controllers: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/best-practices#do-not-block-async-requests
