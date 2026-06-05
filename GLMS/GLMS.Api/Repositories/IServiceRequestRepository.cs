using GLMS.Models;

namespace GLMS.Api.Repositories;

// service request repo - small cos we only have create endpoint so far
public interface IServiceRequestRepository
{
    Task<ServiceRequest> AddAsync(ServiceRequest request, CancellationToken ct = default);
}

// References (accessed 5 Jun 2026):
// - Repository pattern: https://learn.microsoft.com/en-us/ef/core/
