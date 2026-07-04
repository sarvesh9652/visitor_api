using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using VisitorMgtApi.DTOs;
using VisitorMgtApi.Models;
using VisitorMgtApi.Repositories;

namespace VisitorMgtApi.Controllers;


[ApiController]
[Route("api/residents")]
public sealed class ResidentsController : ControllerBase
{
    private readonly PostgresResidentRepository _residents;

    public ResidentsController(PostgresResidentRepository residents)
    {
        _residents = residents;
    }


    // Allow Security (needs resident dropdown) and Admin (full list)
    [HttpGet]
    [Authorize]
    public async Task<ActionResult<IReadOnlyList<ResidentDto>>> GetAll(CancellationToken ct)
    {
        var items = await _residents.GetAllAsync(ct);
        return Ok(items.Select(ResidentDto.FromModel).ToList());
    }

    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Admin))]
    public async Task<ActionResult<ResidentDto>> Add([FromBody] CreateResidentRequest request, CancellationToken ct)
    {
        var resident = new Resident
        {
            Id = Guid.NewGuid().ToString(),
            Name = request.Name.Trim(),
            BuildingNumber = request.BuildingNumber.Trim(),
            MobileNumber = request.MobileNumber.Trim(),
            CreatedAt = DateTime.UtcNow
        };

        await _residents.AddAsync(resident, ct);
        return Ok(ResidentDto.FromModel(resident));
    }
}

