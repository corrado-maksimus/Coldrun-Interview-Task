using ERP.Modules.Trucks.Domain.Enums;

namespace ERP.Modules.Trucks.Domain.Exceptions;

public sealed class InvalidStatusTransitionException(TruckStatus from, TruckStatus to)
    : Exception($"Cannot transition truck status from '{from}' to '{to}'.");
