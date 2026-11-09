using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Smart_X_system_API.Models;
using Smart_X_system_API.Services;

namespace Smart_X_system_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class SensorsController : ControllerBase
    {
        private readonly SensorService _sensorService;
        private readonly ILogger<SensorsController> _logger;

        public SensorsController(
            SensorService sensorService,
            ILogger<SensorsController> logger)
        {
            _sensorService = sensorService;
            _logger = logger;
        }

        // GET: /api/sensors
        [HttpGet]
        public IActionResult GetSensors()
        {
            try
            {
                var sensors = _sensorService.GetAllSensors();

                return Ok(sensors);
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Failed to retrieve sensors.");

                return StatusCode(
                    500,
                    new { message = "An unexpected error occurred while retrieving sensors." });
            }
        }

        // GET: /api/sensors/ESP32-001
        [HttpGet("{deviceId}")]
        public IActionResult GetSensor(string deviceId)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(deviceId))
                {
                    return BadRequest(new
                    {
                        message = "Device ID is required."
                    });
                }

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
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to retrieve sensor {DeviceId}.",
                    deviceId);

                return StatusCode(
                    500,
                    new { message = "An unexpected error occurred while retrieving the sensor." });
            }
        }

        // POST: /api/sensors
        [HttpPost]
        public IActionResult RegisterSensor(Sensor sensor)
        {
            try
            {
                if (sensor == null ||
                    string.IsNullOrWhiteSpace(sensor.DeviceId))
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
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to register sensor {DeviceId}.",
                    sensor?.DeviceId);

                return StatusCode(
                    500,
                    new { message = "An unexpected error occurred while registering the sensor." });
            }
        }
    }
}
