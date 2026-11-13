# WashIQ

WashIQ is a smart washing-machine monitoring system developed using ASP.NET Core MVC and ASP.NET Core Web API.

The system provides sensor management, real-time telemetry processing, historical data retrieval, automated insights, and network topology monitoring through an integrated web application.

The system allows users to:

- View registered sensors.
- Register new sensors.
- View sensor details.
- View washing-machine telemetry.
- Upload and download sensor configuration files, deployment photos, and hardware logs.
- Perform context-aware assessments.
- Receive recommendations based on sensor telemetry and user-provided context.
- Process historical telemetry using advanced arrays, lists, and a Binary Search Tree.
- Process different telemetry data types using generics and operator overloading.
- Validate nested device deployment structures using recursion.
- Monitor device connectivity through a network topology visualisation.
- Perform Breadth-First Search (BFS) to identify reachable network devices.
- Calculate a Minimum Spanning Tree (MST) using Prim's algorithm to determine minimum-cost network connections.
- Retrieve historical sensor telemetry using timestamp-based date-range queries.
- View automated insights and device-related alerts.


## System Architecture

WashIQ uses a two-project architecture:

```text
WashIQ
│
├── Smart_X_system
│   └── ASP.NET Core MVC frontend
│
└── Smart_X_system_API
    └── ASP.NET Core Web API backend
```

The MVC application is responsible for:

- User interface and views
- User input
- Navigation
- Calling the backend API
- Displaying API results
- Network topology visualisation
- Historical telemetry search and filtering
- BFS traversal results
- Minimum Spanning Tree results
- Displaying network connectivity and status

The Web API is responsible for:

- Business logic
- Sensor management
- Telemetry processing
- Context assessment
- Recommendation generation
- Attachment management
- Historical telemetry processing
- Generic telemetry processing
- Recursive deployment validation
- Binary Search Tree historical telemetry indexing
- Timestamp-based historical telemetry queries
- Network graph management
- Breadth-First Search traversal
- Prim's Minimum Spanning Tree algorithm
- Device connectivity analysis

The MVC application communicates with the API using HTTP requests.

---

# Requirements

Before running the project, install:

- Visual Studio with ASP.NET Core/.NET development support
- The .NET SDK version specified by the project's `.csproj` files
- A web browser

No separate database is required for the current version because the application currently uses in-memory data for its sensor and telemetry services.

---

# Getting the Project

Clone or download the project repository.

Open the solution in Visual Studio.

The solution should contain the following projects:

```text
Smart_X_system
Smart_X_system_API
```

---

# Restoring Dependencies

## Using Visual Studio

Open the solution in Visual Studio.

Then:

1. Right-click the solution in Solution Explorer.
2. Select **Restore NuGet Packages**.
3. Wait for the restore process to complete.

## Using the Command Line

Open a terminal in the solution directory and run:

```bash
dotnet restore
```

This restores the NuGet dependencies required by the projects.

---

# Compiling the Project

## Using Visual Studio

In Visual Studio:

1. Open the solution.
2. Select **Build** from the top menu.
3. Select **Build Solution**.

Alternatively, use:

```text
Ctrl + Shift + B
```

The solution should compile successfully before running the applications.

## Using the Command Line

From the solution directory:

```bash
dotnet build
```

If the build succeeds, the project is ready to run.

---

# Starting the Backend API

The backend API must be running before the MVC frontend can retrieve data.

The API project is:

```text
Smart_X_system_API
```

The API is configured to run at:

```text
https://localhost:7013/
```

## Using Visual Studio

In Visual Studio:

1. Right-click `Smart_X_system_API`.
2. Select **Set as Startup Project**.
3. Press `F5` or select **Start Debugging**.

The API should start at:

```text
https://localhost:7013/
```

## Swagger

When running in the Development environment, Swagger is available at:

```text
https://localhost:7013/swagger
```

Swagger can be used to test the API endpoints directly.

The OpenAPI document is available at:

```text
https://localhost:7013/openapi/v1.json
```

---

# Starting the MVC Client

The MVC project is:

```text
Smart_X_system
```

The MVC application communicates with the API running at:

```text
https://localhost:7013/
```

