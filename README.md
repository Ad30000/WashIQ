# WashIQ

WashIQ is a smart washing-machine monitoring system developed using ASP.NET Core MVC and ASP.NET Core Web API.

The system allows users to:

- View registered sensors.
- Register new sensors.
- View sensor details.
- View washing-machine telemetry.
- Upload and download sensor configuration files, deployment photos, and hardware logs.
- Perform context-aware assessments.
- Receive recommendations based on sensor telemetry and user-provided context.
- Process historical telemetry using advanced arrays and lists.
- Process different telemetry data types using generics and operator overloading.
- Validate nested device deployment structures using recursion.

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
WashIQ
│
├── Smart_X_system
│   │
│   ├── Controllers
│   │   ├── ContextController.cs
│   │   ├── SensorsController.cs
│   │   └── TelemetryController.cs
│   │
│   ├── Models
│   │   ├── Sensor.cs
│   │   ├── Telemetry.cs
│   │   ├── ContextAssessmentViewModel.cs
│   │   └── RecommendationResponse.cs
│   │
│   ├── Services
│   │   ├── SensorApiService.cs
│   │   ├── TelemetryApiService.cs
│   │   ├── ContextApiService.cs
│   │   └── AttachmentApiService.cs
│   │
│   └── Views
│       ├── Context
│       │   ├── Assess.cshtml
│       │   └── Results.cshtml
│       │
│       ├── Sensors
│       │   ├── Index.cshtml
│       │   ├── Details.cshtml
│       │   └── Create.cshtml
│       │
│       ├── Telemetry
│       │   └── Index.cshtml
│       │
│       └── Shared
│           ├── _Layout.cshtml
│           ├── _ValidationScriptsPartial.cshtml
│           └── _ViewImports.cshtml
│
└── Smart_X_system_API
    │
    ├── Controllers
    │   ├── ContextController.cs
    │   ├── SensorsController.cs
    │   ├── TelemetryController.cs
    │   ├── AttachmentsController.cs
    │   └── DeploymentController.cs
    │
    ├── Models
    │   ├── Sensor.cs
    │   ├── Telemetry.cs
    │   ├── TelemetryPacket<T>.cs
    │   ├── ContextAssessment.cs
    │   ├── RecommendationResponse.cs
    │   ├── SensorAttachment.cs
    │   └── DeploymentNode.cs
    │
    └── Services
        ├── SensorService.cs
        ├── TelemetryService.cs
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


# Part 2: Real-Time Command Stream and Predictive Action Engine

This section documents the Part 2 functionality added to the existing system. The Part 1 documentation above remains unchanged.

## 1. Real-Time Command Stream

The Real-Time Command Stream processes device telemetry, records commands issued to devices, tracks device state changes, and maintains alert and telemetry history. It provides a central place to review recent activity and identify devices that may require attention.

### 1.1 Data Structures Used

| Data structure | Purpose |
|---|---|
| `Queue<Telemetry>` | Holds telemetry records for first-in, first-out (FIFO) processing. |
| `PriorityQueue<DeviceAlert, int>` | Prioritises alerts so alerts with smaller priority values are processed first. |
| `Stack<CommandRecord>` | Supports undo operations by keeping command records in last-in, first-out (LIFO) order. |
| `Dictionary<string, Sensor>` | Looks up registered sensor devices by device ID. |
| `Dictionary<string, string>` | Tracks the current simulated state of each device. |
| `SortedDictionary<DateTime, List<Telemetry>>` | Stores telemetry grouped by timestamp in sorted key order. |
| `HashSet<string>` | Tracks active alert keys to help prevent duplicate active alerts. |
| `List<DeviceAlert>` | Maintains alert history. |
| `List<CommandRecord>` | Maintains command history for review and insight generation. |

### 1.2 Sending a Device Command

Commands can be submitted through:

`POST /api/CommandStream/commands`

Example request:

```json
{
  "deviceId": "ESP32-003",
  "command": "StartPump"
}
```

`deviceId` and `command` are required. The service records the command and the resulting state information, including the timestamp and whether the command has been undone. The exact state transition depends on the command handling implemented by the API.

### 1.3 Undoing Commands

The command history and stack-based undo mechanism support reversing an eligible command. Command records include an `IsUndone` property so the system can distinguish commands that have been undone from commands that remain active in the history.

