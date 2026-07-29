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
                return Ok(new { message = result.Message });
            else if (result.ValidationFailed)
                return BadRequest(new { error = result.Message });
            else
                return StatusCode(500, new { error = result.Message });
        }

        [HttpGet]
        [Route("{id}")]
        public async Task<ActionResult> GetPosition(int id)
        {
            try
            {
                var result = await _positionQuery.HandleAsync(id);

                if (result is null)
                    return NotFound(new { error = $"Position not found for vehicle {id}" });

                return Ok(result);
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { error = ex.Message });
            }
            catch (InvalidOperationException ex)
            {
                return StatusCode(500, new { error = ex.Message });
            }
            catch (Exception ex)
            {
                return StatusCode(500, new { error = "An unexpected error occurred", details = ex.Message });
            }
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
