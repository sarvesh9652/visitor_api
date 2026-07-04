namespace VisitorMgtApi.DTOs;

public sealed class AuthResponse
{
    public required string Token { get; set; }
    public required string Role { get; set; }
    public required string Username { get; set; }
}