Undone commands are excluded from the rapid repeated-command insight rule. The general repeated-command pattern rule uses command history as recorded, so an undone record can still appear in that historical count.

Undo the most recent eligible command using:

`POST /api/CommandStream/commands/undo`

This endpoint does not require a request body.

### 1.4 Telemetry and Alerts

Telemetry can be processed individually or in batches. Records are placed into the FIFO queue and added to timestamp-ordered history. The service evaluates processed telemetry for alert conditions and processes pending alerts using the priority queue.

The alert history can include conditions such as disconnected devices and abnormal vibration. The active-alert key collection helps avoid creating duplicate active alerts for the same condition. Alert history remains available for reviewing previous events.

### 1.5 Search and Filtering

The Command Stream page includes search and filtering controls to narrow the displayed history and find relevant records. These controls are provided by the MVC interface; use the dashboard to search and filter records by the fields exposed there.

## 2. Predictive Action and Recommendation Engine

The Automated Insights feature examines available alert, telemetry, and command-history data to identify patterns that may require attention. Each insight can include a title, severity, message, device ID, recommended action, and reason.

The API endpoint is:

`GET /api/CommandStream/insights`

### 2.1 Insight Rules

| Condition | Insight severity | Purpose |
|---|---|---|
| A device has an active critical alert | Critical | Highlights a device that may be unavailable and recommends checking its power and network connection. |
| Recent telemetry contains at least two connected-device readings with vibration values of `4.0` or higher, within the most recent 100 telemetry records | Warning | Draws attention to potentially abnormal vibration readings. |
| The same command has been recorded at least three times for the same device | Info | Highlights a repeated command pattern and recommends reviewing whether the commands were intentional. |
| At least three matching, non-undone commands for the same device occur within a 60-second window | Warning | Highlights a rapid repeated-command pattern that may need investigation. |

These are rule-based insights calculated from the records available to the application; they are not produced by a trained machine-learning model. The rapid repeated-command rule excludes undone commands. The general repeated-command rule counts matching command-history records regardless of undo status.

### 2.2 Example Insight

An example of a repeated-command insight is:

```json
{
  "title": "Repeated command pattern",
  "severity": "Info",
  "message": "Command StartPump has been issued 3 times to this device.",
  "deviceId": "ESP32-003",
  "recommendedAction": "Review the device state and command history to confirm that repeated commands are intentional.",
  "reason": "Historical command records contain at least three instances of the same command for this device."
}
```

The API response may include additional fields, such as an identifier or timestamp, depending on the model returned by the running application.

### 2.3 Viewing Insights in the MVC Dashboard

The MVC application retrieves insights through `CommandStreamApiService.GetAutomatedInsightsAsync()`. The MVC controller loads the results into the Command Stream view model, and the Command Stream page displays them in the Automated Insights section.

This separates the API's insight-generation logic from the MVC page that presents the results.

## 3. Testing Part 2 Functionality

Run the API and MVC applications before testing the full dashboard. Swagger is available at `https://localhost:7013/swagger` when the API is running in the Development environment.

### Test 1: Submit a command

1. Open Swagger.
2. Find `POST /api/CommandStream/commands`.
3. Submit a command such as the `ESP32-003` / `StartPump` example above.
4. Confirm that the API accepts the request and returns the recorded command.

### Test 2: Generate a repeated-command insight

1. Submit the same command for the same device at least three times.
2. Call `GET /api/CommandStream/insights`.
3. Confirm that a repeated-command Info insight is returned when the threshold is met.

### Test 3: Generate a rapid repeated-command insight

1. Submit at least three matching commands for the same device within 60 seconds.
2. Call `GET /api/CommandStream/insights`.
3. Confirm that a rapid repeated-command Warning insight is returned when the threshold is met and the matching commands have not been undone.

### Test 4: Verify undo behaviour

1. Create a repeated-command sequence.
2. Undo an eligible command using `POST /api/CommandStream/commands/undo`.
3. Call `GET /api/CommandStream/insights`.
4. Confirm that an undone command is not counted towards the rapid repeated-command Warning rule. Note that the general repeated-command Info rule uses the recorded command history and may still count the undone record.

### Test 5: Verify telemetry batch processing

