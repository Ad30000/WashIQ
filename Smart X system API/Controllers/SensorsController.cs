using Microsoft.AspNetCore.Mvc;
using Smart_X_system_API.Models;

namespace Smart_X_system_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SensorsController : ControllerBase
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

        [HttpGet]
        public IActionResult GetSensors()
        {
            return Ok(Sensors);
        }

        [HttpGet("{deviceId}")]
        public IActionResult GetSensor(string deviceId)
        {
            var sensor = Sensors.FirstOrDefault(
                s => s.DeviceId.Equals(
                    deviceId,
                    StringComparison.OrdinalIgnoreCase));

            if (sensor == null)
            {
                return NotFound(new
                {
                    message = $"Sensor {deviceId} was not found."
                });
            }

            return Ok(sensor);
        }

        [HttpPost]
        public IActionResult RegisterSensor(Sensor sensor)
        {
            if (Sensors.Any(s =>
                s.DeviceId.Equals(
                    sensor.DeviceId,
                    StringComparison.OrdinalIgnoreCase)))
            {
                return Conflict(new
                {
                    message = $"Sensor {sensor.DeviceId} is already registered."
                });
            }

            sensor.IsConnected = true;
            sensor.LastSeen = DateTime.UtcNow;

            Sensors.Add(sensor);

            return CreatedAtAction(
                nameof(GetSensor),
                new { deviceId = sensor.DeviceId },
                sensor);
        }
    }
}