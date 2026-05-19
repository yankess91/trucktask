namespace Erp.Application.Dtos;

public record TruckDto(
    Guid Id,
    string Code,
    string Name,
    string Status,
    string? Description,
    DateTime CreatedAtUtc,
    DateTime? UpdatedAtUtc);