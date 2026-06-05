using GLMS.Models;

namespace GLMS.Api.Repositories;

public interface IClientRepository
{
    Task<IReadOnlyList<Client>> GetAllAsync(CancellationToken ct = default);
    Task<Client> AddAsync(Client client, CancellationToken ct = default);
}

// References (accessed 5 Jun 2026):
// - Repository pattern: https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-design
