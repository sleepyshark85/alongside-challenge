using System;
using AlongSide.VehiclePositionTrackingApi.Infrastructure;

namespace AlongSide.VehiclePositionTrackingApi.Implementations;

public class EventPublisher : IEventPublisher
{
    //This should be a factory instead
    IServiceProvider _services;

    public EventPublisher(IServiceProvider services)
    {
        _services = services;
    }

    public async Task PublicAsync<T>(T @event) where T : class
    {
        var handlers = _services.GetServices<IEventHandler<T>>();
        if (handlers?.Count() > 0)
        {
            var tasks = handlers.Select(h => h.HandleAsync(@event));

            await Task.WhenAll(tasks);
        }
    }
}
