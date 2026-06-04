using GLMS.Api.Dtos;
using GLMS.Api.Services;
using GLMS.Models;
using Microsoft.AspNetCore.Mvc;

namespace GLMS.Api.Controllers;

// part 3 contract api - thin controller, no dbcontext here (that lives in repository layer)
[ApiController]
[Route("api/contracts")]
[Produces("application/json")]
public class ContractsController : ControllerBase
{
    private readonly IContractService _contracts;

    public ContractsController(IContractService contracts)
    {
        _contracts = contracts;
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
}

// References (accessed 4 Jun 2026):
// - Web API controllers: https://learn.microsoft.com/en-us/aspnet/core/web-api/
// - ApiController attribute: https://learn.microsoft.com/en-us/aspnet/core/web-api/#apicontroller-attribute
// - Route templates [Route("api/contracts")]: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/routing
// - HttpGet HttpPost HttpPatch attributes: https://learn.microsoft.com/en-us/aspnet/core/web-api/action-return-types
// - [FromQuery] binding for filters: https://learn.microsoft.com/en-us/aspnet/core/mvc/models/model-binding
// - CreatedAtAction (201 responses): https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase.createdataction
// - ProducesResponseType for swagger: https://learn.microsoft.com/en-us/aspnet/core/web-api/advanced/formatting#response-format-negotiation
// - CancellationToken in controllers: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/best-practices#do-not-block-async-requests
