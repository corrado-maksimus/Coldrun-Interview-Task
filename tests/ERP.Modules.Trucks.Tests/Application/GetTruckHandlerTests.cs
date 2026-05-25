using ERP.Modules.Trucks.Application.Queries;
using ERP.Modules.Trucks.Domain.Entities;
using ERP.Modules.Trucks.Tests.Application.Fakes;
using ERP.SharedKernel.Exceptions;

namespace ERP.Modules.Trucks.Tests.Application;

public sealed class GetTruckHandlerTests
{
    private static readonly DateTime Now = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task HandleAsync_ExistingTruck_ReturnsTruckDto()
    {
        var truck = Truck.Create("T001", "Truck One", Now, "desc");
        var repo = new FakeTruckRepository();
        repo.Seed(truck);
        var handler = new GetTruckHandler(repo);

        var result = await handler.HandleAsync(new GetTruckQuery(truck.Id));

        Assert.Equal(truck.Id, result.Id);
        Assert.Equal("T001", result.Code);
        Assert.Equal("Truck One", result.Name);
        Assert.Equal("desc", result.Description);
    }

    [Fact]
    public async Task HandleAsync_TruckNotFound_ThrowsNotFoundException()
    {
        var handler = new GetTruckHandler(new FakeTruckRepository());

        await Assert.ThrowsAsync<NotFoundException>(() =>
            handler.HandleAsync(new GetTruckQuery(Guid.NewGuid())));
    }
}
