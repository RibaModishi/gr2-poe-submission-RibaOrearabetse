using GLMS.Data;
using GLMS.Models;
using Microsoft.EntityFrameworkCore;

namespace GLMS.Api.Repositories;

// simple client crud for mvc refactor
public class ClientRepository : IClientRepository
{
    private readonly GlmsDbContext _db;

    public ClientRepository(GlmsDbContext db) => _db = db;

    public async Task<IReadOnlyList<Client>> GetAllAsync(CancellationToken ct = default) =>
        await _db.Clients.OrderBy(c => c.Name).ToListAsync(ct);

    public async Task<Client> AddAsync(Client client, CancellationToken ct = default)
    {
        _db.Clients.Add(client);
        await _db.SaveChangesAsync(ct);
        return client;
    }
}

// References (accessed 5 Jun 2026):
// - EF Core querying: https://learn.microsoft.com/en-us/ef/core/querying/
