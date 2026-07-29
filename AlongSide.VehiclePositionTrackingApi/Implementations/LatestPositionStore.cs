using System;
using AlongSide.VehiclePositionTrackingApi.Infrastructure;

namespace AlongSide.VehiclePositionTrackingApi.Implementations;

public class LatestPositionStore : ILatestPositionStore
{
    Dictionary<int, Position> _store = new();

    public Task<Position> GetPosition(int id)
    {
        return Task.FromResult(_store[id]);
    }

    public async Task UpdatePosition(Position position)
    {
        _store[position.vehicleId] = position;
        await Task.CompletedTask;
    }
}
