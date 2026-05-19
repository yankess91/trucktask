using Erp.Domain.Trucks.Enums;

namespace Erp.Domain.Trucks.States;

public class ReturningTruckState : TruckStateBase
{
    public override TruckStatus Status => TruckStatus.Returning;

    protected override IReadOnlySet<TruckStatus> AllowedNextStatuses { get; } =
        new HashSet<TruckStatus>
        {
            TruckStatus.Loading,
            TruckStatus.OutOfService
        };
}