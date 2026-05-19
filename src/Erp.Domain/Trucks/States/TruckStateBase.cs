using Erp.Domain.Trucks.Enums;
using Erp.Domain.Trucks.Exceptions;
using Erp.Domain.Trucks.Models;

namespace Erp.Domain.Trucks.States;

public abstract class TruckStateBase : ITruckState
{
    public abstract TruckStatus Status { get; }

    protected abstract IReadOnlySet<TruckStatus> AllowedNextStatuses { get; }

    public bool CanTransitionTo(TruckStatus nextStatus)
    {
        return AllowedNextStatuses.Contains(nextStatus);
    }

    public virtual void ValidateTransitionTo(Truck truck, TruckStatus nextStatus)
    {
        if (!CanTransitionTo(nextStatus))
        {
            throw new InvalidTruckStatusTransitionException(
                truck.Id,
                truck.Status,
                nextStatus);
        }
    }

    public virtual void OnExit(Truck truck, TruckStatus nextStatus)
    {
    }

    public virtual void OnEnter(Truck truck)
    {
    }
}