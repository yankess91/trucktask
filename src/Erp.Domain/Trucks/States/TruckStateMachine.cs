using Erp.Domain.Trucks.Enums;
using Erp.Domain.Trucks.Models;
using Erp.Domain.Trucks.States;

namespace Erp.Domain.Trucks.StateMachine;

public  class TruckStateMachine : ITruckStateMachine
{
    private readonly ITruckStateResolver _stateResolver;

    public TruckStateMachine(ITruckStateResolver stateResolver)
    {
        _stateResolver = stateResolver;
    }

    public void ChangeStatus(
        Truck truck,
        TruckStatus nextStatus,
        DateTime changedAtUtc)
    {
        var currentState = _stateResolver.Resolve(truck.Status);
        var nextState = _stateResolver.Resolve(nextStatus);

        currentState.ValidateTransitionTo(truck, nextStatus);

        currentState.OnExit(truck, nextStatus);

        truck.SetStatus(nextState.Status, changedAtUtc);

        nextState.OnEnter(truck);
    }
}