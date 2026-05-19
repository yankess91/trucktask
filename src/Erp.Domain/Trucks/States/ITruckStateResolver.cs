using Erp.Domain.Trucks.Enums;

namespace Erp.Domain.Trucks.States;

public interface ITruckStateResolver
{
    ITruckState Resolve(TruckStatus status);
}