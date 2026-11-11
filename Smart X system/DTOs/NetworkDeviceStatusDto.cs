namespace Smart_X_system.DTOs.NetworkTopology
{
    public class NetworkDeviceStatusDto
    {
        public string DeviceId { get; set; } = string.Empty;
        public string SensorName { get; set; } = string.Empty;
        public bool IsConnected { get; set; }
        public bool IsReachableFromGateway { get; set; }
        public string NetworkStatus { get; set; } = string.Empty;
    }
}