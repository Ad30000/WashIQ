
namespace Smart_X_system_API.Models
{
    public class DeviceAlert
    {
        public string DeviceId { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public string Severity { get; set; } = "Warning";

        public DateTime RecordedAt { get; set; }

        public bool IsActive { get; set; } = true;
    }
}

