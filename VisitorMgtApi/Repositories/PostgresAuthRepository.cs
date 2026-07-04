using Microsoft.EntityFrameworkCore;
using VisitorMgtApi.Data;
using VisitorMgtApi.Models;

namespace VisitorMgtApi.Repositories;

public sealed class PostgresAuthRepository
{
    private readonly VisitorMgtDbContext _db;

    public PostgresAuthRepository(VisitorMgtDbContext db)
    {
        _db = db;
    }

    public Task<bool> UsernameExistsAsync(string username, CancellationToken ct)
        => _db.Users.AnyAsync(u => u.Username == username, ct);

    public async Task CreateUserAsync(string username, string password, UserRole role, CancellationToken ct)
    {
        var exists = await UsernameExistsAsync(username, ct);
        if (exists)
            throw new InvalidOperationException("Username already exists.");

        var passwordHash = HashPassword(password);

        _db.Users.Add(new UserAccount
        {
            Username = username,
            PasswordHash = passwordHash,
            Role = role
        });

        await _db.SaveChangesAsync(ct);
    }

    public async Task<UserAccount?> ValidateUserAsync(string username, string password, CancellationToken ct)
    {
        var user = await _db.Users.FirstOrDefaultAsync(u => u.Username == username, ct);
        if (user is null)
            return null;

        var passwordHash = HashPassword(password);
        return passwordHash == user.PasswordHash ? user : null;
    }

    private static string HashPassword(string password)
    {
        // Simple demo hash. Replace with a proper password hasher in production.
        using var sha = System.Security.Cryptography.SHA256.Create();
        var bytes = sha.ComputeHash(System.Text.Encoding.UTF8.GetBytes(password));
        return Convert.ToHexString(bytes);
    }
}

