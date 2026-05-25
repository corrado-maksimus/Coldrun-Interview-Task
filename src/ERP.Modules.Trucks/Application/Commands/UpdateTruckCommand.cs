using ERP.Contracts.Events;
using ERP.Contracts.Events.Trucks;
using ERP.Modules.Trucks.Application.Dtos;
using ERP.Modules.Trucks.Application.Interfaces;
using ERP.Modules.Trucks.Domain.Enums;
using ERP.SharedKernel.Exceptions;
using ERP.SharedKernel.Interfaces;

namespace ERP.Modules.Trucks.Application.Commands;

public sealed record UpdateTruckCommand(Guid Id, string Name, TruckStatus Status, string? Description);

public sealed class UpdateTruckHandler(ITruckRepository repository, IDateTimeProvider dateTime, IEventBus eventBus)
{
    public async Task<TruckDto> HandleAsync(UpdateTruckCommand command, CancellationToken cancellationToken = default)
    {
        var truck = await repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException("Truck", command.Id);

        var oldStatus = truck.Status;
        var now = dateTime.UtcNow;
        truck.Update(command.Name, command.Description, now);
        truck.TransitionTo(command.Status, now);

        await repository.SaveChangesAsync(cancellationToken);

        // Example on how cross-module communication would look like
        if (oldStatus != truck.Status)
            await eventBus.PublishAsync(
                new TruckStatusChangedEvent(truck.Id, oldStatus.ToString(), truck.Status.ToString()),
                cancellationToken);

        return TruckDto.FromEntity(truck);
    }
}
