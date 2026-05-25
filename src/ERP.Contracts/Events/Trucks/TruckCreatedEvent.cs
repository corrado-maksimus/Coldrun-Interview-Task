namespace ERP.Contracts.Events.Trucks;

public sealed record TruckCreatedEvent(Guid TruckId, string Code, string Name) : IIntegrationEvent;
