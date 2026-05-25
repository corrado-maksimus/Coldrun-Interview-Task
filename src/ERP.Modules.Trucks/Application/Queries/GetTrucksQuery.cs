using ERP.Modules.Trucks.Application.Dtos;
using ERP.Modules.Trucks.Application.Interfaces;
using ERP.Modules.Trucks.Application.Models;
using ERP.SharedKernel.Models;

namespace ERP.Modules.Trucks.Application.Queries;

public sealed record GetTrucksQuery(TruckFilter Filter);

public sealed class GetTrucksHandler(ITruckRepository repository)
{
    public async Task<PagedResult<TruckDto>> HandleAsync(GetTrucksQuery query, CancellationToken cancellationToken = default)
    {
        var paged = await repository.GetPagedAsync(query.Filter, cancellationToken);

        return new PagedResult<TruckDto>(
            paged.Items.Select(TruckDto.FromEntity).ToList(),
            paged.TotalCount,
            paged.Page,
            paged.PageSize);
    }
}
