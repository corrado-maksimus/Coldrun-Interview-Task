using ERP.Modules.Trucks.Domain.Enums;
using ERP.SharedKernel.Models;

namespace ERP.Modules.Trucks.Application.Models;

public sealed record TruckFilter : FilterBase
{
    public string? Code { get; init; }
    public string? Name { get; init; }
    public TruckStatus? Status { get; init; }
}
