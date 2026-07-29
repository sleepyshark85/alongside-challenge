using System;

namespace AlongSide.VehiclePositionTrackingApi.Infrastructure;

public interface ILatestPositionStore
{
    Task UpdatePosition(Position position);
    Task<Position> GetPosition(int id);
}

public record Position
(
    int vehicleId,
    decimal latitude,
    decimal longtitude,
    DateTime timeStamp
);