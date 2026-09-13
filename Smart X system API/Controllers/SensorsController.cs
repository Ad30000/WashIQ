using Microsoft.AspNetCore.Mvc;
using Smart_X_system_API.Models;
using Smart_X_system_API.Services;

namespace Smart_X_system_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SensorsController : ControllerBase
    {
        private readonly SensorService _sensorService;

        public SensorsController(SensorService sensorService)
        {
            _sensorService = sensorService;
        }

        // GET: /api/sensors
        [HttpGet]
        public IActionResult GetSensors()
        {
            var sensors = _sensorService.GetAllSensors();

            return Ok(sensors);
        }

        // GET: /api/sensors/ESP32-001
        [HttpGet("{deviceId}")]
        public IActionResult GetSensor(string deviceId)
        {
            var sensor = _sensorService
                .GetSensorByDeviceId(deviceId);

            if (sensor == null)
            {
                return NotFound(new
                {
                    message = $"Sensor {deviceId} was not found."
                });
            }

            return Ok(sensor);
        }

        // POST: /api/sensors
        [HttpPost]
        public IActionResult RegisterSensor(Sensor sensor)
        {
            if (string.IsNullOrWhiteSpace(sensor.DeviceId))
            {
                return BadRequest(new
                {
                    message = "Device ID is required."
                });
            }

            if (_sensorService.SensorExists(sensor.DeviceId))
            {
                return Conflict(new
                {
                    message = $"Sensor {sensor.DeviceId} is already registered."
                });
            }

            var registeredSensor =
                _sensorService.RegisterSensor(sensor);

            return CreatedAtAction(
                nameof(GetSensor),
                new { deviceId = registeredSensor.DeviceId },
                registeredSensor);
        }
    }
}