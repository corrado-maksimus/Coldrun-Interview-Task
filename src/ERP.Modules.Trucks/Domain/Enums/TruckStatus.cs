namespace ERP.Modules.Trucks.Domain.Enums;

public enum TruckStatus
{
    Unknown      = 0,
    OutOfService = 1,
    Loading      = 2,
    ToJob        = 3,
    AtJob        = 4,
    Returning    = 5,
}
