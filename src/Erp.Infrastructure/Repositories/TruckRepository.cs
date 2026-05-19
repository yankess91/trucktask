using Erp.Application.Abstractions;
using Erp.Application.Common;
using Erp.Application.Queries;
using Erp.Domain.Trucks.Enums;
using Erp.Domain.Trucks.Models;
using Erp.Infrastructure.Persistence;
using Erp.Infrastructure.Persistence.Mappers;
using Microsoft.EntityFrameworkCore;

namespace Erp.Infrastructure.Repositories;

public class TruckRepository(AppDbContext dbContext) : ITruckRepository
{
    public async Task AddAsync(Truck truck, CancellationToken cancellationToken)
    {
        var entity = TruckPersistenceMapper.ToEntity(truck);

        await dbContext.Trucks.AddAsync(entity, cancellationToken);
    }

    public async Task<Truck?> GetByIdAsync(Guid id, CancellationToken cancellationToken)
    {
        var entity = await dbContext.Trucks
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Id == id, cancellationToken);

        return entity is null
            ? null
            : TruckPersistenceMapper.ToDomain(entity);
    }

    public async Task<Truck?> GetByCodeAsync(string code, CancellationToken cancellationToken)
    {
        var entity = await dbContext.Trucks
            .AsNoTracking()
            .FirstOrDefaultAsync(x => x.Code == code, cancellationToken);

        return entity is null
            ? null
            : TruckPersistenceMapper.ToDomain(entity);
    }

    public Task<bool> ExistsByCodeAsync(
        string code,
        Guid? excludeId,
        CancellationToken cancellationToken)
    {
        return dbContext.Trucks.AnyAsync(
            x => x.Code == code &&
                 (!excludeId.HasValue || x.Id != excludeId.Value),
            cancellationToken);
    }

    public async Task<PagedResult<Truck>> QueryAsync(GetTrucksQuery query, CancellationToken cancellationToken)
    {
        var trucksQuery = dbContext.Trucks.AsNoTracking().AsQueryable();

        if (!string.IsNullOrWhiteSpace(query.Search))
        {
            var search = query.Search.Trim();
            trucksQuery = trucksQuery.Where(x => x.Code.Contains(search) || x.Name.Contains(search));
        }

        if (query.Status is TruckStatus status)
        {
            trucksQuery = trucksQuery.Where(x => x.Status == status);
        }

        trucksQuery = ApplySorting(trucksQuery, query.SortBy, query.SortDirection);

        var totalCount = await trucksQuery.CountAsync(cancellationToken);
        var entities = await trucksQuery
            .Skip((query.PageNumber - 1) * query.PageSize)
            .Take(query.PageSize)
            .ToListAsync(cancellationToken);

        var items = entities.Select(TruckPersistenceMapper.ToDomain).ToList();

        return new PagedResult<Truck>(items, query.PageNumber, query.PageSize, totalCount);
    }

    public void Delete(Truck truck)
    {
        var entity = TruckPersistenceMapper.ToEntity(truck);

        dbContext.Trucks.Attach(entity);
        dbContext.Trucks.Remove(entity);
    }

    public async Task<int> SaveChangesAsync(CancellationToken cancellationToken)
    {
        return await dbContext.SaveChangesAsync(cancellationToken);
    }

    public async Task UpdateAsync(Truck truck, CancellationToken cancellationToken)
    {
        var entity = await dbContext.Trucks
            .FirstOrDefaultAsync(x => x.Id == truck.Id, cancellationToken);

        if (entity is null)
        {
            throw new InvalidOperationException($"Truck '{truck.Id}' was not found.");
        }

        TruckPersistenceMapper.ApplyChanges(truck, entity);
    }

    private static IQueryable<Persistence.Entities.TruckEntity> ApplySorting(
        IQueryable<Persistence.Entities.TruckEntity> query,
        TruckSortBy sortBy,
        SortDirection sortDirection)
    {
        return (sortBy, sortDirection) switch
        {
            (TruckSortBy.Code, SortDirection.Asc) => query.OrderBy(x => x.Code),
            (TruckSortBy.Code, SortDirection.Desc) => query.OrderByDescending(x => x.Code),
            (TruckSortBy.Name, SortDirection.Asc) => query.OrderBy(x => x.Name),
            (TruckSortBy.Name, SortDirection.Desc) => query.OrderByDescending(x => x.Name),
            (TruckSortBy.Status, SortDirection.Asc) => query.OrderBy(x => x.Status),
            (TruckSortBy.Status, SortDirection.Desc) => query.OrderByDescending(x => x.Status),
            (TruckSortBy.CreatedAtUtc, SortDirection.Asc) => query.OrderBy(x => x.CreatedAtUtc),
            _ => query.OrderByDescending(x => x.CreatedAtUtc)
        };
    }
}