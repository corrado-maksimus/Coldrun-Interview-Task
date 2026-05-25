using ERP.Application.Common.Exceptions;
using ERP.Application.Common.Interfaces;
using ERP.Application.Trucks.Dtos;
using ERP.Domain.Entities;

namespace ERP.Application.Trucks.Commands;

public sealed record CreateTruckCommand(string Code, string Name, string? Description);

public sealed class CreateTruckHandler(ITruckRepository repository, IDateTimeProvider dateTime)
{
    public async Task<TruckDto> HandleAsync(CreateTruckCommand command, CancellationToken cancellationToken = default)
    {
        if (await repository.CodeExistsAsync(command.Code, cancellationToken: cancellationToken))
            throw new ConflictException("Truck", "Code", command.Code);

        var truck = Truck.Create(command.Code, command.Name, dateTime.UtcNow, command.Description);

        await repository.AddAsync(truck, cancellationToken);
        await repository.SaveChangesAsync(cancellationToken);

        return TruckDto.FromEntity(truck);
    }
}
