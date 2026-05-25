using ERP.Modules.Trucks.Domain.Entities;
using ERP.Modules.Trucks.Domain.Enums;
using ERP.Modules.Trucks.Domain.Exceptions;

namespace ERP.Modules.Trucks.Tests.Domain;

public sealed class TruckStatusTransitionTests
{
    private static readonly DateTime Now = new(2026, 1, 1, 0, 0, 0, DateTimeKind.Utc);

    private static Truck CreateTruck() => Truck.Create("ABC123", "Test Truck", Now);

    [Fact]
    public void NewTruck_HasOutOfServiceStatus()
    {
        var truck = CreateTruck();
        Assert.Equal(TruckStatus.OutOfService, truck.Status);
    }

    [Theory]
    [InlineData(TruckStatus.Loading)]
    [InlineData(TruckStatus.ToJob)]
    [InlineData(TruckStatus.AtJob)]
    [InlineData(TruckStatus.Returning)]
    public void FromOutOfService_CanTransitionToAnyStatus(TruckStatus target)
    {
        var truck = CreateTruck();
        truck.TransitionTo(target, Now);
        Assert.Equal(target, truck.Status);
    }

    [Theory]
    [InlineData(TruckStatus.OutOfService)]
    [InlineData(TruckStatus.Loading)]
    [InlineData(TruckStatus.ToJob)]
    [InlineData(TruckStatus.AtJob)]
    [InlineData(TruckStatus.Returning)]
    public void AnyStatus_CanTransitionToOutOfService(TruckStatus from)
    {
        var truck = CreateTruck();
        if (from != TruckStatus.OutOfService)
            truck.TransitionTo(from, Now);

        truck.TransitionTo(TruckStatus.OutOfService, Now);
        Assert.Equal(TruckStatus.OutOfService, truck.Status);
    }

    [Fact]
    public void Loading_CanTransitionToToJob()
    {
        var truck = CreateTruck();
        truck.TransitionTo(TruckStatus.Loading, Now);
        truck.TransitionTo(TruckStatus.ToJob, Now);
        Assert.Equal(TruckStatus.ToJob, truck.Status);
    }

    [Fact]
    public void ToJob_CanTransitionToAtJob()
    {
        var truck = CreateTruck();
        truck.TransitionTo(TruckStatus.ToJob, Now);
        truck.TransitionTo(TruckStatus.AtJob, Now);
        Assert.Equal(TruckStatus.AtJob, truck.Status);
    }

    [Fact]
    public void AtJob_CanTransitionToReturning()
    {
        var truck = CreateTruck();
        truck.TransitionTo(TruckStatus.AtJob, Now);
        truck.TransitionTo(TruckStatus.Returning, Now);
        Assert.Equal(TruckStatus.Returning, truck.Status);
    }

    [Fact]
    public void Returning_CanTransitionToLoading()
    {
        var truck = CreateTruck();
        truck.TransitionTo(TruckStatus.Returning, Now);
        truck.TransitionTo(TruckStatus.Loading, Now);
        Assert.Equal(TruckStatus.Loading, truck.Status);
    }

    [Theory]
    [InlineData(TruckStatus.Loading, TruckStatus.AtJob)]
    [InlineData(TruckStatus.Loading, TruckStatus.Returning)]
    [InlineData(TruckStatus.ToJob, TruckStatus.Loading)]
    [InlineData(TruckStatus.ToJob, TruckStatus.Returning)]
    [InlineData(TruckStatus.AtJob, TruckStatus.Loading)]
    [InlineData(TruckStatus.AtJob, TruckStatus.ToJob)]
    [InlineData(TruckStatus.Returning, TruckStatus.ToJob)]
    [InlineData(TruckStatus.Returning, TruckStatus.AtJob)]
    public void InvalidTransitions_ThrowException(TruckStatus from, TruckStatus to)
    {
        var truck = CreateTruck();
        truck.TransitionTo(from, Now);

        Assert.Throws<InvalidStatusTransitionException>(() => truck.TransitionTo(to, Now));
    }

    [Fact]
    public void TransitionToSameStatus_IsNoOp()
    {
        var truck = CreateTruck();
        truck.TransitionTo(TruckStatus.Loading, Now);
        var updatedAt = truck.UpdatedAt;

        truck.TransitionTo(TruckStatus.Loading, Now.AddHours(1));

        Assert.Equal(TruckStatus.Loading, truck.Status);
        Assert.Equal(updatedAt, truck.UpdatedAt);
    }
}
