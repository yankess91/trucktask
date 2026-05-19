namespace Erp.Application.Commands;

public record UpdateTruckCommand(Guid Id, string Code, string Name, string? Description);