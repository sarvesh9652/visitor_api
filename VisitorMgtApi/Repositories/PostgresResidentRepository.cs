using Microsoft.EntityFrameworkCore;
using VisitorMgtApi.Data;
using VisitorMgtApi.Models;

namespace VisitorMgtApi.Repositories;

public sealed class PostgresResidentRepository
{
    private readonly VisitorMgtDbContext _db;

    public PostgresResidentRepository(VisitorMgtDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(Resident resident, CancellationToken ct)
    {
        var exists = await _db.Residents.AnyAsync(r => r.Id == resident.Id, ct);
        if (exists)
            throw new InvalidOperationException("Resident already exists.");

        _db.Residents.Add(resident);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<Resident>> GetAllAsync(CancellationToken ct)
        => await _db.Residents
            .OrderByDescending(r => r.CreatedAt)
            .ToListAsync(ct);

    public Task<Resident?> FindByIdAsync(string id, CancellationToken ct)
        => _db.Residents.FirstOrDefaultAsync(r => r.Id == id, ct);
}

