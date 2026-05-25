using ERP.Domain.Enums;

namespace ERP.Domain.Exceptions;

public sealed class InvalidStatusTransitionException(TruckStatus from, TruckStatus to)
    : Exception($"Cannot transition truck status from '{from}' to '{to}'.");
