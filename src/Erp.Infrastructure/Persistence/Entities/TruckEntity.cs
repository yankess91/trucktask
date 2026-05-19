using Erp.Domain.Trucks.Enums;

namespace Erp.Infrastructure.Persistence.Entities;

public class TruckEntity
{
    public Guid Id { get; set; }

    public string Code { get; set; } = null!;

    public string Name { get; set; } = null!;

    public TruckStatus Status { get; set; }

    public string? Description { get; set; }

    public DateTime CreatedAtUtc { get; set; }

    public DateTime? UpdatedAtUtc { get; set; }
}