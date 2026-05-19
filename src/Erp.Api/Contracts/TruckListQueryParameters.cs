using Erp.Application.Queries;
using Erp.Domain.Trucks.Enums;

namespace Erp.Api.Contracts;

public record TruckListQueryParameters(
    string? Search,
    TruckStatus? Status,
    TruckSortBy SortBy = TruckSortBy.CreatedAtUtc,
    SortDirection SortDirection = SortDirection.Desc,
    int PageNumber = 1,
    int PageSize = 20);