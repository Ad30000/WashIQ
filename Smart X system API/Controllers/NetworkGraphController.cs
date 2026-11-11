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


        [HttpGet("mst")]
        public IActionResult GetMinimumSpanningTree(
            [FromQuery] string startDeviceId)
        {
            try
            {
                var minimumSpanningTree = _networkGraphService
                    .PrimMinimumSpanningTree(startDeviceId);

                var totalPowerCost = minimumSpanningTree
                    .Sum(edge => edge.PowerCost);

                return Ok(new
                {
                    StartDevice = startDeviceId,
                    Algorithm = "Prim's Minimum Spanning Tree",
                    Connections = minimumSpanningTree,
                    TotalConnections = minimumSpanningTree.Count,
                    TotalPowerCost = totalPowerCost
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


        [HttpGet("status")]
        public IActionResult GetNetworkStatus(
        [FromQuery] string gatewayDeviceId)
        {
            try
            {
                var networkStatus = _networkGraphService
                    .GetNetworkStatus(gatewayDeviceId);

                return Ok(new
                {
                    GatewayDevice = gatewayDeviceId,
                    TotalDevices = networkStatus.Count,
                    ConnectedDevices = networkStatus.Count(
                        device => device.NetworkStatus == "Connected"),
                    DisconnectedDevices = networkStatus.Count(
                        device => device.NetworkStatus == "Disconnected"),
                    UnreachableDevices = networkStatus.Count(
                        device => device.NetworkStatus == "Unreachable from gateway"),
                    Devices = networkStatus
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

        [HttpGet("topology")]
        public IActionResult GetNetworkTopology()
        {
            var topology = _networkGraphService.GetNetworkTopology();

            return Ok(new
            {
                TotalDevices = topology.Devices.Count,
                TotalConnections = topology.Connections.Count,
                Devices = topology.Devices,
                Connections = topology.Connections
            });
        }

    }

}
