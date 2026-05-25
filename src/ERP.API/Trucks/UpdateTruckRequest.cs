using System.ComponentModel.DataAnnotations;
using ERP.Domain.Enums;

namespace ERP.API.Trucks;

public sealed record UpdateTruckRequest(
    [Required, MaxLength(200)]
    string Name,

    [Required]
    TruckStatus Status,

    [MaxLength(1000)]
    string? Description);
