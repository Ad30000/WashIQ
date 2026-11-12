
using Smart_X_system_API.Models;

namespace Smart_X_system_API.Models
{
    public class NetworkGraph
    {

        // Microsoft, (n.d)
        public Dictionary<string, Sensor> Vertices { get; } = new();

        // Microsoft, (n.d)
        public Dictionary<string, List<NetworkEdge>> AdjacencyList { get; } = new();

        // OpenDSA, (n.d) 
        public void AddVertex(Sensor sensor)
        {
            if (sensor == null)
            {
                throw new ArgumentNullException(nameof(sensor));
            }

            if (string.IsNullOrWhiteSpace(sensor.DeviceId))
            {
                throw new ArgumentException("Device ID is required.");
            }

            if (!Vertices.ContainsKey(sensor.DeviceId))
            {
                Vertices.Add(sensor.DeviceId, sensor);
                AdjacencyList.Add(sensor.DeviceId, new List<NetworkEdge>());
            }
        }

        // Fazrin, M.F.M, (2022)
        public void AddEdge(NetworkEdge edge)
        {
            if (edge == null)
            {
                throw new ArgumentNullException(nameof(edge));
            }

            if (!Vertices.ContainsKey(edge.SourceDeviceId) ||
                !Vertices.ContainsKey(edge.DestinationDeviceId))
            {
                throw new InvalidOperationException(
                    "Both devices must exist in the graph before adding an edge.");
            }

            if (edge.PowerCost < 0 ||
                double.IsNaN(edge.PowerCost) ||
                double.IsInfinity(edge.PowerCost))
            {
                throw new ArgumentException(
                    "Power cost must be a finite, non-negative value.");
            }

            if (edge.SourceDeviceId == edge.DestinationDeviceId)
            {
                throw new ArgumentException(
                    "A device cannot have a connection to itself.");
            }

            AdjacencyList[edge.SourceDeviceId].Add(edge);

            // Add the reverse connection because the mesh is undirected.
            AdjacencyList[edge.DestinationDeviceId].Add(
                new NetworkEdge
                {
                    SourceDeviceId = edge.DestinationDeviceId,
                    DestinationDeviceId = edge.SourceDeviceId,
                    PowerCost = edge.PowerCost
                });
        }
    }
}

//Title: Graphs Chapter Introduction
//Author: OpenDSA
//Date: (n.d)
//Version: 1
//Availability: https://opendsa-server.cs.vt.edu/ODSA/Books/pubbook/odsa-all/fall-2019/Public_Instance/html/GraphIntro.html 


//Title: Make HTTP requests with IHttpClientFactory in ASP.NET Core
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-requests?view=aspnetcore-10.0


//Title: Graphs in C#
//Author: Fazrin, M.F.M 
//Date: Dec 10, 2022
//Version: 1
//Availability: https://mfmfazrin.medium.com/directed-undirected-nodes-a4facce605fb