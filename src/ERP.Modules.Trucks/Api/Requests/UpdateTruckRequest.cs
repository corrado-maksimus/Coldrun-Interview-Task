using System.ComponentModel.DataAnnotations;
using ERP.Modules.Trucks.Domain.Enums;

namespace ERP.Modules.Trucks.Api.Requests;

public sealed record UpdateTruckRequest(
    [Required, MaxLength(200)]
    string Name,

    [Required]
    TruckStatus Status,

    [MaxLength(1000)]
    string? Description);
