using GLMS.Api.Dtos;
using GLMS.Api.Repositories;
using GLMS.Models;

namespace GLMS.Api.Services;

// maps client entities to dtos for json responses
public class ClientService : IClientService
{
    private readonly IClientRepository _clients;

    public ClientService(IClientRepository clients) => _clients = clients;

    public async Task<IReadOnlyList<ClientResponseDto>> GetClientsAsync(CancellationToken ct = default)
    {
        var rows = await _clients.GetAllAsync(ct);
        return rows.Select(c => new ClientResponseDto(c.ClientId, c.Name, c.ContactDetails, c.Region)).ToList();
    }

    public async Task<ClientResponseDto> CreateClientAsync(CreateClientRequestDto request, CancellationToken ct = default)
    {
        var entity = new Client
        {
            Name = request.Name,
            ContactDetails = request.ContactDetails,
            Region = request.Region
        };
        var saved = await _clients.AddAsync(entity, ct);
        return new ClientResponseDto(saved.ClientId, saved.Name, saved.ContactDetails, saved.Region);
    }
}

// References (accessed 5 Jun 2026):
// - Service layer: https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/microservice-application-layer-implementation-web-api
