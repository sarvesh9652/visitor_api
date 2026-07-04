namespace VisitorMgtApi.DTOs;

public sealed class CreateResidentRequest
{
    public required string Name { get; set; }
    public required string BuildingNumber { get; set; }
    public required string MobileNumber { get; set; }
}

