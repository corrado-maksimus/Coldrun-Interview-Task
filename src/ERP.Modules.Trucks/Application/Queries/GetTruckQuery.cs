using ERP.Modules.Trucks.Application.Dtos;
using ERP.Modules.Trucks.Application.Interfaces;
using ERP.SharedKernel.Exceptions;

namespace ERP.Modules.Trucks.Application.Queries;

public sealed record GetTruckQuery(Guid Id);

public sealed class GetTruckHandler(ITruckRepository repository)
{
    public async Task<TruckDto> HandleAsync(GetTruckQuery query, CancellationToken cancellationToken = default)
    {
        var truck = await repository.GetByIdAsync(query.Id, cancellationToken)
            ?? throw new NotFoundException("Truck", query.Id);

        return TruckDto.FromEntity(truck);
    }
}
