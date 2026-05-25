using ERP.Contracts.Events;

namespace ERP.Modules.Trucks.Tests.Application.Fakes;

internal sealed class FakeEventBus : IEventBus
{
    private readonly List<IIntegrationEvent> _published = [];

    public IReadOnlyList<IIntegrationEvent> Published => _published;

    public Task PublishAsync<T>(T @event, CancellationToken cancellationToken = default)
        where T : IIntegrationEvent
    {
        _published.Add(@event);
        return Task.CompletedTask;
    }
}
