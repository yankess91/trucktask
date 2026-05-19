using Erp.Domain.Trucks.Enums;
using Erp.Domain.Trucks.States;

namespace Erp.Domain.Trucks.StateMachine;

public class TruckStateResolver : ITruckStateResolver
{
    private readonly IReadOnlyDictionary<TruckStatus, ITruckState> _states;

    public TruckStateResolver(IEnumerable<ITruckState> states)
    {
        _states = states.ToDictionary(x => x.Status);
    }

    public ITruckState Resolve(TruckStatus status)
    {
        if (_states.TryGetValue(status, out var state))
        {
            return state;
        }

        throw new InvalidOperationException($"Truck state '{status}' is not registered.");
    }
}