## Using Visual Studio

After starting the API:

1. Stop debugging if necessary.
2. Right-click `Smart_X_system`.
3. Select **Set as Startup Project**.
4. Press `F5` or select **Start Debugging**.

Visual Studio will open the MVC application in the configured browser.

Keep the backend API running while using the MVC application.

---

# Recommended Startup Configuration

For normal use, both projects need to run.

The startup order is:

```text
1. Start Smart_X_system_API
             ↓
2. API starts on https://localhost:7013/
             ↓
3. Start Smart_X_system
             ↓
4. Use the WashIQ web interface
```

The MVC application sends HTTP requests to the API.

---

# Main Application Features

## Sensor Management

The Sensors section allows users to:

- View registered sensors.
- View individual sensor details.
- Register new sensors.
- View sensor deployment information.

Example sensor information includes:

```text
Device ID
MAC Address
Deployment Location
Category
Sensor Type
Connection Status
Last Seen
```

---

## Telemetry

The Telemetry section retrieves telemetry from the backend API.

Telemetry includes:

```text
Temperature
Water Level
Vibration
Connection Status
Recorded At
Status
```

Telemetry data is stored and processed by the backend API.

---

## Context-Aware Recommendations

WashIQ includes a Context-Aware Smart Recommendation feature.

The system combines:

1. Sensor telemetry
2. Contextual questions answered by the user

For example, when high vibration is detected, the system can ask whether:

- The washing machine is currently spinning.
- The load is unusually large or uneven.

The backend API evaluates the telemetry and contextual responses and generates an appropriate recommendation.

The MVC frontend only displays the questions and results. The recommendation logic is implemented in the API.

---

## Sensor Attachments

Users can attach files to individual sensor profiles.

Supported file types include:

```text
JPG
JPEG
PNG
PDF
TXT
LOG
CSV
JSON
```

The current maximum upload size is:

```text
10 MB
```

Attachments are uploaded from the MVC frontend to the API using multipart form data.

The API validates and stores the attachment.

---

# Advanced Data Processing

The backend API includes several advanced programming features.

## Generics and Operator Overloading

`TelemetryPacket<T>` is used to process different telemetry value types without boxing and unboxing.

For example:

```text
TelemetryPacket<float>
TelemetryPacket<int>
```

The `+` operator is overloaded to allow telemetry packets to be aggregated directly.

---

## Advanced Arrays and Lists

Historical telemetry can be processed using a jagged array structure before being converted into a `List<Telemetry>`.

The test endpoint is:

```text
GET /api/Telemetry/batch-test/{deviceId}
```

Example:

```text
GET /api/Telemetry/batch-test/ESP32-003
```

---

## Recursive Deployment Validation

The backend includes recursive validation for nested deployment structures.

Deployment structures can contain:

```text
Facility
 └── Zone
      └── Room
           └── Sensor
```

The API recursively validates each node.

The endpoint is:

```text
POST /api/Deployment/validate
```

---

# API Endpoints

The main API endpoints include:

## Sensors

```text
GET  /api/Sensors
GET  /api/Sensors/{deviceId}
POST /api/Sensors
```

## Telemetry

```text
GET  /api/Telemetry
GET  /api/Telemetry/{deviceId}
POST /api/Telemetry
GET  /api/Telemetry/batch-test/{deviceId}
POST /api/Telemetry/packet-test
```

## Context Recommendations

```text
GET  /api/Context/{deviceId}
POST /api/Context/assess
```

## Attachments

```text
POST /api/Attachments/{deviceId}
GET  /api/Attachments/{deviceId}
GET  /api/Attachments/{deviceId}/{id}/download
```

## Deployment Validation

```text
POST /api/Deployment/validate
```
Swagger provides an interactive interface for testing these endpoints.

---

# Example Test Device

The API contains sample sensor data for testing.

Example devices include:

```text
ESP32-001
ESP32-002
ESP32-003
```

`ESP32-003` contains a sample high-vibration telemetry reading and can be used to test the Context-Aware Smart Recommendation feature.

---

# Running the Application from the Command Line

The API can be started from the solution directory using:

