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

        public List<string> BreadthFirstSearch(string startDeviceId)
        {
            if (string.IsNullOrWhiteSpace(startDeviceId))
            {
                throw new ArgumentException("A starting device ID is required.");
            }

            if (!_graph.Vertices.ContainsKey(startDeviceId))
            {
                throw new ArgumentException(
                    $"Device '{startDeviceId}' does not exist in the network graph.");
            }

            var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);
            var queue = new Queue<string>();
            var traversalOrder = new List<string>();

            // Start BFS from the selected device.
            visited.Add(startDeviceId);
            queue.Enqueue(startDeviceId);

            while (queue.Count > 0)
            {
                // Retrieve the next device in the queue.
                string currentDevice = queue.Dequeue();

                traversalOrder.Add(currentDevice);

                // Explore all directly connected devices.
                foreach (var edge in _graph.AdjacencyList[currentDevice])
                {
                    string neighbour = edge.DestinationDeviceId;

                    if (visited.Add(neighbour))
                    {
                        queue.Enqueue(neighbour);
                    }
                }
            }

            return traversalOrder;
        }
    }
}