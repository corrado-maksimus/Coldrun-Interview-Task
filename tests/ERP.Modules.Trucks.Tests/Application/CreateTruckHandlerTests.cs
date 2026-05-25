using ERP.Contracts.Events.Trucks;
using ERP.Modules.Trucks.Application.Commands;
using ERP.Modules.Trucks.Domain.Entities;
using ERP.Modules.Trucks.Domain.Enums;
using ERP.Modules.Trucks.Tests.Application.Fakes;
using ERP.SharedKernel.Exceptions;

namespace ERP.Modules.Trucks.Tests.Application;

public sealed class CreateTruckHandlerTests
{
    private static readonly DateTime Now = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task HandleAsync_NewCode_ReturnsTruckDto()
    {
        var eventBus = new FakeEventBus();
        var handler = new CreateTruckHandler(new FakeTruckRepository(), new FakeDateTimeProvider(Now), eventBus);

        var result = await handler.HandleAsync(new CreateTruckCommand("T001", "Truck One", "desc"));

        Assert.Equal("T001", result.Code);
        Assert.Equal("Truck One", result.Name);
        Assert.Equal("desc", result.Description);
        Assert.Equal(TruckStatus.OutOfService, result.Status);
        Assert.Equal(Now, result.CreatedAt);
    }

    [Fact]
    public async Task HandleAsync_NewCode_PublishesTruckCreatedEvent()
    {
        var eventBus = new FakeEventBus();
        var handler = new CreateTruckHandler(new FakeTruckRepository(), new FakeDateTimeProvider(Now), eventBus);

        var result = await handler.HandleAsync(new CreateTruckCommand("T001", "Truck One", null));

        var evt = Assert.Single(eventBus.Published.OfType<TruckCreatedEvent>());
        Assert.Equal(result.Id, evt.TruckId);
        Assert.Equal("T001", evt.Code);
        Assert.Equal("Truck One", evt.Name);
    }

    [Fact]
    public async Task HandleAsync_DuplicateCode_ThrowsConflictException()
    {
        var repo = new FakeTruckRepository();
        repo.Seed(Truck.Create("T001", "Truck One", Now));
        var handler = new CreateTruckHandler(repo, new FakeDateTimeProvider(Now), new FakeEventBus());

        await Assert.ThrowsAsync<ConflictException>(() =>
            handler.HandleAsync(new CreateTruckCommand("T001", "Truck Two", null)));
    }
}
