namespace Smart_X_system.DTOs.NetworkTopology
{
    public class NetworkTopologyResponseDto
    {
        public int TotalDevices { get; set; }
        public int TotalConnections { get; set; }

        public List<NetworkDeviceDto> Devices { get; set; } = new();

        public List<NetworkEdgeDto> Connections { get; set; } = new();
    }
}
