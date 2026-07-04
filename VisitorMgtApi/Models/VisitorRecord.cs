namespace VisitorMgtApi.Models;

public enum VisitorStatus
{
    Pending = 0,
    Approved = 1,
    Denied = 2,
    Expired = 3
}

public sealed class VisitorRecord
{
    public required string Id { get; init; }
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

    public required VisitorStatus Status { get; set; }
    public required DateTime CreatedAt { get; init; }
    public DateTime UpdatedAt { get; set; }
    public required DateTime ExpiresAt { get; init; }
}

