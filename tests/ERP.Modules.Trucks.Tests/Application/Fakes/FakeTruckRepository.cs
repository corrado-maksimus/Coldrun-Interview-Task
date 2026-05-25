using ERP.Modules.Trucks.Application.Interfaces;
using ERP.Modules.Trucks.Application.Models;
using ERP.Modules.Trucks.Domain.Entities;
using ERP.SharedKernel.Models;

namespace ERP.Modules.Trucks.Tests.Application.Fakes;

internal sealed class FakeTruckRepository : ITruckRepository
{
    private readonly List<Truck> _trucks = [];

    public void Seed(params Truck[] trucks) => _trucks.AddRange(trucks);

    public Task<Truck?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default)
        => Task.FromResult(_trucks.FirstOrDefault(t => t.Id == id));

    public Task<bool> CodeExistsAsync(string code, Guid? excludeId = null, CancellationToken cancellationToken = default)
        => Task.FromResult(_trucks.Any(t => t.Code == code && (excludeId == null || t.Id != excludeId)));

    public Task<PagedResult<Truck>> GetPagedAsync(TruckFilter filter, CancellationToken cancellationToken = default)
    {
        var items = _trucks.ToList();
        return Task.FromResult(new PagedResult<Truck>(items, items.Count, filter.Page, filter.PageSize));
    }

    public Task AddAsync(Truck truck, CancellationToken cancellationToken = default)
    {
        _trucks.Add(truck);
        return Task.CompletedTask;
    }

    public void Remove(Truck truck) => _trucks.Remove(truck);

    public Task SaveChangesAsync(CancellationToken cancellationToken = default) => Task.CompletedTask;
}
