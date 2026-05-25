using ERP.Contracts.Events;
using ERP.Contracts.Events.Trucks;
using ERP.Modules.Trucks.Application.Interfaces;
using ERP.SharedKernel.Exceptions;

namespace ERP.Modules.Trucks.Application.Commands;

public sealed record DeleteTruckCommand(Guid Id);

public sealed class DeleteTruckHandler(ITruckRepository repository, IEventBus eventBus)
{
    public async Task HandleAsync(DeleteTruckCommand command, CancellationToken cancellationToken = default)
    {
        var truck = await repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException("Truck", command.Id);

        repository.Remove(truck);
        await repository.SaveChangesAsync(cancellationToken);

        // Example on how cross-module communication would look like
        await eventBus.PublishAsync(new TruckDeletedEvent(truck.Id, truck.Code), cancellationToken);
    }
}
