using System.Collections.Concurrent;
using System.Security.Cryptography;
using System.Text;
using VisitorMgtApi.Models;

namespace VisitorMgtApi.Repositories;

public sealed class InMemoryAuthRepository
{
    private readonly ConcurrentDictionary<string, UserAccount> _users = new(StringComparer.OrdinalIgnoreCase);

    public Task<bool> UsernameExistsAsync(string username, CancellationToken ct)
        => Task.FromResult(_users.ContainsKey(username));

    public Task CreateUserAsync(string username, string password, UserRole role, CancellationToken ct)
    {
        var passwordHash = HashPassword(password);
        var user = new UserAccount { Username = username, PasswordHash = passwordHash, Role = role };
        if (!_users.TryAdd(username, user))
            throw new InvalidOperationException("Username already exists.");

        return Task.CompletedTask;
    }

    public Task<UserAccount?> ValidateUserAsync(string username, string password, CancellationToken ct)
    {
        if (!_users.TryGetValue(username, out var user))
            return Task.FromResult<UserAccount?>(null);

        var passwordHash = HashPassword(password);
        return Task.FromResult(passwordHash == user.PasswordHash ? user : null);
    }

    private static string HashPassword(string password)
    {
        // Simple demo hash. Replace with a proper password hasher in production.
        using var sha = SHA256.Create();
        var bytes = sha.ComputeHash(Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }
}

