using VisitorMgtApi.Models;

namespace VisitorMgtApi.DTOs;

public sealed class SignupRequest
{
    public required string Username { get; set; }
    public required string Password { get; set; }
    public required string Role { get; set; } // 'Security' | 'Resident' | 'Admin'
}

public sealed class LoginRequest
{
    public required string Username { get; set; }
    public required string Password { get; set; }
}