```bash
dotnet run --project Smart_X_system_API
```

Once the API is running, start the MVC application from another terminal:

```bash
dotnet run --project Smart_X_system
```

Use the URL displayed by ASP.NET Core when the MVC project starts.

The API should remain running while the MVC client is being used.

---

# Troubleshooting

## MVC cannot retrieve data from the API

Check that the API is running.

The MVC application is configured to communicate with:

```text
https://localhost:7013/
```

Open the API Swagger page to confirm that the backend is running:

```text
https://localhost:7013/swagger
```

---

## HTTPS certificate warning

If ASP.NET Core HTTPS is being used for the first time on the development machine, the development certificate may need to be trusted.

Run:

```bash
dotnet dev-certs https --trust
```

Then restart the applications.

---

## Build errors

Try restoring the dependencies again:

```bash
dotnet restore
```

Then rebuild:

```bash
dotnet build
```

If using Visual Studio, also try:

```text
Build → Clean Solution
Build → Rebuild Solution
```

---

## No telemetry is displayed

Confirm that:

1. `Smart_X_system_API` is running.
2. The API is running on `https://localhost:7013/`.
3. The API contains the seeded telemetry data.
4. The MVC application is running after the API has started.

Swagger can be used to verify that telemetry is available.

---

# Important Notes

The current version uses in-memory services for sensor, telemetry, and attachment metadata.

This means that some application data is reset when the API is restarted.

Uploaded physical attachment files may remain in the API's upload directory even though their in-memory metadata is reset.

A database can be introduced in a future version for persistent storage.

---

# Project Structure

A simplified structure of the solution is:

```text
# Project Structure

A simplified structure of the solution is:

WashIQ
│
├── Smart_X_system
│   │
│   ├── Controllers
│   │   ├── ContextController.cs
│   │   ├── SensorsController.cs
│   │   ├── TelemetryController.cs
│   │   └── NetworkTopologyController.cs
│   │
│   ├── Models
│   │   ├── Sensor.cs
│   │   ├── Telemetry.cs
│   │   ├── TelemetryHistoryDto.cs
│   │   ├── NetworkDeviceStatusDto.cs
│   │   ├── NetworkTopologyDto.cs
│   │   ├── ContextAssessmentViewModel.cs
│   │   └── RecommendationResponse.cs
│   │
│   ├── Services
│   │   ├── SensorApiService.cs
│   │   ├── TelemetryApiService.cs
│   │   ├── ContextApiService.cs
│   │   ├── AttachmentApiService.cs
│   │   └── NetworkGraphApiService.cs
│   │
│   └── Views
│       ├── Context
│       ├── Sensors
│       ├── Telemetry
│       ├── NetworkTopology
│       └── Shared
│
└── Smart_X_system_API
    │
    ├── Controllers
    │   ├── ContextController.cs
    │   ├── SensorsController.cs
    │   ├── TelemetryController.cs
    │   ├── AttachmentsController.cs
    │   ├── DeploymentController.cs
    │   └── NetworkGraphController.cs
    │
    ├── Models
    │   ├── Sensor.cs
    │   ├── Telemetry.cs
    │   ├── TelemetryPacket<T>.cs
    │   ├── ContextAssessment.cs
    │   ├── RecommendationResponse.cs
    │   ├── SensorAttachment.cs
    │   ├── DeploymentNode.cs
    │   ├── NetworkGraph.cs
    │   ├── NetworkEdge.cs
    │   ├── NetworkDeviceStatus.cs
    │   └── NetworkTopologyResponse.cs
    │
    └── Services
        ├── SensorService.cs
        ├── TelemetryService.cs
        ├── TelemetryHistoryTree.cs
        ├── NetworkGraphService.cs
        ├── RecommendationService.cs
        ├── AttachmentService.cs
        ├── TelemetryBatchService.cs
        └── DeploymentValidationService.cs
```

---

# Quick Start

For the quickest way to run WashIQ:

```text
1. Open the solution in Visual Studio.

2. Restore NuGet packages.

3. Build the solution.

4. Start Smart_X_system_API.

5. Confirm Swagger opens at:
   https://localhost:7013/swagger

6. Start Smart_X_system.

7. Open the MVC application in the browser.

8. Use the WashIQ interface.
```

