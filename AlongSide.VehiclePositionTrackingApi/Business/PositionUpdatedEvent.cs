using System;

namespace AlongSide.VehiclePositionTrackingApi.Business;

public record PositionUpdatedEvent
(
    int vehicleId,
    decimal latitude,
    decimal longtitude,
    DateTime timeStamp
);