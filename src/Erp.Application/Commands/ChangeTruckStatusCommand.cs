using Erp.Domain.Trucks.Enums;

namespace Erp.Application.Commands;

public record ChangeTruckStatusCommand(Guid Id, TruckStatus Status);