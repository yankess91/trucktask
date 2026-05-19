using Erp.Application.Dtos;
using Erp.Domain.Trucks.Enums;
using Erp.Domain.Trucks.Models;

namespace Erp.Application.Mappings;

public static class TruckMappings
{
    public static string ToDisplayString(this TruckStatus status) => status switch
    {
        TruckStatus.OutOfService => "Out Of Service",
        TruckStatus.Loading => "Loading",
        TruckStatus.ToJob => "To Job",
        TruckStatus.AtJob => "At Job",
        TruckStatus.Returning => "Returning",
        _ => status.ToString()
    };

    public static TruckDto ToDto(this Truck truck) =>
        new(truck.Id, truck.Code, truck.Name, truck.Status.ToDisplayString(), truck.Description, truck.CreatedAtUtc, truck.UpdatedAtUtc);

    public static TruckListItemDto ToListDto(this Truck truck) =>
        new(truck.Id, truck.Code, truck.Name, truck.Status.ToDisplayString(), truck.Description, truck.CreatedAtUtc);
}