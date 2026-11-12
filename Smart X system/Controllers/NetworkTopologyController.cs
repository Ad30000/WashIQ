
using Microsoft.AspNetCore.Mvc;
using Smart_X_system.Services;

namespace Smart_X_system.Controllers
{
    // Microsoft, (n.d)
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



        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SearchTelemetryHistory(
            string deviceId,
            DateTime start,
            DateTime end)
        {
            if (string.IsNullOrWhiteSpace(deviceId))
            {
                ViewBag.TelemetryError = "Please select a valid device.";
            }
            else if (start > end)
            {
                ViewBag.TelemetryError =
                    "Start date cannot be after end date.";
            }
            else
            {
                try
                {
                    var telemetryRecords =
                        await _networkGraphApiService
                            .GetTelemetryHistoryAsync(start, end);

                    var deviceRecords = telemetryRecords
                        .Where(record =>
                            record.DeviceId.Equals(
                                deviceId.Trim(),
                                StringComparison.OrdinalIgnoreCase))
                        .OrderBy(record => record.RecordedAt)
                        .ToList();

                    ViewBag.TelemetryResults = deviceRecords;
                    ViewBag.TelemetryDeviceId = deviceId.Trim();
                    ViewBag.TelemetryStartDate = start.ToString("yyyy-MM-dd");
                    ViewBag.TelemetryEndDate = end.ToString("yyyy-MM-dd");

                    if (!deviceRecords.Any())
                    {
                        ViewBag.TelemetryMessage =
                            "No historical telemetry records were found for this device and date range.";
                    }
                }
                catch (HttpRequestException)
                {
                    ViewBag.TelemetryError =
                        "Unable to retrieve historical telemetry. Please check that the API is running.";
                }
                catch (ArgumentException ex)
                {
                    ViewBag.TelemetryError = ex.Message;
                }
            }

            await LoadDashboardDataAsync();

            return View("Index");
        }


        private async Task LoadDashboardDataAsync()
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



    }
}


//Title: Overview of ASP.NET Core MVC
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/aspnet/core/mvc/overview?view=aspnetcore-10.0


