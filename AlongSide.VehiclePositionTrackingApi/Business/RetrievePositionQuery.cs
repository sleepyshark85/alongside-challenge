using System;
using AlongSide.VehiclePositionTrackingApi.Controllers;
using AlongSide.VehiclePositionTrackingApi.Infrastructure;

namespace AlongSide.VehiclePositionTrackingApi.Business;

public class RetrievePositionQuery
{
    ILatestPositionStore _latestPositionStore;

    public RetrievePositionQuery(ILatestPositionStore latestPositionStore)
    {
        _latestPositionStore = latestPositionStore;
    }

    public async Task<PositionResponse> HandleAsync(int vehicleId)
    {
        if (vehicleId <= 0)
            throw new ArgumentException("Vehicle ID must be greater than 0", nameof(vehicleId));

        var position = await _latestPositionStore.GetPosition(vehicleId);

        if (position == null)
            return null;

        if (position.latitude < -90 || position.latitude > 90)
            throw new InvalidOperationException($"Invalid latitude value {position.latitude} in stored position for vehicle {vehicleId}");

        if (position.longtitude < -180 || position.longtitude > 180)
            throw new InvalidOperationException($"Invalid longitude value {position.longtitude} in stored position for vehicle {vehicleId}");

        return new PositionResponse(position.vehicleId, position.latitude, position.longtitude, position.timeStamp);
    }
}
