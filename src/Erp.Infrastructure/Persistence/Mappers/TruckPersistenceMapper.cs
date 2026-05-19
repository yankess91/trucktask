using Erp.Domain.Trucks.Models;
using Erp.Infrastructure.Persistence.Entities;

namespace Erp.Infrastructure.Persistence.Mappers;

public static class TruckPersistenceMapper
{
    public static Truck ToDomain(TruckEntity entity)
    {
        return Truck.Restore(
            entity.Id,
            entity.Code,
            entity.Name,
            entity.Status,
            entity.Description,
            entity.CreatedAtUtc,
            entity.UpdatedAtUtc);
    }

    public static TruckEntity ToEntity(Truck truck)
    {
        return new TruckEntity
        {
            Id = truck.Id,
            Code = truck.Code,
            Name = truck.Name,
            Status = truck.Status,
            Description = truck.Description,
            CreatedAtUtc = truck.CreatedAtUtc,
            UpdatedAtUtc = truck.UpdatedAtUtc
        };
    }

    public static void ApplyChanges(Truck truck, TruckEntity entity)
    {
        entity.Code = truck.Code;
        entity.Name = truck.Name;
        entity.Status = truck.Status;
        entity.Description = truck.Description;
        entity.UpdatedAtUtc = truck.UpdatedAtUtc;
    }
}