using System;

namespace AlongSide.VehiclePositionTrackingApi.Infrastructure;

public interface IEventPublisher
{
    Task PublicAsync<T>(T @event) where T : class;
}
