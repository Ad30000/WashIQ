using Smart_X_system_API.Models;

namespace Smart_X_system_API.Services
{
    public class NetworkGraphService
    {
        private readonly SensorService _sensorService;
        private readonly NetworkGraph _graph = new();

        public NetworkGraphService(SensorService sensorService)
        {
            _sensorService = sensorService;
            BuildNetworkGraph();
        }

        private void BuildNetworkGraph()
        {
            // Add registered sensors as graph vertices.
            foreach (var sensor in _sensorService.GetAllSensors())
            {
                _graph.AddVertex(sensor);
            }

            // Add predefined wireless connections.
            _graph.AddEdge(new NetworkEdge
            {
                SourceDeviceId = "ESP32-001",
                DestinationDeviceId = "ESP32-002",
                PowerCost = 4
            });

            _graph.AddEdge(new NetworkEdge
            {
                SourceDeviceId = "ESP32-002",
                DestinationDeviceId = "ESP32-003",
                PowerCost = 2
            });

            _graph.AddEdge(new NetworkEdge
            {
                SourceDeviceId = "ESP32-001",
                DestinationDeviceId = "ESP32-003",
                PowerCost = 7
            });
        }

        public NetworkGraph GetNetworkGraph()
        {
            return _graph;
        }
    }
}