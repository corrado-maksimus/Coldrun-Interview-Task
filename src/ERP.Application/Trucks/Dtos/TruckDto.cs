using ERP.Domain.Entities;
using ERP.Domain.Enums;

namespace ERP.Application.Trucks.Dtos;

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
