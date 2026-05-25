using ERP.Modules.Trucks.Domain.Enums;
using ERP.Modules.Trucks.Domain.Exceptions;

namespace ERP.Modules.Trucks.Domain.Entities;

public sealed class Truck
{
    private static readonly Dictionary<TruckStatus, TruckStatus[]> AllowedTransitions = new()
    {
        [TruckStatus.Unknown]      = [TruckStatus.OutOfService],
        [TruckStatus.OutOfService] = [TruckStatus.Loading, TruckStatus.ToJob, TruckStatus.AtJob, TruckStatus.Returning],
        [TruckStatus.Loading]      = [TruckStatus.ToJob,  TruckStatus.OutOfService],
        [TruckStatus.ToJob]        = [TruckStatus.AtJob,  TruckStatus.OutOfService],
        [TruckStatus.AtJob]        = [TruckStatus.Returning, TruckStatus.OutOfService],
        [TruckStatus.Returning]    = [TruckStatus.Loading, TruckStatus.OutOfService],
    };

    public Guid Id { get; private set; }
    public string Code { get; private set; } = default!;
    public string Name { get; private set; } = default!;
    public TruckStatus Status { get; private set; }
    public string? Description { get; private set; }
    public DateTime CreatedAt { get; private set; }
    public DateTime UpdatedAt { get; private set; }

    private Truck() { }

    public static Truck Create(string code, string name, DateTime now, string? description = null)
    {
        return new Truck
        {
            Id = Guid.NewGuid(),
            Code = code,
            Name = name,
            Status = TruckStatus.OutOfService,
            Description = description,
            CreatedAt = now,
            UpdatedAt = now,
        };
    }

    public void Update(string name, string? description, DateTime now)
    {
        Name = name;
        Description = description;
        UpdatedAt = now;
    }

    public void TransitionTo(TruckStatus newStatus, DateTime now)
    {
        if (Status == newStatus)
            return;

        if (!AllowedTransitions[Status].Contains(newStatus))
            throw new InvalidStatusTransitionException(Status, newStatus);

        Status = newStatus;
        UpdatedAt = now;
    }
}
