
namespace Smart_X_system_API.Models
{

    // Microsoft,(n.d)
    public class DeviceAlert
    {
        public string DeviceId { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public string Severity { get; set; } = "Warning";

        public DateTime RecordedAt { get; set; }

        public bool IsActive { get; set; } = true;
    }
}

//Title: C# classes
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/classes 
