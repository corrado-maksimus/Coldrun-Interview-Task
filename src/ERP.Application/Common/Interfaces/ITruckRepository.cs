using ERP.Application.Common.Models;
using ERP.Domain.Entities;

namespace ERP.Application.Common.Interfaces;

public interface ITruckRepository
{
    Task<Truck?> GetByIdAsync(Guid id, CancellationToken cancellationToken = default);
    Task<bool> CodeExistsAsync(string code, Guid? excludeId = null, CancellationToken cancellationToken = default);
    Task<PagedResult<Truck>> GetPagedAsync(TruckFilter filter, CancellationToken cancellationToken = default);
    Task AddAsync(Truck truck, CancellationToken cancellationToken = default);
    void Remove(Truck truck);
    Task SaveChangesAsync(CancellationToken cancellationToken = default);
}
