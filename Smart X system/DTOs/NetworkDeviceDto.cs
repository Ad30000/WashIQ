namespace Smart_X_system.DTOs.NetworkTopology
{
    public class NetworkDeviceDto
    {
        public string Name { get; set; } = string.Empty;
        public string DeviceId { get; set; } = string.Empty;
        public string MacAddress { get; set; } = string.Empty;
        public string DeploymentLocation { get; set; } = string.Empty;
        public string Category { get; set; } = string.Empty;
        public string SensorType { get; set; } = string.Empty;
        public bool IsConnected { get; set; }
        public DateTime LastSeen { get; set; }
    }
}