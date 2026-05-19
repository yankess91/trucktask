using Erp.Domain.Trucks.Enums;

namespace Erp.Domain.Trucks.States;

public class AtJobTruckState : TruckStateBase
{
    public override TruckStatus Status => TruckStatus.AtJob;

    protected override IReadOnlySet<TruckStatus> AllowedNextStatuses { get; } =
        new HashSet<TruckStatus>
        {
            TruckStatus.Returning,
            TruckStatus.OutOfService
        };
}