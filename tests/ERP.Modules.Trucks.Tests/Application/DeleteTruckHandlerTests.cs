using ERP.Contracts.Events.Trucks;
using ERP.Modules.Trucks.Application.Commands;
using ERP.Modules.Trucks.Domain.Entities;
using ERP.Modules.Trucks.Tests.Application.Fakes;
using ERP.SharedKernel.Exceptions;

namespace ERP.Modules.Trucks.Tests.Application;

public sealed class DeleteTruckHandlerTests
{
    private static readonly DateTime Now = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task HandleAsync_ExistingTruck_RemovesTruck()
    {
        var truck = Truck.Create("T001", "Truck", Now);
        var repo = new FakeTruckRepository();
        repo.Seed(truck);
        var handler = new DeleteTruckHandler(repo, new FakeEventBus());

        await handler.HandleAsync(new DeleteTruckCommand(truck.Id));

        Assert.Null(await repo.GetByIdAsync(truck.Id));
    }

    [Fact]
    public async Task HandleAsync_ExistingTruck_PublishesTruckDeletedEvent()
    {
        var truck = Truck.Create("T001", "Truck", Now);
        var repo = new FakeTruckRepository();
        repo.Seed(truck);
        var eventBus = new FakeEventBus();
        var handler = new DeleteTruckHandler(repo, eventBus);

        await handler.HandleAsync(new DeleteTruckCommand(truck.Id));

        var evt = Assert.Single(eventBus.Published.OfType<TruckDeletedEvent>());
        Assert.Equal(truck.Id, evt.TruckId);
        Assert.Equal("T001", evt.Code);
    }

    [Fact]
    public async Task HandleAsync_TruckNotFound_ThrowsNotFoundException()
    {
        var handler = new DeleteTruckHandler(new FakeTruckRepository(), new FakeEventBus());

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.HandleAsync(new DeleteTruckCommand(Guid.NewGuid())));
    }
}
