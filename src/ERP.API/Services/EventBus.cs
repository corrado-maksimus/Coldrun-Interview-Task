using ERP.Contracts.Events;
using Microsoft.Extensions.DependencyInjection;

namespace ERP.API.Services;


// Simple example implementation for demonstration on how cross-module communication would look like 
public sealed class EventBus(IServiceProvider services) : IEventBus
{
    public async Task PublishAsync<T>(T @event, CancellationToken cancellationToken = default)
        where T : IIntegrationEvent
    {
        var handlers = services.GetServices<IEventHandler<T>>();
        foreach (var handler in handlers)
            await handler.HandleAsync(@event, cancellationToken);
    }
}
