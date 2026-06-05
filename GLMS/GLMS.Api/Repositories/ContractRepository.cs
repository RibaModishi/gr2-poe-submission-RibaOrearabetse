using GLMS.Data;
using GLMS.Models;
using Microsoft.EntityFrameworkCore;

namespace GLMS.Api.Repositories;

// only place in the api that should talk to glmsdbcontext for contracts (rubric repository layer)
public class ContractRepository : IContractRepository
{
    private readonly GlmsDbContext _db;

    public ContractRepository(GlmsDbContext db)
    {
        _db = db;
    }

    public async Task<IReadOnlyList<Contract>> GetFilteredAsync(
        ContractStatus? status,
        DateTime? from,
        DateTime? to,
        CancellationToken ct = default)
    {
        IQueryable<Contract> q = _db.Contracts.Include(c => c.Client);

        if (status.HasValue)
            q = q.Where(c => c.Status == status.Value);

        // copied filter logic from part 2 ContractQueryService - overlap date range
        if (from.HasValue && to.HasValue)
        {
            var start = from.Value.Date;
            var end = to.Value.Date;
            q = q.Where(c => c.StartDate.Date <= end && c.EndDate.Date >= start);
        }
        else if (from.HasValue)
        {
            var start = from.Value.Date;
            q = q.Where(c => c.EndDate.Date >= start);
        }
        else if (to.HasValue)
        {
            var end = to.Value.Date;
            q = q.Where(c => c.StartDate.Date <= end);
        }

        return await q.OrderByDescending(c => c.StartDate).ToListAsync(ct);
    }

    public Task<Contract?> GetByIdAsync(int contractId, CancellationToken ct = default) =>
        _db.Contracts
            .Include(c => c.Client)
            .FirstOrDefaultAsync(c => c.ContractId == contractId, ct);

    public Task<bool> ClientExistsAsync(int clientId, CancellationToken ct = default) =>
        _db.Clients.AnyAsync(c => c.ClientId == clientId, ct);

    public async Task<Contract> AddAsync(Contract contract, CancellationToken ct = default)
    {
        _db.Contracts.Add(contract);
        await _db.SaveChangesAsync(ct);
        return contract;
    }

    public async Task<Contract?> UpdateStatusAsync(int contractId, ContractStatus status, CancellationToken ct = default)
    {
        var contract = await _db.Contracts.FirstOrDefaultAsync(c => c.ContractId == contractId, ct);
        if (contract is null)
            return null;

        contract.Status = status;
        await _db.SaveChangesAsync(ct);
        return contract;
    }

    // entity already tracked from GetByIdAsync - just save changes
    public async Task<Contract?> UpdateAsync(Contract contract, CancellationToken ct = default)
    {
        await _db.SaveChangesAsync(ct);
        return contract;
    }

    public async Task<Contract?> SetSignedAgreementFileNameAsync(int contractId, string fileName, CancellationToken ct = default)
    {
        var contract = await _db.Contracts.FirstOrDefaultAsync(c => c.ContractId == contractId, ct);
        if (contract is null)
            return null;

        contract.SignedAgreementFileName = fileName;
        await _db.SaveChangesAsync(ct);
        return contract;
    }
}

// References (accessed 4 Jun 2026):
// - EF Core querying (Where, Include): https://learn.microsoft.com/en-us/ef/core/querying/
// - EF Core async queries: https://learn.microsoft.com/en-us/ef/core/querying/async
// - IQueryable basics: https://learn.microsoft.com/en-us/dotnet/csharp/programming-guide/concepts/linq/query-expression-basics
// - SaveChangesAsync: https://learn.microsoft.com/en-us/ef/core/saving/
// - FirstOrDefaultAsync: https://learn.microsoft.com/en-us/dotnet/api/microsoft.entityframeworkcore.entityframeworkqueryableextensions.firstordefaultasync
