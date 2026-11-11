namespace Smart_X_system.DTOs.NetworkTopology
{
    public class NetworkEdgeDto
    {
        public string SourceDeviceId { get; set; } = string.Empty;
        public string DestinationDeviceId { get; set; } = string.Empty;
        public double PowerCost { get; set; }
    }
}