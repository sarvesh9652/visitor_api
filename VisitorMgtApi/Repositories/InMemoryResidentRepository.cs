using System.Collections.Concurrent;
using VisitorMgtApi.Models;

namespace VisitorMgtApi.Repositories;

public sealed class InMemoryResidentRepository
{
    private readonly ConcurrentDictionary<string, Resident> _residents = new();

    public Task AddAsync(Resident resident, CancellationToken ct)
    {
        if (!_residents.TryAdd(resident.Id, resident))
            throw new InvalidOperationException("Resident already exists.");
        return Task.CompletedTask;
    }

    public Task<IReadOnlyList<Resident>> GetAllAsync(CancellationToken ct)
        => Task.FromResult((IReadOnlyList<Resident>)_residents.Values.OrderByDescending(r => r.CreatedAt).ToList());

    public Task<Resident?> FindByIdAsync(string id, CancellationToken ct)
    {
        _residents.TryGetValue(id, out var resident);
        return Task.FromResult(resident);
    }
}

