using GLMS.Models;

namespace GLMS.Api.Repositories;

// lists what the db layer must do - keeps sql/ef out of controllers and mostly out of services too
public interface IContractRepository
{
    Task<IReadOnlyList<Contract>> GetFilteredAsync(
        ContractStatus? status,
        DateTime? from,
        DateTime? to,
        CancellationToken ct = default);

    Task<Contract?> GetByIdAsync(int contractId, CancellationToken ct = default);

    Task<bool> ClientExistsAsync(int clientId, CancellationToken ct = default);

    Task<Contract> AddAsync(Contract contract, CancellationToken ct = default);

    Task<Contract?> UpdateStatusAsync(int contractId, ContractStatus status, CancellationToken ct = default);

    // full edit + pdf filename update (part 3 mvc refactor)
    Task<Contract?> UpdateAsync(Contract contract, CancellationToken ct = default);

    Task<Contract?> SetSignedAgreementFileNameAsync(int contractId, string fileName, CancellationToken ct = default);
}

// References (accessed 4 Jun 2026):
// - Repository pattern discussion (MS docs / architecture): https://learn.microsoft.com/en-us/dotnet/architecture/microservices/microservice-ddd-cqrs-patterns/infrastructure-persistence-layer-design
// - IReadOnlyList return type: https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.ireadonlylist-1
// - CancellationToken in async methods: https://learn.microsoft.com/en-us/dotnet/standard/asynchronous-programming-patterns/
