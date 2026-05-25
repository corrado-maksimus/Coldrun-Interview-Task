using ERP.Contracts.Events;
using ERP.Contracts.Events.Trucks;
using ERP.Modules.Trucks.Application.Dtos;
using ERP.Modules.Trucks.Application.Interfaces;
using ERP.Modules.Trucks.Domain.Entities;
using ERP.SharedKernel.Exceptions;
using ERP.SharedKernel.Interfaces;

namespace ERP.Modules.Trucks.Application.Commands;

public sealed record CreateTruckCommand(string Code, string Name, string? Description);

public sealed class CreateTruckHandler(ITruckRepository repository, IDateTimeProvider dateTime, IEventBus eventBus)
{
    public async Task<TruckDto> HandleAsync(CreateTruckCommand command, CancellationToken cancellationToken = default)
    {
        if (await repository.CodeExistsAsync(command.Code, cancellationToken: cancellationToken))
            throw new ConflictException("Truck", "Code", command.Code);

        var truck = Truck.Create(command.Code, command.Name, dateTime.UtcNow, command.Description);

        await repository.AddAsync(truck, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        // Example on how cross-module communication would look like
        await eventBus.PublishAsync(new TruckCreatedEvent(truck.Id, truck.Code, truck.Name), cancellationToken);

        return TruckDto.FromEntity(truck);
    }
}
