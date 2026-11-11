
namespace Smart_X_system_API.Models
{
    public class NetworkEdge
    {
        public string SourceDeviceId { get; set; } = string.Empty;

        public string DestinationDeviceId { get; set; } = string.Empty;

        public double PowerCost { get; set; }
    }
}
