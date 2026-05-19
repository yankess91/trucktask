using Erp.Domain.Trucks.Enums;
using Erp.Domain.Trucks.Models;

namespace Erp.Domain.Trucks.States;

public interface ITruckState
{
    TruckStatus Status { get; }

    bool CanTransitionTo(TruckStatus nextStatus);

    void ValidateTransitionTo(Truck truck, TruckStatus nextStatus);

    void OnExit(Truck truck, TruckStatus nextStatus);

    void OnEnter(Truck truck);
}