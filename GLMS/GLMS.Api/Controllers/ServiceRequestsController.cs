using GLMS.Api.Dtos;
using GLMS.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GLMS.Api.Controllers;

// service request create - usd cost converted to zar inside service layer
[ApiController]
[Authorize]
[Route("api/service-requests")]
[Produces("application/json")]
public class ServiceRequestsController : ControllerBase
{
    private readonly IServiceRequestService _requests;

    public ServiceRequestsController(IServiceRequestService requests) => _requests = requests;

    [HttpPost]
    [ProducesResponseType(typeof(ServiceRequestResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ServiceRequestResponseDto>> Create(
        [FromBody] CreateServiceRequestRequestDto request,
        CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var (result, error) = await _requests.CreateAsync(request, ct);
        if (error is not null)
            return BadRequest(new { error });

        return Created(string.Empty, result);
    }
}

// References (accessed 5 Jun 2026):
// - Web API POST: https://learn.microsoft.com/en-us/aspnet/core/web-api/action-return-types
