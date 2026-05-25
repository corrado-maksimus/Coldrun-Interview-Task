using ERP.Application.Common.Interfaces;
using ERP.Application.Common.Models;
using ERP.Domain.Entities;
using ERP.Infrastructure.Persistence;
using Microsoft.EntityFrameworkCore;

namespace ERP.Infrastructure.Trucks;

public sealed class TruckRepository(AppDbContext context) : ITruckRepository
{
    public Task<Truck?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => context.Trucks.FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

    public Task<bool> CodeExistsAsync(string code, Guid? excludeId = null, CancellationToken cancellationToken = default)
        => context.Trucks.AnyAsync(
            t => t.Code == code && (excludeId == null || t.Id != excludeId),
            cancellationToken);

    public async Task<PagedResult<Truck>> GetPagedAsync(TruckFilter filter, CancellationToken cancellationToken = default)
    {
        var query = context.Trucks.AsQueryable();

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
        => await context.Trucks.AddAsync(truck, cancellationToken);

    public void Remove(Truck truck)
        => context.Trucks.Remove(truck);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default)
        => context.SaveChangesAsync(cancellationToken);
}
