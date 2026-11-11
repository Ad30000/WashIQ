namespace Smart_X_system.DTOs.NetworkTopology
{
    public class NetworkStatusResponseDto
    {
        public string GatewayDevice { get; set; } = string.Empty;
        public int TotalDevices { get; set; }
        public int ConnectedDevices { get; set; }
        public int DisconnectedDevices { get; set; }
        public int UnreachableDevices { get; set; }

        public List<NetworkDeviceStatusDto> Devices { get; set; } = new();
    }
}