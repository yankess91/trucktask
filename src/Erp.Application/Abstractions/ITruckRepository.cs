using Erp.Application.Common;
using Erp.Application.Queries;
using Erp.Domain.Trucks.Models;

namespace Erp.Application.Abstractions;

public interface ITruckRepository
{
    Task AddAsync(Truck truck, CancellationToken cancellationToken);

    Task<Truck?> GetByIdAsync(Guid id, CancellationToken cancellationToken);

    Task<Truck?> GetByCodeAsync(string code, CancellationToken cancellationToken);

    Task UpdateAsync(Truck truck, CancellationToken cancellationToken);

    Task<bool> ExistsByCodeAsync(
        string code,
        Guid? excludeId,
        CancellationToken cancellationToken);

    Task<PagedResult<Truck>> QueryAsync(GetTrucksQuery query, CancellationToken cancellationToken);

    void Delete(Truck truck);

    Task<int> SaveChangesAsync(CancellationToken cancellationToken);
}