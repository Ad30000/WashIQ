
using Microsoft.AspNetCore.Mvc;
using Smart_X_system.Services;

namespace Smart_X_system.Controllers
{
    public class NetworkTopologyController : Controller
    {
        private readonly NetworkGraphApiService _networkGraphApiService;

        public NetworkTopologyController(
            NetworkGraphApiService networkGraphApiService)
        {
            _networkGraphApiService = networkGraphApiService;
        }

        public async Task<IActionResult> Index()
        {
            ViewData["Title"] = "Network Topology & Mesh Routing";

            try
            {
                var networkStatus = await _networkGraphApiService
                    .GetNetworkStatusAsync("ESP32-001");

                var minimumSpanningTree = await _networkGraphApiService
                    .GetMinimumSpanningTreeAsync("ESP32-001");

                var networkTopology = await _networkGraphApiService
                    .GetNetworkTopologyAsync();

                ViewBag.NetworkStatus = networkStatus;
                ViewBag.MinimumSpanningTree = minimumSpanningTree;
                ViewBag.NetworkTopology = networkTopology;
            }
            catch (HttpRequestException)
            {
                ViewBag.ApiError =
                    "Unable to retrieve network information. Please check that the API is running.";
            }

            return View();
        }


        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> FindRoutingPath(string startDeviceId)
        {
            if (string.IsNullOrWhiteSpace(startDeviceId))
            {
                ViewBag.RoutingError = "Please enter a valid device ID.";
                return await Index();
            }

            try
            {
                var traversalResults = await _networkGraphApiService
                .GetBreadthFirstSearchAsync(startDeviceId.Trim());

                ViewBag.RoutingResults = traversalResults.ReachableDevices;
                ViewBag.RoutingStartDevice = traversalResults.StartDevice;
                ViewBag.RoutingMethod = traversalResults.TraversalMethod;
                ViewBag.TotalReachableDevices = traversalResults.TotalReachableDevices;
            }
            catch (HttpRequestException)
            {
                ViewBag.RoutingError =
                    "Unable to retrieve routing information. Please check that the API is running.";
            }

            catch (InvalidOperationException ex)
            {
                ViewBag.RoutingError = ex.Message;
                ViewBag.RoutingStartDevice = startDeviceId.Trim();
            }

            var networkStatus = await _networkGraphApiService
            .GetNetworkStatusAsync("ESP32-001");

            var minimumSpanningTree = await _networkGraphApiService
                .GetMinimumSpanningTreeAsync("ESP32-001");

            var networkTopology = await _networkGraphApiService
                .GetNetworkTopologyAsync();

            ViewBag.NetworkStatus = networkStatus;
            ViewBag.MinimumSpanningTree = minimumSpanningTree;
            ViewBag.NetworkTopology = networkTopology;

            return View("Index");
        }

    }
}
