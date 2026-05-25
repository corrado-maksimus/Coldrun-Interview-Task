using ERP.Modules.Trucks.Application.Models;
using ERP.Modules.Trucks.Domain.Entities;
using ERP.SharedKernel.Models;

namespace ERP.Modules.Trucks.Application.Interfaces;

public interface ITruckRepository
{
    Task<Truck?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> CodeExistsAsync(string code, Guid? excludeId = null, CancellationToken cancellationToken = default);
    Task<PagedResult<Truck>> GetPagedAsync(TruckFilter filter, CancellationToken cancellationToken = default);
    Task AddAsync(Truck truck, CancellationToken cancellationToken = default);
    void Remove(Truck truck);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
