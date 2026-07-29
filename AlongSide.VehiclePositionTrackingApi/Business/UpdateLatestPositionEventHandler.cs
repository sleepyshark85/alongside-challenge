using System;
using AlongSide.VehiclePositionTrackingApi.Business;
using AlongSide.VehiclePositionTrackingApi.Infrastructure;

namespace AlongSide.VehiclePositionTrackingApi.Business;

public class UpdateLatestPositionEventHandler : IEventHandler<PositionUpdatedEvent>
{
    ILatestPositionStore _store;

    public UpdateLatestPositionEventHandler(ILatestPositionStore store)
    {
        _store = store;
    }

    public async Task HandleAsync(PositionUpdatedEvent @event)
    {
        await _store.UpdatePosition(new Position(@event.vehicleId, @event.latitude, @event.longtitude, @event.timeStamp));
    }
}
