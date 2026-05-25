namespace ERP.Contracts.Events.Trucks;

public sealed record TruckStatusChangedEvent(Guid TruckId, string OldStatus, string NewStatus) : IIntegrationEvent;
