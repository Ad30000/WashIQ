namespace Smart_X_system_API.Models
{
    public class NetworkTopologyResponse
    {
        public List<Sensor> Devices { get; set; } = new();

        public List<NetworkEdge> Connections { get; set; } = new();
    }
}