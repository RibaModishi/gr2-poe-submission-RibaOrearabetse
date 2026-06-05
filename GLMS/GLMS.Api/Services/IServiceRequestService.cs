using GLMS.Api.Dtos;

namespace GLMS.Api.Services;

// create only - workflow + fx conversion happen in implementation
public interface IServiceRequestService
{
    Task<(ServiceRequestResponseDto? Result, string? Error)> CreateAsync(
        CreateServiceRequestRequestDto request,
        CancellationToken ct = default);
}

// References (accessed 5 Jun 2026):
// - Service interfaces + DI: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/dependency-injection

