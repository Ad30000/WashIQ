
using Smart_X_system.DTOs;

namespace Smart_X_system.Models
{
    // Microsoft,(n.d)
    public class CommandStreamViewModel
    {
        public List<Sensor> Devices { get; set; } = new();

        public Dictionary<string, string> DeviceStates { get; set; } = new();

        public List<Telemetry> TelemetryHistory { get; set; } = new();

        public List<CommandAlertDto> Alerts { get; set; } = new();

        public List<CommandRecordDto> Commands { get; set; } = new();

        public List<AutomatedInsight> AutomatedInsights { get; set; } = new();

        // Search and filter inputs.
        public string? SearchTerm { get; set; }

        public string? SelectedDeviceId { get; set; }

        public string? SelectedCategory { get; set; }

        public string? SelectedAlertState { get; set; }

        // Populated from the registered devices.
        public List<string> Categories { get; set; } = new();

        public string? Message { get; set; }
    }
}

//Title: C# classes
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/classes 