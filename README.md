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