1. Open Swagger and find `POST /api/Telemetry/command-stream-batch`.
2. Use the request schema displayed by Swagger to submit a batch of telemetry records.
3. Confirm that the response reports the processed records.
4. Call `GET /api/CommandStream/history` to inspect the stored history and verify that the newest records appear first.

### Test 6: Verify alerts and device state

1. Submit telemetry for a registered device using the telemetry endpoint or batch endpoint.
2. Use a payload that meets an alert condition represented by the service, such as a disconnected device or repeated high vibration.
3. Call `GET /api/CommandStream/alerts` and `GET /api/CommandStream/states`.
4. Confirm that the relevant alert or state is represented in the response. Exact results depend on the payload and the current in-memory state.

### Test 7: Verify the MVC dashboard

1. Run the API and MVC applications.
2. Open the MVC site at `https://localhost:7280/` (or the URL shown in the MVC terminal).
3. Navigate to the Real-Time Command Stream page.
4. Confirm that the command stream, history, filters, and Automated Insights section load.
5. Compare the displayed insights with the API response from `GET /api/CommandStream/insights`.

## 4. Part 2 API Endpoints

The controller route is `api/CommandStream`, so the endpoints below are relative to the API base URL.

| Method | Endpoint | Description |
|---|---|---|
| `GET` | `/api/CommandStream/devices` | Returns registered devices. |
| `GET` | `/api/CommandStream/states` | Returns the current simulated state of devices. |
| `GET` | `/api/CommandStream/history` | Returns telemetry history in newest-first order. |
| `GET` | `/api/CommandStream/alerts` | Returns alert history, ordered by severity and recency. |
| `GET` | `/api/CommandStream/commands` | Returns command history, newest first. |
| `GET` | `/api/CommandStream/insights` | Returns automated insights generated from available system data. |
| `POST` | `/api/CommandStream/commands` | Submits and records a device command. |
| `POST` | `/api/CommandStream/commands/undo` | Attempts to undo the most recent eligible command. |
| `POST` | `/api/Telemetry/command-stream-batch` | Submits a telemetry batch to the command-stream processing service. |

Other Part 1 telemetry, sensor, attachment, context assessment, and deployment-validation endpoints are listed in the earlier API Endpoints section. Use Swagger to confirm the live request schemas and response formats.

## 5. Running and Verifying the Complete Application

The solution contains two .NET 10 projects:

- `Smart X system API` — ASP.NET Core Web API backend.
- `Smart X system` — ASP.NET Core MVC frontend.

### 5.1 Prerequisites

Install:

- .NET 10 SDK.
- Visual Studio with ASP.NET and web development support, or a terminal.
- A modern web browser.

The current application uses in-memory services for its sensor, telemetry, command-stream, alert, and insight data. A separate database is not required for the current setup. Data held in memory can reset when the API restarts.

### 5.2 Restore and build

From the repository root (the directory containing the `Smart X system` folder), restore and build each project:

```bash
dotnet restore "Smart X system/Smart X system API/Smart X system API.csproj"
dotnet restore "Smart X system/Smart X system/Smart X system.csproj"

dotnet build "Smart X system/Smart X system API/Smart X system API.csproj"
dotnet build "Smart X system/Smart X system/Smart X system.csproj"
```

Alternatively, open the solution in Visual Studio, restore NuGet packages, and select **Build Solution**.

### 5.3 Start the API

In a terminal at the repository root, run:

```bash
dotnet run --project "Smart X system/Smart X system API/Smart X system API.csproj" --launch-profile https
```

The API launch profile is configured for:

- HTTPS: `https://localhost:7013`
- HTTP: `http://localhost:5093`
- Swagger: `https://localhost:7013/swagger`
- OpenAPI document: `https://localhost:7013/openapi/v1.json`

Keep this terminal running.

### 5.4 Start the MVC frontend

Open a second terminal at the repository root and run:

```bash
dotnet run --project "Smart X system/Smart X system.csproj" --launch-profile https
```

The MVC launch profile is configured for:

- HTTPS: `https://localhost:7280`
- HTTP: `http://localhost:5283`

Open the URL printed in the terminal. Keep both projects running while using the application.

### 5.5 HTTPS development certificate

If the browser reports a local HTTPS certificate problem, run:

```bash
dotnet dev-certs https --trust
```

Restart the applications and try again. Certificate-trust commands may require confirmation from the operating system.

## 6. Project Structure

