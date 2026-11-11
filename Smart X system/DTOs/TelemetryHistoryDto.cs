
namespace Smart_X_system.DTOs.NetworkTopology
{
    public class TelemetryHistoryDto
    {
        public int Id { get; set; }

        public string SensorName { get; set; } = string.Empty;

        public string DeviceId { get; set; } = string.Empty;

        public double? Temperature { get; set; }

        public double? WaterLevel { get; set; }

        public double? Vibration { get; set; }

        public bool IsConnected { get; set; }

        public DateTime RecordedAt { get; set; }

        public string Status { get; set; } = "Normal";
    }
}
