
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
    }
}