The following is a simplified overview of the two-project architecture. Names and individual files may change as the project develops.

```text
Smart X system/
├── README.md
├── Smart X system/
│   ├── Controllers/
│   │   ├── HomeController.cs
│   │   ├── SensorsController.cs
│   │   ├── TelemetryController.cs
│   │   └── CommandStreamController.cs
│   ├── Models/
│   ├── Services/
│   ├── Views/
│   │   ├── Home/
│   │   ├── Sensors/
│   │   ├── Telemetry/
│   │   ├── CommandStream/
│   │   └── Shared/
│   ├── wwwroot/
│   └── Properties/launchSettings.json
└── Smart X system API/
    ├── Controllers/
    │   ├── SensorsController.cs
    │   ├── TelemetryController.cs
    │   ├── CommandStreamController.cs
    │   ├── AttachmentsController.cs
    │   ├── ContextController.cs
    │   └── DeploymentController.cs
    ├── Models/
    ├── Services/
    │   └── CommandStreamService.cs
    └── Properties/launchSettings.json
```

### Architecture responsibilities

- **MVC project:** renders pages, handles user interaction, calls the API asynchronously through its API service classes, and presents returned data.
- **API project:** exposes HTTP endpoints and owns the service logic for sensors, telemetry, command processing, alerts, history, and automated insights.
- **CommandStreamService:** coordinates the command-stream data structures and rule-based insight generation.
- **Swagger:** provides an interactive way to inspect and test API endpoints during development.

## 7. Troubleshooting

### The MVC page cannot retrieve API data

1. Confirm the API is running at `https://localhost:7013`.
2. Open `https://localhost:7013/swagger` and check that Swagger loads.
3. Confirm that the MVC API service configuration points to the same API base URL.
4. Check both terminal windows for exceptions or connection errors.

### The API port is already in use

If the terminal reports `Address already in use` or `EADDRINUSE`, another process may already be using the port. Stop the previous application instance or change the relevant launch profile's port, then update the MVC API base URL if the API port changes.

### No automated insights appear

- Ensure the API has telemetry, alert, or command-history records that meet one of the documented rule conditions.
- For the repeated-command Info insight, issue the same command for the same device at least three times.
- For the rapid repeated-command Warning insight, issue at least three matching non-undone commands within 60 seconds.
- For repeated high vibration, submit at least two connected telemetry readings with vibration values of `4.0` or higher within the most recent 100 telemetry records.
- Check `GET /api/CommandStream/insights` directly in Swagger before troubleshooting the MVC display.

### A command request is rejected

- Confirm that the JSON body contains both `deviceId` and `command`.
- Confirm that the device ID exists in the registered sensor list.
- Review the response body in Swagger for the API's validation or error message.

### Data disappears after restarting the API

The current services store operational records in memory. Restarting the API can reset telemetry, commands, alert history, device states, and generated insights. Persistent storage is not configured in this version.

### Build or restore errors

From the repository root, run the restore and build commands in Section 5. If the issue continues, check that the .NET 10 SDK is installed and that the project paths are quoted exactly as shown because the folder names contain spaces.

## 8. Scope and Limitations

- Telemetry and device activity are simulated through API requests; physical ESP32 hardware is not required for the documented tests.
- Automated Insights are rule-based and depend on data available in the running application.
- In-memory data is not guaranteed to persist across API restarts.
- Swagger is enabled in the Development environment by the API's startup configuration.
- The Network Topology and Mesh Routing module is reserved for the final PoE phase and is not documented here as a completed Part 2 feature.

## 9. Part 2 Completion Checklist

Use this checklist before recording the demonstration or submitting the updated project:

- [ ] Both MVC and API projects restore and build.
- [ ] The API starts and Swagger is accessible.
- [ ] The MVC application opens while the API remains running.
- [ ] Main navigation provides access to the existing Part 1 pages and the Part 2 Command Stream page.
- [ ] Device commands can be submitted and are visible in command history.
- [ ] The undo endpoint handles an eligible command.
- [ ] Telemetry can be submitted individually or in a batch.
- [ ] Device state, telemetry history, and alerts can be retrieved through the API.
- [ ] Repeated-command and rapid repeated-command insights can be demonstrated with suitable test data.
- [ ] Automated Insights are visible in the MVC dashboard.
- [ ] The README setup instructions and endpoint list match the version committed to GitHub.
