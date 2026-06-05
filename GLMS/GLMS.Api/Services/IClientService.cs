using GLMS.Api.Dtos;

namespace GLMS.Api.Services;

// clients api - list for dropdowns + create from mvc
public interface IClientService
{
    Task<IReadOnlyList<ClientResponseDto>> GetClientsAsync(CancellationToken ct = default);
    Task<ClientResponseDto> CreateClientAsync(CreateClientRequestDto request, CancellationToken ct = default);
}

// References (accessed 5 Jun 2026):
// - Dependency injection interfaces: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection

