using Microsoft.AspNetCore.Mvc;
using Smart_X_system.Models;

namespace Smart_X_system.Controllers
{
    public class TelemetryController : Controller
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
            },

            new Telemetry
            {
                Id = 4,
                DeviceId = "ESP32-001",
                Temperature = 30.9,
                WaterLevel = 70.4,
                Vibration = 0.16,
                IsConnected = true,
                RecordedAt = DateTime.UtcNow.AddMinutes(-5),
                Status = "Normal"
            },

            new Telemetry
            {
                Id = 5,
                DeviceId = "ESP32-002",
                Temperature = 33.2,
                WaterLevel = 76.8,
                Vibration = 0.24,
                IsConnected = true,
                RecordedAt = DateTime.UtcNow.AddMinutes(-4),
                Status = "Normal"
            }
        };

        public IActionResult Index()
        {
            var latestTelemetry = TelemetryData
                .GroupBy(t => t.DeviceId)
                .Select(group => group
                    .OrderByDescending(t => t.RecordedAt)
                    .First())
                .OrderBy(t => t.DeviceId)
                .ToList();

            return View(latestTelemetry);
        }
    }
}
