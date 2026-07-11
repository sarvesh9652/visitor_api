using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Hosting;
using System.IO;
using VisitorMgtApi.DTOs;
using VisitorMgtApi.Models;
using VisitorMgtApi.Repositories;


namespace VisitorMgtApi.Controllers;

[ApiController]
[Route("api/visitors")]
public sealed class VisitorsController : ControllerBase
{
    private readonly PostgresVisitorRepository _visitors;
    private readonly IWebHostEnvironment _env;

    public VisitorsController(PostgresVisitorRepository visitors, IWebHostEnvironment env)
    {
        _visitors = visitors;
        _env = env;
    }

    // Endpoint to get visitors by resident mobile number for resident approval
    [HttpGet("by-resident")]
    [Authorize(Roles = nameof(UserRole.Resident))]
    public async Task<ActionResult<IReadOnlyList<VisitorDto>>> GetByResidentMobileNumber([FromQuery(Name = "mobileNumber")] string? mobileNumber, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(mobileNumber))
            return BadRequest("mobileNumber is required.");

        return await GetVisitorsForResident(mobileNumber.Trim(), ct);
    }

    [HttpGet("by-resident/{mobileNumber}")]
    [Authorize(Roles = nameof(UserRole.Resident))]
    public async Task<ActionResult<IReadOnlyList<VisitorDto>>> GetByResidentMobileNumberRoute([FromRoute] string mobileNumber, CancellationToken ct)
    {
        if (string.IsNullOrWhiteSpace(mobileNumber))
            return BadRequest("mobileNumber is required.");

        return await GetVisitorsForResident(mobileNumber.Trim(), ct);
    }

    private async Task<ActionResult<IReadOnlyList<VisitorDto>>> GetVisitorsForResident(string mobileNumber, CancellationToken ct)
    {
        var found = await _visitors.GetByResidentMobileNumberAsync(mobileNumber, ct);
        var dtoList = found.Select(VisitorDto.FromModel).ToList();
        foreach (var item in dtoList)
        {
            if (!string.IsNullOrWhiteSpace(item.ImageUrl) && item.ImageUrl.StartsWith('/'))
                item.ImageUrl = $"{Request.Scheme}://{Request.Host}{item.ImageUrl}";
        }

        return Ok(dtoList);
    }


    // Security creates visitors
    [HttpPost]
    [Authorize(Roles = nameof(UserRole.Security))]
    public async Task<ActionResult<VisitorDto>> Create([FromBody] CreateVisitorRequest request, CancellationToken ct)
    {
        var visitor = new VisitorRecord
        {
            Id = Guid.NewGuid().ToString(),
            FullName = request.FullName.Trim(),
            ContactNumber = request.ContactNumber.Trim(),
            Purpose = request.Purpose.Trim(),
            ResidentName = request.ResidentName.Trim(),
            ResidentMobileNumber = string.IsNullOrWhiteSpace(request.ResidentMobileNumber) ? null : request.ResidentMobileNumber.Trim(),
            RoomNumber = request.RoomNumber.Trim(),
            IdType = request.IdType.Trim(),
            IdNumber = request.IdNumber.Trim(),
            Notes = string.IsNullOrWhiteSpace(request.Notes) ? null : request.Notes,
            ImageUrl = null,
            Status = VisitorStatus.Pending,
            CreatedAt = DateTime.UtcNow,
            UpdatedAt = DateTime.UtcNow,
            ExpiresAt = DateTime.UtcNow.AddMinutes(15)
        };

        // If the request contains an image as a data URL or base64, save it to wwwroot/visitor-images
        if (!string.IsNullOrWhiteSpace(request.ImageUrl))
        {
            var img = request.ImageUrl.Trim();
            string? savedUrl = null;

            // data:[<mediatype>][;base64],<data>
            if (img.StartsWith("data:", StringComparison.OrdinalIgnoreCase))
            {
                var parts = img.Split(',', 2);
                if (parts.Length == 2)
                {
                    var meta = parts[0];
                    var base64 = parts[1];
                    try
                    {
                        var mime = meta.Length > 5 ? meta.Substring(5).Split(';')[0] : string.Empty;
                        var ext = mime switch
                        {
                            "image/png" => ".png",
                            "image/jpeg" => ".jpg",
                            "image/jpg" => ".jpg",
                            "image/gif" => ".gif",
                            _ => ".jpg"
                        };

                        var bytes = Convert.FromBase64String(base64);
                        var fileName = Guid.NewGuid().ToString() + ext;
                        var webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                        var dir = Path.Combine(webRoot, "visitor-images");
                        Directory.CreateDirectory(dir);
                        var filePath = Path.Combine(dir, fileName);
                        await System.IO.File.WriteAllBytesAsync(filePath, bytes, ct);
                        // store relative path so the frontend can request via the API host
                        savedUrl = $"/visitor-images/{fileName}";
                    }
                    catch
                    {
                        // ignore and leave savedUrl null
                    }
                }
            }
            else
            {
                // maybe plain base64 string (no data: prefix)
                try
                {
                    var bytes = Convert.FromBase64String(img);
                    var fileName = Guid.NewGuid().ToString() + ".jpg";
                    var webRoot = _env.WebRootPath ?? Path.Combine(Directory.GetCurrentDirectory(), "wwwroot");
                    var dir = Path.Combine(webRoot, "visitor-images");
                    Directory.CreateDirectory(dir);
                    var filePath = Path.Combine(dir, fileName);
                    await System.IO.File.WriteAllBytesAsync(filePath, bytes, ct);
                    // store relative path so the frontend can request via the API host
                    savedUrl = $"/visitor-images/{fileName}";
                }
                catch
                {
                    // not base64 - assume it's already a URL
                    savedUrl = img;
                }
            }

            if (!string.IsNullOrWhiteSpace(savedUrl))
            {
                visitor.ImageUrl = savedUrl;
            }
            else
            {
                visitor.ImageUrl = null;
            }
        }

        await _visitors.AddAsync(visitor, ct);
        var dto = VisitorDto.FromModel(visitor);
        // If stored as relative path, convert to absolute URL for frontend
        if (!string.IsNullOrWhiteSpace(dto.ImageUrl) && dto.ImageUrl.StartsWith('/'))
        {
            dto.ImageUrl = $"{Request.Scheme}://{Request.Host}{dto.ImageUrl}";
        }
        return Ok(dto);
    }

    // Used by UI overview/security log. Supports optional filtering by status.
    [HttpGet]
    [Authorize]
    public async Task<ActionResult<IReadOnlyList<VisitorDto>>> GetAll([FromQuery] string? status, CancellationToken ct)
    {
        var all = await _visitors.GetAllAsync(ct);
        if (string.IsNullOrWhiteSpace(status))
        {
            var list = all.Select(VisitorDto.FromModel).ToList();
            foreach (var item in list)
            {
                if (!string.IsNullOrWhiteSpace(item.ImageUrl) && item.ImageUrl.StartsWith('/'))
                    item.ImageUrl = $"{Request.Scheme}://{Request.Host}{item.ImageUrl}";
            }
            return Ok(list);
        }

        if (!Enum.TryParse<VisitorStatus>(status, ignoreCase: true, out var parsed))
            return BadRequest("Invalid status.");

        var filtered = all.Where(v => v.Status == parsed).Select(VisitorDto.FromModel).ToList();
        foreach (var item in filtered)
        {
            if (!string.IsNullOrWhiteSpace(item.ImageUrl) && item.ImageUrl.StartsWith('/'))
                item.ImageUrl = $"{Request.Scheme}://{Request.Host}{item.ImageUrl}";
        }
        return Ok(filtered);
    }

    [HttpGet("metrics")]
    [Authorize]
    public async Task<ActionResult<MetricsDto>> Metrics(CancellationToken ct)
    {
        var (total, pending, approved, denied, expired) = await _visitors.GetMetricsAsync(ct);
        return Ok(new MetricsDto
        {
            Total = total,
            Pending = pending,
            Approved = approved,
            Denied = denied,
            Expired = expired
        });
    }

    // Resident actions
    [HttpPatch("{id}/status")]
    [Authorize(Roles = nameof(UserRole.Resident))]
    public async Task<IActionResult> SetStatus(string id, [FromBody] SetVisitorStatusRequest request, CancellationToken ct)
    {
        if (!Enum.TryParse<VisitorStatus>(request.Status, ignoreCase: true, out var parsed))
            return BadRequest("Invalid status.");

        // Ensure allowed transitions for demo
        if (parsed is not (VisitorStatus.Approved or VisitorStatus.Denied or VisitorStatus.Expired))
            return BadRequest("Status not allowed.");

        await _visitors.SetStatusAsync(id, parsed, ct);
        return NoContent();
    }
}

