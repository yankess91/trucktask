using Erp.Domain.Trucks.Enums;

namespace Erp.Application.Queries;

public record GetTrucksQuery(
    string? Search,
    TruckStatus? Status,
    TruckSortBy SortBy = TruckSortBy.CreatedAtUtc,
    SortDirection SortDirection = SortDirection.Desc,
    int PageNumber = 1,
    int PageSize = 20);