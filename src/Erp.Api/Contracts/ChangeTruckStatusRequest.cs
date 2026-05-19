using Erp.Domain.Trucks.Enums;

namespace Erp.Api.Contracts;

public record ChangeTruckStatusRequest(TruckStatus Status);