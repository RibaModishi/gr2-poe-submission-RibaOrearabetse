using GLMS.Data;
using GLMS.Models;

namespace GLMS.Api.Repositories;

// only insert for now - mvc create page is the only consumer
public class ServiceRequestRepository : IServiceRequestRepository
{
    private readonly GlmsDbContext _db;

    public ServiceRequestRepository(GlmsDbContext db) => _db = db;

    public async Task<ServiceRequest> AddAsync(ServiceRequest request, CancellationToken ct = default)
    {
        _db.ServiceRequests.Add(request);
        await _db.SaveChangesAsync(ct);
        return request;
    }
}

// References (accessed 5 Jun 2026):
// - EF Core saving data: https://learn.microsoft.com/en-us/ef/core/saving/

