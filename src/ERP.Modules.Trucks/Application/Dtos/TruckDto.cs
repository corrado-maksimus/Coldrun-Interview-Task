using ERP.Modules.Trucks.Domain.Entities;
using ERP.Modules.Trucks.Domain.Enums;

namespace ERP.Modules.Trucks.Application.Dtos;

public sealed record TruckDto(
    Guid Id,
    string Code,
    string Name,
    TruckStatus Status,
    string? Description,
    DateTime CreatedAt,
    DateTime UpdatedAt)
{
    public static TruckDto FromEntity(Truck truck) => new(
        truck.Id,
        truck.Code,
        truck.Name,
        truck.Status,
        truck.Description,
        truck.CreatedAt,
        truck.UpdatedAt);
}
