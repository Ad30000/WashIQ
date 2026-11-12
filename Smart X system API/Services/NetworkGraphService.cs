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

        // OpenDSA, (n.d)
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

        // Ray.Subarta, (2025)
        public List<NetworkEdge> PrimMinimumSpanningTree(string startDeviceId)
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

            var minimumSpanningTree = new List<NetworkEdge>();
            var visited = new HashSet<string>(StringComparer.OrdinalIgnoreCase);

            // Microsoft,(n.d)
            var priorityQueue = new PriorityQueue<NetworkEdge, double>();

            // Start from the selected device.
            visited.Add(startDeviceId);

            // Add its available connections to the priority queue.
            foreach (var edge in _graph.AdjacencyList[startDeviceId])
            {
                priorityQueue.Enqueue(edge, edge.PowerCost);
            }

            while (priorityQueue.Count > 0)
            {
                // Select the connection with the lowest power cost.
                var currentEdge = priorityQueue.Dequeue();

                string destination = currentEdge.DestinationDeviceId;

                // Skip devices that have already been visited.
                if (visited.Contains(destination))
                {
                    continue;
                }

                // Include the selected connection in the MST.
                minimumSpanningTree.Add(currentEdge);
                visited.Add(destination);

                // Add connections from the newly visited device.
                foreach (var edge in _graph.AdjacencyList[destination])
                {
                    if (!visited.Contains(edge.DestinationDeviceId))
                    {
                        priorityQueue.Enqueue(edge, edge.PowerCost);
                    }
                }
            }

            return minimumSpanningTree;
        }

        public List<NetworkDeviceStatus> GetNetworkStatus(
        string gatewayDeviceId)
        {
            if (string.IsNullOrWhiteSpace(gatewayDeviceId))
            {
                throw new ArgumentException(
                    "A gateway device ID is required.");
            }

            if (!_graph.Vertices.ContainsKey(gatewayDeviceId))
            {
                throw new ArgumentException(
                    $"Device '{gatewayDeviceId}' does not exist in the network graph.");
            }

            // Find all devices reachable from the selected gateway.
            var reachableDevices = new HashSet<string>(
                BreadthFirstSearch(gatewayDeviceId),
                StringComparer.OrdinalIgnoreCase);

            var networkStatus = new List<NetworkDeviceStatus>();

            foreach (var sensor in _graph.Vertices.Values)
            {
                bool isReachable = reachableDevices.Contains(sensor.DeviceId);

                string status;

                if (!sensor.IsConnected)
                {
                    status = "Disconnected";
                }
                else if (!isReachable)
                {
                    status = "Unreachable from gateway";
                }
                else
                {
                    status = "Connected";
                }

                networkStatus.Add(new NetworkDeviceStatus
                {
                    DeviceId = sensor.DeviceId,
                    SensorName = sensor.Name,
                    IsConnected = sensor.IsConnected,
                    IsReachableFromGateway = isReachable,
                    NetworkStatus = status
                });
            }

            return networkStatus;
        }

        public NetworkTopologyResponse GetNetworkTopology()
        {
            // Retrieve all devices in the graph.
            var devices = _graph.Vertices.Values.ToList();

            // Retrieve each undirected physical connection only once.
            var connections = _graph.AdjacencyList.Values
                .SelectMany(edges => edges)
                .Where(edge => string.Compare(
                    edge.SourceDeviceId,
                    edge.DestinationDeviceId,
                    StringComparison.Ordinal) < 0)
                .ToList();

            return new NetworkTopologyResponse
            {
                Devices = devices,
                Connections = connections
            };
        }

    }
}

//Title: Graph Traversals
//Author: OpenDSA
//Date: (n.d)
//Version: 1
//Availability: https://opendsa.cs.vt.edu/ODSA/Books/pubbook/odsa-all-0013bb43-a12f-4ab3-9b86-73b317f1e37e/fall-2024/Public_OpenDSA_F24/html/GraphTraversal.html 


// Ray.Subarta, (2025)
//Title: Optimizing Networks with Minimum Spanning Tree in C#
//Author: Ray, Subarta
//Date: 2025
//Version: 1
//Availability: https://www.c-sharpcorner.com/article/optimizing-networks-with-minimum-spanning-tree-in-c-sharp?srsltid=AYCX9vLivLP-L06bjCOsQ5hnTrDXiNh38fMT3nfS2g1Bx3Pmy8H8jo_x 


//Title: PriorityQueue<TElement,TPriority> Class
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.priorityqueue-2?view=net-10.0 