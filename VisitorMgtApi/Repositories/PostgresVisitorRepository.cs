using Microsoft.EntityFrameworkCore;
using VisitorMgtApi.Data;
using VisitorMgtApi.Models;

namespace VisitorMgtApi.Repositories;

public sealed class PostgresVisitorRepository
{
    private readonly VisitorMgtDbContext _db;

    public PostgresVisitorRepository(VisitorMgtDbContext db)
    {
        _db = db;
    }

    public async Task AddAsync(VisitorRecord visitor, CancellationToken ct)
    {
        var exists = await _db.Visitors.AnyAsync(v => v.Id == visitor.Id, ct);
        if (exists)
            throw new InvalidOperationException("Visitor already exists.");

        _db.Visitors.Add(visitor);
        await _db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<VisitorRecord>> GetAllAsync(CancellationToken ct)
    {
        await ExpireIfNeededAsync(ct);

        return await _db.Visitors
            .OrderByDescending(v => v.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<VisitorRecord>> GetByResidentMobileNumberAsync(string mobileNumber, CancellationToken ct)
    {
        await ExpireIfNeededAsync(ct);

        return await _db.Visitors
            .Where(v => v.ResidentMobileNumber == mobileNumber && v.Status == VisitorStatus.Pending)
            .OrderByDescending(v => v.CreatedAt)
            .ToListAsync(ct);
    }

    public async Task<(int total, int pending, int approved, int denied, int expired)> GetMetricsAsync(CancellationToken ct)
    {
        await ExpireIfNeededAsync(ct);

        var total = await _db.Visitors.CountAsync(ct);
        var pending = await _db.Visitors.CountAsync(v => v.Status == VisitorStatus.Pending, ct);
        var approved = await _db.Visitors.CountAsync(v => v.Status == VisitorStatus.Approved, ct);
        var denied = await _db.Visitors.CountAsync(v => v.Status == VisitorStatus.Denied, ct);
        var expired = await _db.Visitors.CountAsync(v => v.Status == VisitorStatus.Expired, ct);

        return (total, pending, approved, denied, expired);
    }

    public Task<VisitorRecord?> GetByIdAsync(string id, CancellationToken ct)
        => _db.Visitors.FirstOrDefaultAsync(v => v.Id == id, ct);

    public async Task SetStatusAsync(string id, VisitorStatus status, CancellationToken ct)
    {
        var visitor = await _db.Visitors.FirstOrDefaultAsync(v => v.Id == id, ct);
        if (visitor is null)
            throw new KeyNotFoundException("Visitor not found.");

        visitor.Status = status;
        visitor.UpdatedAt = DateTime.UtcNow;
        await _db.SaveChangesAsync(ct);
    }

    private async Task ExpireIfNeededAsync(CancellationToken ct)
    {
        var now = DateTime.UtcNow;

        var expired = await _db.Visitors
            .Where(v => v.Status == VisitorStatus.Pending && v.ExpiresAt <= now)
            .ToListAsync(ct);

        if (expired.Count == 0)
            return;

        foreach (var v in expired)
        {
            v.Status = VisitorStatus.Expired;
            v.UpdatedAt = now;
        }

        await _db.SaveChangesAsync(ct);
    }
}