---

# Demo Video

https://youtu.be/J_4Hgj6qd5o

---

# Technology Stack

- C#
- ASP.NET Core MVC
- ASP.NET Core Web API
- .NET
- HTML/CSS
- Razor Views
- HTTP/JSON
- Swagger / OpenAPI
- Multipart file upload

---

# Architecture Principle

WashIQ follows a separation between the frontend and backend.

```text
MVC Frontend
     │
     │ HTTP Requests
     ▼
ASP.NET Core Web API
     │
     ▼
Business Logic and Data Processing
```

The MVC project is responsible for presentation and communication with the API, while business rules and processing are implemented in the backend API.



## Part 3: Historical Telemetry and Network Topology

Part 3 extends WashIQ by introducing advanced data structures and graph algorithms to improve historical telemetry retrieval and network connectivity analysis.

### 1. Historical Telemetry Management Using a Binary Search Tree

WashIQ uses a Binary Search Tree (BST) to organise historical sensor telemetry according to its recorded timestamp.

Each BST node contains:
- A timestamp used as the node's key.
- A list of telemetry records associated with that timestamp.
- A left child containing earlier timestamps.
- A right child containing later timestamps.

When telemetry is received, it is inserted into the BST according to its timestamp. Records with identical timestamps are stored together in the same node.

The system uses an iterative in-order traversal to retrieve telemetry within a specified date range. This returns matching records chronologically while avoiding unnecessary traversal of nodes outside the requested range.

**Key functionality:**
- Timestamp-based telemetry insertion.
- Historical telemetry organisation.
- Date-range searching.
- Chronological result ordering.
- Support for multiple records sharing a timestamp.

**API endpoint:**

`GET /api/telemetry/history/range?start={DateTime}&end={DateTime}`

The endpoint returns historical telemetry records between the supplied start and end timestamps.

### 2. IoT Network Topology Using a Graph

WashIQ models its IoT sensor network as an undirected graph.

- **Vertices:** Represent individual ESP32 sensor devices.
- **Edges:** Represent wireless connections between devices.
- **Edge weights:** Represent illustrative power-cost values associated with network connections.

The graph is implemented using a dictionary and adjacency lists, allowing devices and their connections to be managed efficiently.

The network topology visualisation displays the devices and their connections, together with connectivity information and calculated routing results.

### 3. Breadth-First Search (BFS)

Breadth-First Search is implemented to traverse the network and identify devices reachable from a specified starting device or gateway.

The algorithm uses a queue to explore neighbouring devices level by level.

**Key functionality:**
- Identifies reachable network devices.
- Displays the traversal order.
- Helps assess network connectivity.
- Supports identification of devices that cannot be reached from the selected starting point.

**API endpoint:**

`GET /api/NetworkGraph/bfs?startDeviceId={deviceId}`

### 4. Minimum Spanning Tree Using Prim's Algorithm

Prim's algorithm calculates a Minimum Spanning Tree (MST) for the connected component containing the selected starting device.

The implementation uses a priority queue to select the lowest-cost available connection while expanding the tree.

The resulting MST connects the reachable devices without unnecessary cycles while minimising the total edge weight.

**Key functionality:**
- Calculates minimum-cost network connections.
- Uses a priority queue to select edges.
- Avoids cycles in the resulting spanning tree.
- Displays the selected connections and total cost.

**API endpoint:**

`GET /api/NetworkGraph/mst?startDeviceId={deviceId}`

**Note:** The network edge weights are simulated power-cost values used to demonstrate weighted graph processing. They are not measurements of actual electrical power consumption.

### 5. Network Connectivity Status

WashIQ also evaluates device connectivity from a specified gateway. It combines graph reachability with each sensor's connection status to determine the overall network condition.

**API endpoint:**

`GET /api/NetworkGraph/status?gatewayDeviceId={deviceId}`

### 6. Network Topology Endpoints

The following endpoint retrieves the network graph and its device connections:

`GET /api/NetworkGraph/topology`


### Part 3: Historical Telemetry and Network Graph

