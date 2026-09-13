using Microsoft.AspNetCore.Mvc;
using Smart_X_system_API.Models;
using Smart_X_system_API.Services;

namespace Smart_X_system_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TelemetryController : ControllerBase
    {
        private readonly TelemetryService _telemetryService;

        public TelemetryController(
            TelemetryService telemetryService)
        {
            _telemetryService = telemetryService;
        }

        // GET: /api/telemetry
        [HttpGet]
        public IActionResult GetTelemetry()
        {
            var telemetry =
                _telemetryService.GetAllTelemetry();

            return Ok(telemetry);
        }

        // GET: /api/telemetry/ESP32-003
        [HttpGet("{deviceId}")]
        public IActionResult GetTelemetryByDevice(
            string deviceId)
        {
            var telemetry =
                _telemetryService.GetTelemetryByDevice(deviceId);

            if (!telemetry.Any())
            {
                return NotFound(new
                {
                    message =
                        $"No telemetry found for {deviceId}."
                });
            }

            return Ok(telemetry);
        }

        // POST: /api/telemetry
        [HttpPost]
        public IActionResult ReceiveTelemetry(
            Telemetry telemetry)
        {
            if (string.IsNullOrWhiteSpace(
                telemetry.DeviceId))
            {
                return BadRequest(new
                {
                    message = "Device ID is required."
                });
            }

            try
            {
                var result =
                    _telemetryService.AddTelemetry(
                        telemetry);

                return CreatedAtAction(
                    nameof(GetTelemetryByDevice),
                    new
                    {
                        deviceId = result.DeviceId
                    },
                    result);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new
                {
                    message = ex.Message
                });
            }
        }
    }
}