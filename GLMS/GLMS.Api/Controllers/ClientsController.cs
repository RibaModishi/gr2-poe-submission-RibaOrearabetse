using GLMS.Api.Dtos;
using GLMS.Api.Services;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace GLMS.Api.Controllers;

// clients endpoints for mvc create client + contract dropdowns
[ApiController]
[Authorize]
[Route("api/clients")]
[Produces("application/json")]
public class ClientsController : ControllerBase
{
    private readonly IClientService _clients;

    public ClientsController(IClientService clients) => _clients = clients;

    [HttpGet]
    [ProducesResponseType(typeof(IReadOnlyList<ClientResponseDto>), StatusCodes.Status200OK)]
    public async Task<ActionResult<IReadOnlyList<ClientResponseDto>>> GetClients(CancellationToken ct)
    {
        var list = await _clients.GetClientsAsync(ct);
        return Ok(list);
    }

    [HttpPost]
    [ProducesResponseType(typeof(ClientResponseDto), StatusCodes.Status201Created)]
    [ProducesResponseType(StatusCodes.Status400BadRequest)]
    public async Task<ActionResult<ClientResponseDto>> CreateClient(
        [FromBody] CreateClientRequestDto request,
        CancellationToken ct)
    {
        if (!ModelState.IsValid)
            return BadRequest(ModelState);

        var created = await _clients.CreateClientAsync(request, ct);
        return CreatedAtAction(nameof(GetClients), new { id = created.ClientId }, created);
    }
}

// References (accessed 5 Jun 2026):
// - Web API controllers: https://learn.microsoft.com/en-us/aspnet/core/web-api/
// - [Authorize] on controllers: https://learn.microsoft.com/en-us/aspnet/core/security/authorization/simple
// - CreatedAtAction: https://learn.microsoft.com/en-us/dotnet/api/microsoft.aspnetcore.mvc.controllerbase.createdataction
