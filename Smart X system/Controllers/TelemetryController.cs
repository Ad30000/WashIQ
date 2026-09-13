using Microsoft.AspNetCore.Mvc;
using Smart_X_system.Services;

namespace Smart_X_system.Controllers
{
    public class TelemetryController : Controller
    {
        private readonly TelemetryApiService _telemetryApiService;

        public TelemetryController(
            TelemetryApiService telemetryApiService)
        {
            _telemetryApiService = telemetryApiService;
        }

        [HttpGet]
        public async Task<IActionResult> Index(string? deviceId)
        {
            if (!string.IsNullOrWhiteSpace(deviceId))
            {
                var deviceTelemetry =
                    await _telemetryApiService
                        .GetTelemetryByDeviceAsync(deviceId);

                ViewBag.DeviceId = deviceId;

                return View(deviceTelemetry);
            }

            var telemetry =
                await _telemetryApiService
                    .GetTelemetryAsync();

            return View(telemetry);
        }
    }
}