using System.IdentityModel.Tokens.Jwt;
using System.Security.Claims;
using System.Text;
using Microsoft.IdentityModel.Tokens;
using VisitorMgtApi.DTOs;
using VisitorMgtApi.Models;
using System.Security.Cryptography;

namespace VisitorMgtApi.Security;

public sealed class JwtTokenService
{
    private readonly JwtSettings _settings;

    public JwtTokenService(JwtSettings settings)
    {
        _settings = settings;
    }

    public string CreateToken(UserAccount user)
    {
        // Ensure signing key meets HS256 minimum size (32 bytes). If shorter, derive a 32-byte key via SHA-256.
        var keyBytes = Encoding.UTF8.GetBytes(_settings.SigningKey ?? string.Empty);
        if (keyBytes.Length < 32)
        {
            keyBytes = SHA256.HashData(keyBytes);
        }
        var key = new SymmetricSecurityKey(keyBytes);
        var creds = new SigningCredentials(key, SecurityAlgorithms.HmacSha256);

        var claims = new List<Claim>
        {
            new(JwtRegisteredClaimNames.Sub, user.Username),
            new(JwtRegisteredClaimNames.UniqueName, user.Username),
            new(ClaimTypes.Role, user.Role.ToString())
        };

        var token = new JwtSecurityToken(
            issuer: _settings.Issuer,
            audience: _settings.Audience,
            claims: claims,
            expires: DateTime.UtcNow.AddMinutes(_settings.ExpiryMinutes),
            signingCredentials: creds
        );

        return new JwtSecurityTokenHandler().WriteToken(token);
    }
}

