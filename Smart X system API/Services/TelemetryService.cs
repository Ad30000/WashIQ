using Smart_X_system_API.Models;

namespace Smart_X_system_API.Services
{
    public class TelemetryService
    {
        private readonly List<Telemetry> _telemetryData = new();

        private readonly SensorService _sensorService;

        private readonly ILogger<TelemetryService> _logger;

        private readonly TelemetryHistoryTree _historyTree = new();

        public TelemetryService(
    SensorService sensorService,
    ILogger<TelemetryService> logger)
        {
            _sensorService = sensorService;
            _logger = logger;

            SeedTelemetry();
        }

        public List<Telemetry> GetAllTelemetry()
        {
            return _telemetryData
        .OrderByDescending(t => t.RecordedAt)
        .Select(AttachSensorName)
        .ToList();
        }

        public List<Telemetry> GetTelemetryByDevice(
            string deviceId)
        {
            return _telemetryData
        .Where(t => t.DeviceId.Equals(
            deviceId,
            StringComparison.OrdinalIgnoreCase))
        .OrderByDescending(t => t.RecordedAt)
        .Select(AttachSensorName)
        .ToList();
        }

        public Telemetry AddTelemetry(Telemetry telemetry)
        {
            try
            {
                if (telemetry == null)
                {
                    throw new ArgumentNullException(nameof(telemetry));
                }

                if (string.IsNullOrWhiteSpace(telemetry.DeviceId))
                {
                    throw new ArgumentException(
                        "Device ID is required.",
                        nameof(telemetry));
                }

                var sensor = _sensorService
                    .GetSensorByDeviceId(telemetry.DeviceId);

                if (sensor == null)
                {
                    throw new InvalidOperationException(
                        $"Sensor {telemetry.DeviceId} is not registered.");
                }

                telemetry.SensorName = sensor.Name;

                telemetry.Id = _telemetryData.Count == 0
                    ? 1
                    : _telemetryData.Max(t => t.Id) + 1;

                telemetry.RecordedAt = DateTime.UtcNow;
                telemetry.Status = DetermineStatus(telemetry);

                sensor.IsConnected = telemetry.IsConnected;
                sensor.LastSeen = telemetry.RecordedAt;

                _telemetryData.Add(telemetry);

                // Index telemetry in the Binary Search Tree.
                _historyTree.Insert(telemetry);

                return telemetry;
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Failed to process telemetry for device {DeviceId}",
                    telemetry?.DeviceId);

                throw;
            }
        }

        public TelemetryPacket<T> CreateTelemetryPacket<T>(
            string deviceId,
            string metricType,
            T value,
            Func<T, T, T>? aggregator = null)
        {
            return new TelemetryPacket<T>(
                deviceId,
                metricType,
                value,
                aggregator);
        }

        private static string DetermineStatus(
            Telemetry telemetry)
        {
            if (telemetry.Vibration.HasValue &&
                telemetry.Vibration.Value >= 4.0)
            {
                return "Warning";
            }

            return "Normal";
        }

        private void SeedTelemetry()
        {
            _telemetryData.AddRange(new[]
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
            });

            foreach (var telemetry in _telemetryData)
            {
                _historyTree.Insert(telemetry);
            }
        }

        private Telemetry AttachSensorName(Telemetry telemetry)
        {
            var sensor = _sensorService.GetSensorByDeviceId(
                telemetry.DeviceId);

            telemetry.SensorName = sensor?.Name ?? telemetry.DeviceId;

            return telemetry;
        }

        public List<Telemetry> GetTelemetryByDateRange(
          DateTime start,
          DateTime end)
        {
            return _historyTree
                .GetByDateRange(start, end)
                .Select(AttachSensorName)
                .ToList();
        }
    }
}