using System.Net;
using System.Net.Http.Json;
using ERP.API.Persistence;
using ERP.Host.Tests.Infrastructure;
using ERP.Modules.Trucks.Application.Dtos;
using ERP.Modules.Trucks.Domain.Entities;
using ERP.Modules.Trucks.Domain.Enums;
using ERP.SharedKernel.Models;
using Microsoft.Extensions.DependencyInjection;

namespace ERP.Host.Tests;

public sealed class TrucksApiTests : IClassFixture<TestWebApplicationFactory>, IAsyncLifetime
{
    private readonly TestWebApplicationFactory _factory;
    private readonly HttpClient _client;

    public TrucksApiTests(TestWebApplicationFactory factory)
    {
        _factory = factory;
        _client = factory.CreateClient();
    }

    public async Task InitializeAsync()
    {
        using var scope = _factory.Services.CreateScope();
        var db = scope.ServiceProvider.GetRequiredService<AppDbContext>();
        db.Set<Truck>().RemoveRange(db.Set<Truck>());
        await db.SaveChangesAsync();
    }

    public Task DisposeAsync() => Task.CompletedTask;

    [Fact]
    public async Task CreateTruck_ReturnsCreated()
    {
        var response = await _client.PostAsJsonAsync("/api/trucks", new
        {
            code = "TRK001",
            name = "Truck One",
            description = "Test truck"
        });

        Assert.Equal(HttpStatusCode.Created, response.StatusCode);

        var truck = await response.Content.ReadFromJsonAsync<TruckDto>(TestWebApplicationFactory.JsonOptions);
        Assert.NotNull(truck);
        Assert.Equal("TRK001", truck.Code);
        Assert.Equal(TruckStatus.OutOfService, truck.Status);
    }

    [Fact]
    public async Task CreateTruck_DuplicateCode_ReturnsConflict()
    {
        await _client.PostAsJsonAsync("/api/trucks", new { code = "DUP01", name = "A" });
        var response = await _client.PostAsJsonAsync("/api/trucks", new { code = "DUP01", name = "B" });

        Assert.Equal(HttpStatusCode.Conflict, response.StatusCode);
    }

    [Fact]
    public async Task GetTruck_NotFound_Returns404()
    {
        var response = await _client.GetAsync($"/api/trucks/{Guid.NewGuid()}");
        Assert.Equal(HttpStatusCode.NotFound, response.StatusCode);
    }

    [Fact]
    public async Task GetTrucks_ReturnsPaged()
    {
        await _client.PostAsJsonAsync("/api/trucks", new { code = "LST001", name = "Truck A" });
        await _client.PostAsJsonAsync("/api/trucks", new { code = "LST002", name = "Truck B" });

        var response = await _client.GetAsync("/api/trucks?pageSize=10&page=1");
        Assert.Equal(HttpStatusCode.OK, response.StatusCode);

        var result = await response.Content.ReadFromJsonAsync<PagedResult<TruckDto>>(TestWebApplicationFactory.JsonOptions);
        Assert.NotNull(result);
        Assert.True(result.TotalCount >= 2);
    }

    [Fact]
    public async Task UpdateTruck_ValidTransition_ReturnsOk()
    {
        var created = await CreateAndGetTruck("UPD001", "Update Test");

        var response = await _client.PutAsJsonAsync($"/api/trucks/{created.Id}", new
        {
            name = "Update Test",
            status = "Loading",
            description = (string?)null
        });

        Assert.Equal(HttpStatusCode.OK, response.StatusCode);
        var updated = await response.Content.ReadFromJsonAsync<TruckDto>(TestWebApplicationFactory.JsonOptions);
        Assert.Equal(TruckStatus.Loading, updated!.Status);
    }

    [Fact]
    public async Task UpdateTruck_InvalidTransition_Returns422()
    {
        var created = await CreateAndGetTruck("INV001", "Invalid Transition");

        await _client.PutAsJsonAsync($"/api/trucks/{created.Id}", new
        {
            name = "Invalid Transition",
            status = "Loading",
            description = (string?)null
        });

        var response = await _client.PutAsJsonAsync($"/api/trucks/{created.Id}", new
        {
            name = "Invalid Transition",
            status = "AtJob",
            description = (string?)null
        });

        Assert.Equal(HttpStatusCode.UnprocessableEntity, response.StatusCode);
    }

    [Fact]
    public async Task DeleteTruck_ReturnsNoContent()
    {
        var created = await CreateAndGetTruck("DEL001", "To Delete");

        var response = await _client.DeleteAsync($"/api/trucks/{created.Id}");
        Assert.Equal(HttpStatusCode.NoContent, response.StatusCode);

        var getResponse = await _client.GetAsync($"/api/trucks/{created.Id}");
        Assert.Equal(HttpStatusCode.NotFound, getResponse.StatusCode);
    }

    private async Task<TruckDto> CreateAndGetTruck(string code, string name)
    {
        var response = await _client.PostAsJsonAsync("/api/trucks", new { code, name });
        response.EnsureSuccessStatusCode();
        return (await response.Content.ReadFromJsonAsync<TruckDto>(TestWebApplicationFactory.JsonOptions))!;
    }
}
