namespace VisitorMgtApi.Models;

public enum UserRole
{
    Security = 0,
    Resident = 1,
    Admin = 2
}

public sealed class UserAccount
{
    public required string Username { get; init; }
    public required string PasswordHash { get; set; }
    public required UserRole Role { get; init; }
}

