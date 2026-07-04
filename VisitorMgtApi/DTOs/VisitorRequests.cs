namespace VisitorMgtApi.DTOs;

public sealed class CreateVisitorRequest
{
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
}

public sealed class SetVisitorStatusRequest
{
    // expects 'Approved' | 'Denied' | 'Expired'
    public required string Status { get; set; }
}


