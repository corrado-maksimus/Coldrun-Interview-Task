using ERP.Application.Common.Exceptions;
using ERP.Application.Common.Interfaces;

namespace ERP.Application.Trucks.Commands;

public sealed record DeleteTruckCommand(Guid Id);

public sealed class DeleteTruckHandler(ITruckRepository repository)
{
    public async Task HandleAsync(DeleteTruckCommand command, CancellationToken cancellationToken = default)
    {
        var truck = await repository.GetByIdAsync(command.Id, cancellationToken)
            ?? throw new NotFoundException("Truck", command.Id);

        repository.Remove(truck);
        await repository.SaveChangesAsync(cancellationToken);
    }
}
