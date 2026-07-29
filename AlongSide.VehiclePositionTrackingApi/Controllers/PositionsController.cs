using AlongSide.VehiclePositionTrackingApi.Business;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Http.HttpResults;
using Microsoft.AspNetCore.Mvc;

namespace AlongSide.VehiclePositionTrackingApi.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class PositionsController : ControllerBase
    {
        UpdatePositionCommand _updateCommand;
        RetrievePositionQuery _positionQuery;

        public PositionsController(UpdatePositionCommand updateCommand, RetrievePositionQuery positionQuery)
        {
            _updateCommand = updateCommand;
            _positionQuery = positionQuery;
        }

        [HttpPost]
        public async Task<ActionResult> UpdatePosition(PositionUpdateRequest request)
        {
            var result = await _updateCommand.HandleAsync(request);

            if (result.IsSuccess)
                return Ok();
            else if (result.ValidationFailed)
                return BadRequest(result.Message);
            else
                return Problem();
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult> GetPosition(int id)
        {
            var result = await _positionQuery.HandleAsync(id);

            return result is not null ? Ok(result) : NotFound();
        }
    }

    public record PositionUpdateRequest
    (
        int vehicleId,
        decimal latitude,
        decimal longtitude
    );

    public record PositionResponse
    (
        int vehicleId,
        decimal latitude,
        decimal longtitude,
        DateTime timeStamp
    );
}
