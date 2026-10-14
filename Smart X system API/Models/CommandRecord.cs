
namespace Smart_X_system_API.Models
{
    public class CommandRecord
    {
        public string DeviceId { get; set; } = string.Empty;

        public string Command { get; set; } = string.Empty;

        public string PreviousState { get; set; } = string.Empty;

        public string NewState { get; set; } = string.Empty;

        public DateTime RecordedAt { get; set; }

        public bool IsUndone { get; set; }
    }
}