| Method | Endpoint | Description |
|---|---|---|
| GET | `/api/telemetry/history/range?start={DateTime}&end={DateTime}` | Retrieves historical telemetry within a specified timestamp range. |
| GET | `/api/NetworkGraph/topology` | Retrieves the network topology, including devices and their connections. |
| GET | `/api/NetworkGraph/bfs?startDeviceId={deviceId}` | Performs Breadth-First Search from a selected device. |
| GET | `/api/NetworkGraph/mst?startDeviceId={deviceId}` | Calculates the Minimum Spanning Tree using Prim's algorithm. |
| GET | `/api/NetworkGraph/status?gatewayDeviceId={deviceId}` | Retrieves network connectivity information from a selected gateway. |

Swagger provides an interactive interface for testing these endpoints.


## Part 3: Testing and Verification

The Part 3 functionality was tested using Swagger and the WashIQ MVC application.

### 1. Historical Telemetry BST Testing

The following scenarios were tested:

| Test | Expected Result | Outcome |
|---|---|---|
| Retrieve seeded telemetry for ESP32-001 | Historical record is returned. | Passed |
| Retrieve seeded telemetry for ESP32-002 | Historical record is returned. | Passed |
| Retrieve seeded telemetry for ESP32-003 | Historical record is returned. | Passed |
| Retrieve records within a date range | Matching records are returned chronologically. | Passed |
| Search for a range with no matching records | An appropriate no-records message is displayed. | Passed |
| Supply an invalid date range | An error is returned when the start date is after the end date. | Passed |
| Insert new telemetry records | Records are created and included in subsequent history searches. | Passed |

### 2. Breadth-First Search Testing

BFS was tested using different starting devices.

- Starting at ESP32-001 returned ESP32-001, ESP32-002 and ESP32-003.
- Starting at ESP32-002 returned ESP32-002, ESP32-001 and ESP32-003.
- Supplying an unknown device ID returned an informative error response.

### 3. Minimum Spanning Tree Testing

Prim's algorithm was tested using different starting devices.

The resulting minimum spanning tree contained:

| Connection | Power Cost |
|---|---:|
| ESP32-001 to ESP32-002 | 4 |
| ESP32-002 to ESP32-003 | 2 |
| **Total** | **6** |

The algorithm returned the same minimum total cost when starting from ESP32-001 and ESP32-002.

An invalid starting device was also tested and returned an informative error response.

### 4. Network Connectivity Testing

The network connectivity functionality was tested by temporarily marking ESP32-003 as disconnected.

The application correctly reflected the change:
- The disconnected device was displayed with a disconnected status.
- The network showed 2 out of 3 connected devices.
- The overall network status changed to Attention Required.

The device was subsequently restored to its connected state.

### 5. MVC Integration and Regression Testing

The following functionality was checked after integrating Part 3:

- Dashboard loading and navigation.
- Sensor management.
- Command Stream functionality.
- Network Topology visualisation.
- Network connectivity status.
- BFS traversal results.
- MST results.
- Historical telemetry search and results.

The solution was rebuilt successfully, and the browser console was checked for errors.



## Part 3: Architectural Analysis

WashIQ uses a two-layer architecture consisting of an ASP.NET Core MVC frontend and an ASP.NET Core Web API backend.

The MVC layer handles presentation, user interaction and HTTP communication. The API layer manages business logic, telemetry processing and network algorithms.

Part 3 extends the backend with two main data structures:

- **Binary Search Tree:** Organises historical telemetry using timestamps.
- **Undirected Weighted Graph:** Represents ESP32 devices and their wireless connections.

This separation allows data processing to remain in the backend while the MVC application focuses on displaying results.


### BST: Implementation

Each BST node stores a timestamp, a list of telemetry records and references to its left and right children.

The tree compares timestamps when inserting records. Earlier timestamps are placed to the left, later timestamps to the right, and identical timestamps are stored in the same node.

Example from `TelemetryHistoryTree.cs`:

```csharp
if (telemetry.RecordedAt < current.Timestamp)
{
    current = current.Left;
}
else if (telemetry.RecordedAt > current.Timestamp)
{
    current = current.Right;
}
else
{
    current.TelemetryRecords.Add(telemetry);
    return;
}
```

