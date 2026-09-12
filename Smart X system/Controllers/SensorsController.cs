using Microsoft.AspNetCore.Mvc;
using Smart_X_system.Models;

namespace Smart_X_system.Controllers
{
    public class SensorsController : Controller
    {
        private static readonly List<Sensor> Sensors = new()
        {
            new Sensor
            {
                DeviceId = "ESP32-001",
                MacAddress = "AA:BB:CC:DD:EE:01",
                DeploymentLocation = "Laundry Room 1",
                Category = "Environmental",
                SensorType = "Temperature",
                IsConnected = true,
                LastSeen = DateTime.UtcNow
            },

            new Sensor
            {
                DeviceId = "ESP32-002",
                MacAddress = "AA:BB:CC:DD:EE:02",
                DeploymentLocation = "Laundry Room 1",
                Category = "Environmental",
                SensorType = "Water Level",
                IsConnected = true,
                LastSeen = DateTime.UtcNow
            },

            new Sensor
            {
                DeviceId = "ESP32-003",
                MacAddress = "AA:BB:CC:DD:EE:03",
                DeploymentLocation = "Laundry Room 2",
                Category = "Actuator",
                SensorType = "Vibration",
                IsConnected = true,
                LastSeen = DateTime.UtcNow
            }
        };

        public IActionResult Index()
        {
            return View(Sensors);
        }

        [HttpGet]
        public IActionResult Details(string deviceId)
        {
            if (string.IsNullOrWhiteSpace(deviceId))
            {
                return RedirectToAction(nameof(Index));
            }

            var sensor = Sensors.FirstOrDefault(
                s => s.DeviceId.Equals(deviceId, StringComparison.OrdinalIgnoreCase)
            );

            if (sensor == null)
            {
                return NotFound();
            }

            return View(sensor);
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Register(Sensor sensor)
        {
            if (!ModelState.IsValid)
            {
                return View(sensor);
            }

            sensor.IsConnected = true;
            sensor.LastSeen = DateTime.UtcNow;

            Sensors.Add(sensor);

            TempData["SuccessMessage"] =
                $"Sensor {sensor.DeviceId} was registered successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}