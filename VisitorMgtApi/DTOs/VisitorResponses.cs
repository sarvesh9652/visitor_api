using VisitorMgtApi.Models;

namespace VisitorMgtApi.DTOs;

public sealed class VisitorDto
{
    public required string Id { get; set; }
    public required string FullName { get; set; }
    public required string ContactNumber { get; set; }
    public required string Purpose { get; set; }
    public required string ResidentName { get; set; }
    public string? ResidentMobileNumber { get; set; }
    public required string RoomNumber { get; set; }
    public required string IdType { get; set; }
    public required string IdNumber { get; set; }
    public string? Notes { get; set; }
    public string? ImageUrl { get; set; }
    public required string Status { get; set; }
    public required DateTime CreatedAt { get; set; }
    public required DateTime UpdatedAt { get; set; }
    public required DateTime ExpiresAt { get; set; }

    public static VisitorDto FromModel(Models.VisitorRecord v) => new()
    {
        Id = v.Id,
        FullName = v.FullName,
        ContactNumber = v.ContactNumber,
        Purpose = v.Purpose,
        ResidentName = v.ResidentName,
        ResidentMobileNumber = v.ResidentMobileNumber,
        RoomNumber = v.RoomNumber,
        IdType = v.IdType,
        IdNumber = v.IdNumber,
        Notes = v.Notes,
        ImageUrl = v.ImageUrl,
        Status = v.Status.ToString(),
        CreatedAt = v.CreatedAt,
        UpdatedAt = v.UpdatedAt,
        ExpiresAt = v.ExpiresAt
    };
}

public sealed class MetricsDto
{
    public required int Total { get; set; }
    public required int Pending { get; set; }
    public required int Approved { get; set; }
    public required int Denied { get; set; }
    public required int Expired { get; set; }
}

