using Erp.Domain.Trucks.Enums;

namespace Erp.Domain.Trucks.States;

public class LoadingTruckState : TruckStateBase
{
    public override TruckStatus Status => TruckStatus.Loading;

    protected override IReadOnlySet<TruckStatus> AllowedNextStatuses { get; } =
        new HashSet<TruckStatus>
        {
            TruckStatus.ToJob,
            TruckStatus.OutOfService
        };
}