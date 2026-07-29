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
        //Validate the request

        await _eventPublisher.PublicAsync(new PositionUpdatedEvent(request.vehicleId, request.latitude, request.longtitude, DateTime.UtcNow));

        //Handle errors too

        return new UpdatePositionResult(true, false, "Success");
    }
}

public record UpdatePositionResult
(
    bool IsSuccess,
    bool ValidationFailed,
    string Message
);

