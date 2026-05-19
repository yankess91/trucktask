using Erp.Domain.Exceptions;
using Erp.Domain.Trucks.Enums;

namespace Erp.Domain.Trucks.Exceptions;

public class InvalidTruckStatusTransitionException : DomainException
{
    public InvalidTruckStatusTransitionException(
        Guid truckId,
        TruckStatus currentStatus,
        TruckStatus nextStatus)
        : base($"Invalid truck status transition from '{currentStatus}' to '{nextStatus}' for truck '{truckId}'.")
    {
        TruckId = truckId;
        CurrentStatus = currentStatus;
        NextStatus = nextStatus;
    }

    public Guid TruckId { get; }

    public TruckStatus CurrentStatus { get; }

    public TruckStatus NextStatus { get; }
}