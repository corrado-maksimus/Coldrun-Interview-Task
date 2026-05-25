using System.ComponentModel.DataAnnotations;

namespace ERP.Modules.Trucks.Api.Requests;

public sealed record CreateTruckRequest(
    [Required, RegularExpression("^[a-zA-Z0-9]+$", ErrorMessage = "Code must be alphanumeric.")]
    [MaxLength(50)]
    string Code,

    [Required, MaxLength(200)]
    string Name,

    [MaxLength(1000)]
    string? Description);
