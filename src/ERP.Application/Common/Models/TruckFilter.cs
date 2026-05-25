using ERP.Domain.Enums;

namespace ERP.Application.Common.Models;

public sealed record TruckFilter : FilterBase
{
    public string? Code { get; init; }
    public string? Name { get; init; }
    public TruckStatus? Status { get; init; }
}
