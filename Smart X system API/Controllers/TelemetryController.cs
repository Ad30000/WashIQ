using Microsoft.AspNetCore.Mvc;
using Smart_X_system_API.Models;

namespace Smart_X_system_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class TelemetryController : ControllerBase
    {
        private static readonly List<Telemetry> TelemetryData = new()
        {
            new Telemetry
            {
                Id = 1,
                DeviceId = "ESP32-001",
                Temperature = 31.4,
                WaterLevel = 72.0,
                Vibration = 0.18,
                IsConnected = true,
                RecordedAt = DateTime.UtcNow.AddMinutes(-2),
                Status = "Normal"
            },

            new Telemetry
            {
                Id = 2,
                DeviceId = "ESP32-002",
                Temperature = 32.1,
                WaterLevel = 68.5,
                Vibration = 0.21,
                IsConnected = true,
                RecordedAt = DateTime.UtcNow.AddMinutes(-1),
                Status = "Normal"
            },

            new Telemetry
            {
                Id = 3,
                DeviceId = "ESP32-003",
                Temperature = 34.8,
                WaterLevel = 71.2,
                Vibration = 4.85,
                IsConnected = true,
                RecordedAt = DateTime.UtcNow,
                Status = "Warning"
            }
        };

        [HttpGet]
        public IActionResult GetTelemetry()
        {
            return Ok(TelemetryData);
        }

        [HttpGet("{deviceId}")]
        public IActionResult GetTelemetryByDevice(string deviceId)
        {
            var deviceTelemetry = TelemetryData
                .Where(t => t.DeviceId.Equals(
                    deviceId,
                    StringComparison.OrdinalIgnoreCase))
                .OrderByDescending(t => t.RecordedAt)
                .ToList();

            if (!deviceTelemetry.Any())
            {
                return NotFound(new
                {
                    message = $"No telemetry found for device {deviceId}."
                });
            }

            return Ok(deviceTelemetry);
        }

        [HttpPost]
        public IActionResult ReceiveTelemetry(Telemetry telemetry)
        {
            telemetry.Id = TelemetryData.Count + 1;
            telemetry.RecordedAt = DateTime.UtcNow;

            if (telemetry.Vibration.HasValue &&
                telemetry.Vibration.Value >= 4.0)
            {
                telemetry.Status = "Warning";
            }
            else
            {
                telemetry.Status = "Normal";
            }

            TelemetryData.Add(telemetry);

            return CreatedAtAction(
                nameof(GetTelemetryByDevice),
                new { deviceId = telemetry.DeviceId },
                telemetry);
        }
    }
}