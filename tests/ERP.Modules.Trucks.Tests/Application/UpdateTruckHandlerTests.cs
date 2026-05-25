using ERP.Contracts.Events.Trucks;
using ERP.Modules.Trucks.Application.Commands;
using ERP.Modules.Trucks.Domain.Entities;
using ERP.Modules.Trucks.Domain.Enums;
using ERP.Modules.Trucks.Domain.Exceptions;
using ERP.Modules.Trucks.Tests.Application.Fakes;
using ERP.SharedKernel.Exceptions;

namespace ERP.Modules.Trucks.Tests.Application;

public sealed class UpdateTruckHandlerTests
{
    private static readonly DateTime Now = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task HandleAsync_ValidTransition_ReturnsUpdatedDto()
    {
        var truck = Truck.Create("T001", "Old Name", Now);
        var repo = new FakeTruckRepository();
        repo.Seed(truck);
        var handler = new UpdateTruckHandler(repo, new FakeDateTimeProvider(Now), new FakeEventBus());

        var result = await handler.HandleAsync(
            new UpdateTruckCommand(truck.Id, "New Name", TruckStatus.Loading, "new desc"));

        Assert.Equal("New Name", result.Name);
        Assert.Equal(TruckStatus.Loading, result.Status);
        Assert.Equal("new desc", result.Description);
    }

    [Fact]
    public async Task HandleAsync_ValidTransition_PublishesTruckStatusChangedEvent()
    {
        var truck = Truck.Create("T001", "Truck", Now);
        var repo = new FakeTruckRepository();
        repo.Seed(truck);
        var eventBus = new FakeEventBus();
        var handler = new UpdateTruckHandler(repo, new FakeDateTimeProvider(Now), eventBus);

        await handler.HandleAsync(new UpdateTruckCommand(truck.Id, "Truck", TruckStatus.Loading, null));

        var evt = Assert.Single(eventBus.Published.OfType<TruckStatusChangedEvent>());
        Assert.Equal(truck.Id, evt.TruckId);
        Assert.Equal(TruckStatus.OutOfService.ToString(), evt.OldStatus);
        Assert.Equal(TruckStatus.Loading.ToString(), evt.NewStatus);
    }

    [Fact]
    public async Task HandleAsync_SameStatus_DoesNotPublishStatusChangedEvent()
    {
        var truck = Truck.Create("T001", "Truck", Now);
        var repo = new FakeTruckRepository();
        repo.Seed(truck);
        var eventBus = new FakeEventBus();
        var handler = new UpdateTruckHandler(repo, new FakeDateTimeProvider(Now), eventBus);

        var result = await handler.HandleAsync(
            new UpdateTruckCommand(truck.Id, "Truck", TruckStatus.OutOfService, null));

        Assert.Equal(TruckStatus.OutOfService, result.Status);
        Assert.Empty(eventBus.Published.OfType<TruckStatusChangedEvent>());
    }

    [Fact]
    public async Task HandleAsync_TruckNotFound_ThrowsNotFoundException()
    {
        var handler = new UpdateTruckHandler(new FakeTruckRepository(), new FakeDateTimeProvider(Now), new FakeEventBus());

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.HandleAsync(new UpdateTruckCommand(Guid.NewGuid(), "Name", TruckStatus.OutOfService, null)));
    }

    [Fact]
    public async Task HandleAsync_InvalidTransition_ThrowsInvalidStatusTransitionException()
    {
        var truck = Truck.Create("T001", "Truck", Now);
        truck.TransitionTo(TruckStatus.Loading, Now);
        var repo = new FakeTruckRepository();
        repo.Seed(truck);
        var handler = new UpdateTruckHandler(repo, new FakeDateTimeProvider(Now), new FakeEventBus());

        await Assert.ThrowsAsync<InvalidStatusTransitionException>(() =>
            handler.HandleAsync(new UpdateTruckCommand(truck.Id, "Truck", TruckStatus.AtJob, null)));
    }
}
