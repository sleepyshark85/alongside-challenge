using System;

namespace AlongSide.VehiclePositionTrackingApi.Infrastructure;

public interface IEventHandler<T> where T : class
{
    Task HandleAsync(T @event);
}
