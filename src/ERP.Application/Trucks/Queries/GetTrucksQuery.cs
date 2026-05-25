using ERP.Application.Common.Interfaces;
using ERP.Application.Common.Models;
using ERP.Application.Trucks.Dtos;

namespace ERP.Application.Trucks.Queries;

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