### BST: Performance Analysis

Let n represent the number of unique timestamp nodes and h represent the tree height.

| Operation | Average Case | Worst Case |
|---|---:|---:|
| Insertion | O(log n) | O(n) |
| Date-range search | O(h + k) | O(n) |

Here, k represents the number of matching telemetry records.

A reasonably balanced tree provides faster insertion and searching. However, because this implementation is not self-balancing, inserting timestamps in an ordered sequence can produce a skewed tree.

The iterative date-range search uses a stack and prunes branches outside the requested timestamp range. This avoids unnecessary traversal where the tree structure allows it.

The implementation improves historical data organisation, although worst-case performance remains O(n).

### Graph: Implementation

The network is represented using an undirected weighted graph.

- **Vertices:** Represent ESP32 sensor devices.
- **Edges:** Represent wireless connections.
- **Edge weights:** Represent simulated power-cost values.

The graph uses two dictionaries:

```csharp
public Dictionary<string, Sensor> Vertices { get; } = new();

public Dictionary<string, List<NetworkEdge>> AdjacencyList { get; } = new();
```

The adjacency list stores the connections belonging to each device. Each undirected connection is stored in both directions.

This representation supports efficient device lookup and is suitable for networks where devices have relatively few connections.




### BFS: Implementation and Performance

Breadth-First Search identifies devices reachable from a selected starting device.

The implementation uses:

- `Queue<string>` to process devices in traversal order.
- `HashSet<string>` to track visited devices.
- `List<string>` to store the traversal result.

Example from `NetworkGraphService.cs`:

```csharp
visited.Add(startDeviceId);
queue.Enqueue(startDeviceId);

while (queue.Count > 0)
{
    string currentDevice = queue.Dequeue();

    traversalOrder.Add(currentDevice);

    foreach (var edge in _graph.AdjacencyList[currentDevice])
    {
        string neighbour = edge.DestinationDeviceId;

        if (visited.Add(neighbour))
        {
            queue.Enqueue(neighbour);
        }
    }
}
```

**Time complexity:** O(V + E)

**Space complexity:** O(V)

Where V represents vertices and E represents edges.

BFS scales linearly with the number of vertices and edges in the reachable network.



### Prim's Algorithm: Implementation and Performance

Prim's algorithm calculates a Minimum Spanning Tree for the connected component containing the selected starting device.

The implementation uses a `PriorityQueue<NetworkEdge, double>` to prioritise connections with the lowest power-cost weight.

Example from `NetworkGraphService.cs`:

```csharp
var priorityQueue = new PriorityQueue<NetworkEdge, double>();

foreach (var edge in _graph.AdjacencyList[startDeviceId])
{
    priorityQueue.Enqueue(edge, edge.PowerCost);
}

while (priorityQueue.Count > 0)
{
    var currentEdge = priorityQueue.Dequeue();

    string destination = currentEdge.DestinationDeviceId;

    if (visited.Contains(destination))
        continue;

    minimumSpanningTree.Add(currentEdge);
    visited.Add(destination);
}
```

**Time complexity:** O((V + E) log E)

**Space complexity:** O(V + E)

The algorithm selects minimum-cost connections while avoiding cycles. The resulting tree connects all reachable vertices in the selected component with minimum total edge weight.



### Performance Scaling Summary

| Data Structure / Algorithm | Main Purpose | Time Complexity |
|---|---|---|
| BST insertion | Organise historical telemetry | Average O(log n), worst O(n) |
| BST date-range search | Retrieve historical records | O(h + k) favourable case, O(n) worst case |
| Dictionary lookup | Locate network devices | Average O(1) |
| Breadth-First Search | Identify reachable devices | O(V + E) |
| Prim's algorithm | Calculate minimum-cost connections | O((V + E) log E) |

The BST provides timestamp-based organisation, while the graph algorithms analyse network connectivity and connection costs.

As the number of telemetry records and network devices increases, these structures provide an organised approach to processing data. Actual performance depends on tree balance, network density and the number of records or connections being processed.


# Demo Video Final Part 3

https://youtu.be/uLa00qFvoLw



