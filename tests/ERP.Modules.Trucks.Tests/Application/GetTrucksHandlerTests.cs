using ERP.Modules.Trucks.Application.Models;
using ERP.Modules.Trucks.Application.Queries;
using ERP.Modules.Trucks.Domain.Entities;
using ERP.Modules.Trucks.Tests.Application.Fakes;

namespace ERP.Modules.Trucks.Tests.Application;

public sealed class GetTrucksHandlerTests
{
    private static readonly DateTime Now = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    [Fact]
    public async Task HandleAsync_ReturnsMappedPagedResult()
    {
        var repo = new FakeTruckRepository();
        repo.Seed(
            Truck.Create("T001", "Truck A", Now),
            Truck.Create("T002", "Truck B", Now));
        var handler = new GetTrucksHandler(repo);

        var result = await handler.HandleAsync(new GetTrucksQuery(new TruckFilter()));

        Assert.Equal(2, result.TotalCount);
        Assert.Equal(2, result.Items.Count);
        Assert.Contains(result.Items, dto => dto.Code == "T001");
        Assert.Contains(result.Items, dto => dto.Code == "T002");
    }

    [Fact]
    public async Task HandleAsync_NoTrucks_ReturnsEmptyPagedResult()
    {
        var handler = new GetTrucksHandler(new FakeTruckRepository());

        var result = await handler.HandleAsync(new GetTrucksQuery(new TruckFilter()));

        Assert.Equal(0, result.TotalCount);
        Assert.Empty(result.Items);
    }
}
