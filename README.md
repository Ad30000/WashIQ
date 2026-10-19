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

This section documents the Part 2 functionality added to the existing system. The original Part 1 documentation above remains unchanged.

## 1. Real-Time Command Stream

The Real-Time Command Stream processes device telemetry, records commands issued to devices, tracks device state changes, and maintains alert and telemetry history. It provides a central place to review recent activity and identify devices that may require attention.

### 1.1 Data Structures Used

The command stream service uses the following data structures to manage system activity:

| Data structure | Purpose |
|---|---|
| `Queue<Telemetry>` | Holds telemetry records for first-in, first-out processing. |
| `PriorityQueue<DeviceAlert, int>` | Prioritises alerts so that alerts with smaller priority values are processed first. |
| `Stack<CommandRecord>` | Supports undo operations by keeping command records in last-in, first-out order. |
| `Dictionary<string, Sensor>` | Looks up registered sensor devices by device ID. |
| `Dictionary<string, string>` | Tracks the current state of each device. |
| `SortedDictionary<DateTime, List<Telemetry>>` | Stores telemetry grouped by timestamp in sorted key order. |
| `HashSet<string>` | Tracks active alert keys to help prevent duplicate active alerts. |
| `List<DeviceAlert>` | Maintains alert history. |
| `List<CommandRecord>` | Maintains command history for review and insight generation. |

### 1.2 Sending a Device Command

Commands can be submitted through the API endpoint:

`POST /api/CommandStream/commands`

Example request:

```json
{
  "deviceId": "ESP32-003",
  "command": "StartPump"
}
```

The service records the command, including the device, command name, previous state, new state, timestamp, and whether the command has been undone. The recorded history can then be used to review device activity and generate automated insights.

### 1.3 Undoing Commands

The command history and stack-based undo mechanism support reversing an eligible command. Command records include an `IsUndone` property so that the system can distinguish commands that have been undone from commands that remain active in the history.

Undone commands are excluded from the rapid repeated-command insight rule.

### 1.4 Telemetry and Alerts

Telemetry is processed and stored in history. Device alerts are prioritised and retained so that the dashboard can show relevant issues, including disconnected devices and abnormal vibration.

The active-alert key collection helps avoid creating duplicate active alerts for the same alert condition. Alert history remains available for reviewing previous events.

### 1.5 Search and Filtering

The Command Stream page includes search and filtering controls to help users narrow the displayed history and find relevant records without having to review every entry.

## 2. Predictive Action and Recommendation Engine

The Automated Insights feature examines available alert, telemetry, and command-history data to identify patterns that may require attention. Each insight can include a title, severity, message, device ID, recommended action, and reason.

The API endpoint is:

`GET /api/CommandStream/insights`

### 2.1 Insight Rules

The current implementation includes the following rules:

| Condition | Insight severity | Purpose |
|---|---|---|
| A device has an active disconnected-device alert | Critical | Highlights a device that may be unavailable and recommends checking its connectivity. |
| Recent telemetry indicates repeated high vibration | Warning | Draws attention to potentially abnormal vibration readings. |
| The same command has been recorded at least three times for the same device | Info | Highlights a repeated command pattern and recommends reviewing whether the commands were intentional. |
| At least three matching, non-undone commands for the same device occur within 60 seconds | Warning | Highlights a rapid repeated-command pattern that may need investigation. |

These rules are based on the records available to the application; they are rule-based insights rather than a trained machine-learning model.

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

The actual response may contain additional fields or insights depending on the current data and API model.

### 2.3 Viewing Insights in the MVC Dashboard

The MVC application retrieves insights through `CommandStreamApiService.GetAutomatedInsightsAsync()`. The controller loads the results into the Command Stream view model, and the Command Stream page displays them in the Automated Insights section.

This separates the API's insight-generation logic from the MVC page that presents the results.

## 3. Testing Part 2 Functionality

Use Swagger to test the API at the local Swagger URL configured for the project. The exact local URL and available endpoints can be confirmed from the running application.

### Test 1: Submit a command

1. Open Swagger.
2. Find `POST /api/CommandStream/commands`.
3. Submit a command such as the `ESP32-003` / `StartPump` example above.
4. Confirm that the API accepts the request and records the command.

### Test 2: Generate a repeated-command insight

1. Submit the same command for the same device at least three times.
2. Call `GET /api/CommandStream/insights`.
3. Confirm that a repeated-command Info insight is returned when the rule's threshold is met.

### Test 3: Generate a rapid repeated-command insight

1. Submit at least three matching commands for the same device within 60 seconds.
2. Call `GET /api/CommandStream/insights`.
3. Confirm that the rapid repeated-command Warning insight is returned when the threshold is met.

### Test 4: Verify the undo behaviour

1. Create a repeated-command sequence.
2. Undo an eligible command using the project's undo functionality.
3. Call `GET /api/CommandStream/insights`.
4. Confirm that an undone command is not counted towards the rapid repeated-command Warning rule.

### Test 5: Verify the MVC dashboard

1. Run the API and MVC applications.
2. Open the Command Stream page.
3. Confirm that the command stream, relevant history and filters, and Automated Insights section load.
4. Compare the displayed insights with the API response from `GET /api/CommandStream/insights`.

## 4. Part 2 API Endpoints

| Method | Endpoint | Description |
|---|---|---|
| `POST` | `/api/CommandStream/commands` | Submits and records a device command. |
| `GET` | `/api/CommandStream/insights` | Returns automated insights generated from available system data. |

Other telemetry, alert, command-history, and undo endpoints are defined by the API project. Use Swagger to confirm their exact routes and request formats.
"""
