using Erp.Application.Abstractions;
using Erp.Application.Common;
using Erp.Application.Dtos;
using Erp.Application.Exceptions;
using Erp.Application.Mappings;
using Erp.Application.Queries;
using Erp.Application.Validation;

namespace Erp.Application.Services;

public class TruckQueryService(ITruckRepository repository, IValidator<GetTrucksQuery> queryValidator)
{
    public async Task<TruckDto> GetByIdAsync(GetTruckByIdQuery query, CancellationToken ct)
    {
        var truck = await repository.GetByIdAsync(query.Id, ct) ?? throw new NotFoundException("Truck not found.");
        return truck.ToDto();
    }

    public async Task<PagedResponse<TruckListItemDto>> GetAsync(GetTrucksQuery query, CancellationToken ct)
    {
        EnsureValid(queryValidator.Validate(query));

        var result = await repository.QueryAsync(query, ct);
        return new PagedResponse<TruckListItemDto>(
            result.Items.Select(x => x.ToListDto()).ToList(),
            result.PageNumber,
            result.PageSize,
            result.TotalCount,
            result.TotalPages);
    }

    private static void EnsureValid(ValidationResult result)
    {
        if (result.IsValid)
            return;

        throw new ValidationException(string.Join(" ", result.Errors.Select(x => x.Message)));
    }
}