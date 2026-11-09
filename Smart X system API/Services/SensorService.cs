
using Smart_X_system_API.Models;

namespace Smart_X_system_API.Services
{
    public class SensorService
    {
        private readonly List<Sensor> _sensors = new()
        {
            new Sensor
            {
                Name = "Temperature Sensor 1",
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
                Name = "Water Level Sensor 1",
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
                Name = "Washing Machine Vibration Sensor",
                DeviceId = "ESP32-003",
                MacAddress = "AA:BB:CC:DD:EE:03",
                DeploymentLocation = "Laundry Room 2",
                Category = "Actuator",
                SensorType = "Vibration",
                IsConnected = true,
                LastSeen = DateTime.UtcNow
            }
        };

        public List<Sensor> GetAllSensors()
        {
            return _sensors.ToList();
        }

        public Sensor? GetSensorByDeviceId(string deviceId)
        {
            if (string.IsNullOrWhiteSpace(deviceId))
            {
                throw new ArgumentException(
                    "Device ID cannot be empty.",
                    nameof(deviceId));
            }

            return _sensors.FirstOrDefault(
                sensor => sensor.DeviceId.Equals(
                    deviceId,
                    StringComparison.OrdinalIgnoreCase));
        }

        public bool SensorExists(string deviceId)
        {
            if (string.IsNullOrWhiteSpace(deviceId))
            {
                throw new ArgumentException(
                    "Device ID cannot be empty.",
                    nameof(deviceId));
            }

            return _sensors.Any(
                sensor => sensor.DeviceId.Equals(
                    deviceId,
                    StringComparison.OrdinalIgnoreCase));
        }

        public Sensor RegisterSensor(Sensor sensor)
        {
            if (sensor == null)
            {
                throw new ArgumentNullException(nameof(sensor));
            }

            if (string.IsNullOrWhiteSpace(sensor.DeviceId))
            {
                throw new ArgumentException(
                    "Device ID is required.");
            }

            if (SensorExists(sensor.DeviceId))
            {
                throw new InvalidOperationException(
                    $"Device {sensor.DeviceId} is already registered.");
            }

            sensor.IsConnected = true;
            sensor.LastSeen = DateTime.UtcNow;

            _sensors.Add(sensor);

            return sensor;
        }
    }
}
