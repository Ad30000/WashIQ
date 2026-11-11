using Microsoft.AspNetCore.Mvc;
using Smart_X_system_API.Services;

namespace Smart_X_system_API.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class NetworkGraphController : ControllerBase
    {
        private readonly NetworkGraphService _networkGraphService;

        public NetworkGraphController(
            NetworkGraphService networkGraphService)
        {
            _networkGraphService = networkGraphService;
        }

        [HttpGet("bfs")]
        public IActionResult GetBreadthFirstSearch(
            [FromQuery] string startDeviceId)
        {
            try
            {
                var result = _networkGraphService
                    .BreadthFirstSearch(startDeviceId);

                return Ok(new
                {
                    StartDevice = startDeviceId,
                    TraversalMethod = "Breadth-First Search",
                    ReachableDevices = result,
                    TotalReachableDevices = result.Count
                });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }
    }
}