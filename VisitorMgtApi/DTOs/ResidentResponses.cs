using VisitorMgtApi.Models;

namespace VisitorMgtApi.DTOs;

public sealed class ResidentDto
{
    public required string Id { get; set; }
    public required string Name { get; set; }
    public required string BuildingNumber { get; set; }
    public required string MobileNumber { get; set; }
    public required DateTime CreatedAt { get; set; }

    public static ResidentDto FromModel(Models.Resident r) => new()
    {
        Id = r.Id,
        Name = r.Name,
        BuildingNumber = r.BuildingNumber,
        MobileNumber = r.MobileNumber,
        CreatedAt = r.CreatedAt
    };
}

