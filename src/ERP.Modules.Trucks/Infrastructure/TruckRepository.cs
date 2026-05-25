using ERP.Modules.Trucks.Application.Interfaces;
using ERP.Modules.Trucks.Application.Models;
using ERP.Modules.Trucks.Domain.Entities;
using ERP.SharedKernel.Models;
using Microsoft.EntityFrameworkCore;

namespace ERP.Modules.Trucks.Infrastructure;

public sealed class TruckRepository(DbContext context) : ITruckRepository
{
    public Task<Truck?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => context.Set<Truck>().FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public Task<bool> CodeExistsAsync(string code, Guid? excludeId = null, CancellationToken cancellationToken = default)
        => context.Set<Truck>().AnyAsync(
            t => t.Code == code && (excludeId == null || t.Id != excludeId),
            cancellationToken);

    public async Task<PagedResult<Truck>> GetPagedAsync(TruckFilter filter, CancellationToken cancellationToken = default)
    {
        var query = context.Set<Truck>().AsQueryable();

        if (!string.IsNullOrWhiteSpace(filter.Code))
            query = query.Where(t => t.Code.Contains(filter.Code));

        if (!string.IsNullOrWhiteSpace(filter.Name))
            query = query.Where(t => t.Name.Contains(filter.Name));

        if (filter.Status.HasValue)
            query = query.Where(t => t.Status == filter.Status.Value);

        query = filter.SortBy?.ToLowerInvariant() switch
        {
            "code"      => filter.SortDescending ? query.OrderByDescending(t => t.Code)      : query.OrderBy(t => t.Code),
            "name"      => filter.SortDescending ? query.OrderByDescending(t => t.Name)      : query.OrderBy(t => t.Name),
            "status"    => filter.SortDescending ? query.OrderByDescending(t => t.Status)    : query.OrderBy(t => t.Status),
            "createdat" => filter.SortDescending ? query.OrderByDescending(t => t.CreatedAt) : query.OrderBy(t => t.CreatedAt),
            _           => query.OrderBy(t => t.Code),
        };

        var totalCount = await query.CountAsync(cancellationToken);
        var items = await query
            .Skip((filter.Page - 1) * filter.PageSize)
            .Take(filter.PageSize)
            .ToListAsync(cancellationToken);

        return new PagedResult<Truck>(items, totalCount, filter.Page, filter.PageSize);
    }

    public async Task AddAsync(Truck truck, CancellationToken cancellationToken = default)
        => await context.Set<Truck>().AddAsync(truck, cancellationToken);

    public void Remove(Truck truck)
        => context.Set<Truck>().Remove(truck);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => context.SaveChangesAsync(cancellationToken);
}
