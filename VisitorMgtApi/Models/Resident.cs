namespace VisitorMgtApi.Models;

public sealed class Resident
{
    public required string Id { get; init; }
    public required string Name { get; init; }
    public required string BuildingNumber { get; init; }
    public required string MobileNumber { get; init; }
    public required DateTime CreatedAt { get; init; }
}

