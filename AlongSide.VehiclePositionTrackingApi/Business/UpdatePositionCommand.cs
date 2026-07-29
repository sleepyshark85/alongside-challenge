using System;
using AlongSide.VehiclePositionTrackingApi.Controllers;
using AlongSide.VehiclePositionTrackingApi.Infrastructure;

namespace AlongSide.VehiclePositionTrackingApi.Business;

public class UpdatePositionCommand
{
    IEventPublisher _eventPublisher;

    public UpdatePositionCommand(IEventPublisher eventPublisher)
    {
        _eventPublisher = eventPublisher;
    }

    public async Task<UpdatePositionResult> HandleAsync(PositionUpdateRequest request)
    {
        if (request == null)
            return new UpdatePositionResult(false, true, "Request cannot be null");

        if (request.vehicleId <= 0)
            return new UpdatePositionResult(false, true, "Vehicle ID must be greater than 0");

        if (request.latitude < -90 || request.latitude > 90)
            return new UpdatePositionResult(false, true, "Latitude must be between -90 and 90 degrees");

        if (request.longtitude < -180 || request.longtitude > 180)
            return new UpdatePositionResult(false, true, "Longitude must be between -180 and 180 degrees");

        try
        {
            await _eventPublisher.PublicAsync(new PositionUpdatedEvent(request.vehicleId, request.latitude, request.longtitude, DateTime.UtcNow));
            return new UpdatePositionResult(true, false, "Success");
        }
        catch (Exception ex)
        {
            return new UpdatePositionResult(false, false, $"An error occurred: {ex.Message}");
        }
    }
}

public record UpdatePositionResult
(
    bool IsSuccess,
    bool ValidationFailed,
    string Message
);

