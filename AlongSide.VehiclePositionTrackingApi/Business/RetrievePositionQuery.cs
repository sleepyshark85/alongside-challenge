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
        //Validate

        var position = await _latestPositionStore.GetPosition(vehicleId);

        //validate position

        return new PositionResponse(position.vehicleId, position.latitude, position.longtitude, position.timeStamp);
    }
}
