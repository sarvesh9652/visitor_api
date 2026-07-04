using System.Collections.Concurrent;
using VisitorMgtApi.Models;

namespace VisitorMgtApi.Repositories;

public sealed class InMemoryVisitorRepository
{
    private readonly ConcurrentDictionary<string, VisitorRecord> _visitors = new();

    public Task AddAsync(VisitorRecord visitor, CancellationToken ct)
    {
        if (!_visitors.TryAdd(visitor.Id, visitor))
            throw new InvalidOperationException("Visitor already exists.");
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<VisitorRecord>> GetAllAsync(CancellationToken ct)
    {
        ExpireIfNeeded();
        return Task.FromResult((IReadOnlyList<VisitorRecord>)_visitors.Values
            .OrderByDescending(v => v.CreatedAt)
            .ToList());
    }

    public Task<(int total, int pending, int approved, int denied, int expired)> GetMetricsAsync(CancellationToken ct)
    {
        ExpireIfNeeded();
        var all = _visitors.Values;
        var metrics = (
            total: all.Count,
            pending: all.Count(v => v.Status == VisitorStatus.Pending),
            approved: all.Count(v => v.Status == VisitorStatus.Approved),
            denied: all.Count(v => v.Status == VisitorStatus.Denied),
            expired: all.Count(v => v.Status == VisitorStatus.Expired)
        );
        return Task.FromResult(metrics);
    }

    public Task<VisitorRecord?> GetByIdAsync(string id, CancellationToken ct)
    {
        ExpireIfNeeded();
        _visitors.TryGetValue(id, out var visitor);
        return Task.FromResult(visitor);
    }

    public Task SetStatusAsync(string id, VisitorStatus status, CancellationToken ct)
    {
        ExpireIfNeeded();
        if (!_visitors.TryGetValue(id, out var visitor))
            throw new KeyNotFoundException("Visitor not found.");

        visitor.Status = status;
        visitor.UpdatedAt = DateTime.UtcNow;
        return Task.CompletedTask;
    }

    private void ExpireIfNeeded()
    {
        var now = DateTime.UtcNow;
        foreach (var kv in _visitors)
        {
            var v = kv.Value;
            if (v.Status == VisitorStatus.Pending && v.ExpiresAt <= now)
            {
                v.Status = VisitorStatus.Expired;
                v.UpdatedAt = now;
            }
        }
    }
}

