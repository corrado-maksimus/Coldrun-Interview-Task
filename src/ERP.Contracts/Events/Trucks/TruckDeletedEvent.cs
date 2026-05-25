namespace ERP.Contracts.Events.Trucks;

public sealed record TruckDeletedEvent(Guid TruckId, string Code) : IIntegrationEvent;
