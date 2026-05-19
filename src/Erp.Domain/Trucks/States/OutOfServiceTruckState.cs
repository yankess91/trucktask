using Erp.Domain.Trucks.Enums;

namespace Erp.Domain.Trucks.States;

public class OutOfServiceTruckState : TruckStateBase
{
    public override TruckStatus Status => TruckStatus.OutOfService;

    protected override IReadOnlySet<TruckStatus> AllowedNextStatuses { get; } =
        new HashSet<TruckStatus>
        {
            TruckStatus.OutOfService,
            TruckStatus.Loading,
            TruckStatus.ToJob,
            TruckStatus.AtJob,
            TruckStatus.Returning
        };
}