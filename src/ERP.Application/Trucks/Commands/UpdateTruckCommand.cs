using ERP.Application.Common.Exceptions;
using ERP.Application.Common.Interfaces;
using ERP.Application.Trucks.Dtos;
using ERP.Domain.Enums;

namespace ERP.Application.Trucks.Commands;

public sealed record UpdateTruckCommand(Guid Id, string Name, TruckStatus Status, string? Description);

public sealed class UpdateTruckHandler(ITruckRepository repository, IDateTimeProvider dateTime)
{
    public async Task<TruckDto> HandleAsync(UpdateTruckCommand command, CancellationToken cancellationToken = default)
    {
        var truck = await repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException("Truck", command.Id);

        var now = dateTime.UtcNow;
        truck.Update(command.Name, command.Description, now);
        truck.TransitionTo(command.Status, now);

        await repository.SaveChangesAsync(cancellationToken);

        return TruckDto.FromEntity(truck);
    }
}
