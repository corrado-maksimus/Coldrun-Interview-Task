using ERP.Application.Common.Exceptions;
using ERP.Application.Common.Interfaces;
using ERP.Application.Trucks.Dtos;

namespace ERP.Application.Trucks.Queries;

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
