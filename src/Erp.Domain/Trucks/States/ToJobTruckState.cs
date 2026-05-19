using Erp.Domain.Trucks.Enums;

namespace Erp.Domain.Trucks.States;

public class ToJobTruckState : TruckStateBase
{
    public override TruckStatus Status => TruckStatus.ToJob;

    protected override IReadOnlySet<TruckStatus> AllowedNextStatuses { get; } =
        new HashSet<TruckStatus>
        {
            TruckStatus.AtJob,
            TruckStatus.OutOfService
        };
}