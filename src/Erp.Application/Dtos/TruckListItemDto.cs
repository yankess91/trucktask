namespace Erp.Application.Dtos;

public record TruckListItemDto(Guid Id, string Code, string Name, string Status, string? Description, DateTime CreatedAtUtc);