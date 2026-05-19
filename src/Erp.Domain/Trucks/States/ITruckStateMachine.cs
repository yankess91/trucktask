using Erp.Domain.Trucks.Enums;
using Erp.Domain.Trucks.Models;

namespace Erp.Domain.Trucks.StateMachine;

public interface ITruckStateMachine
{
    void ChangeStatus(
        Truck truck,
        TruckStatus nextStatus,
        DateTime changedAtUtc);
}