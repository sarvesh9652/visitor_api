using System.Security.Claims;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.IdentityModel.JsonWebTokens;
using VisitorMgtApi.DTOs;
using VisitorMgtApi.Models;
using VisitorMgtApi.Repositories;
using VisitorMgtApi.Security;

namespace VisitorMgtApi.Controllers;


[ApiController]
[Route("api/auth")]
public sealed class AuthController : ControllerBase
{
    private readonly PostgresAuthRepository _users;
    private readonly JwtTokenService _jwt;

    public AuthController(PostgresAuthRepository users, JwtTokenService jwt)
    {
        _users = users;
        _jwt = jwt;
    }


    [HttpPost("signup")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponse>> Signup([FromBody] SignupRequest request, CancellationToken ct)
    {
        if (!Enum.TryParse<UserRole>(request.Role, ignoreCase: true, out var role))
            return BadRequest("Invalid role.");

        if (await _users.UsernameExistsAsync(request.Username, ct))
            return Conflict("Username already exists.");

        await _users.CreateUserAsync(request.Username.Trim(), request.Password, role, ct);
        var user = new UserAccount { Username = request.Username.Trim(), Role = role, PasswordHash = string.Empty };

        // Create token for immediate use (frontend can switch from signup to login, but token makes API usable)
        var token = _jwt.CreateToken(new UserAccount { Username = user.Username, Role = user.Role, PasswordHash = string.Empty });
        return Ok(new AuthResponse { Token = token, Role = role.ToString(), Username = user.Username });
    }

    [HttpPost("login")]
    [AllowAnonymous]
    public async Task<ActionResult<AuthResponse>> Login([FromBody] LoginRequest request, CancellationToken ct)
    {
        var user = await _users.ValidateUserAsync(request.Username.Trim(), request.Password, ct);
        if (user is null)
            return Unauthorized("Invalid credentials.");

        var token = _jwt.CreateToken(user);
        return Ok(new AuthResponse { Token = token, Role = user.Role.ToString(), Username = user.Username });
    }

    [HttpGet("me")]
    [Authorize]
    public ActionResult<object> Me()
    {
        var username = User?.Identity?.Name
               ?? User.FindFirstValue(ClaimTypes.Name)
               ?? User.FindFirstValue(JwtRegisteredClaimNames.Sub);
        var role = User.FindFirstValue(ClaimTypes.Role);
        return Ok(new { username, role });
    }
}

