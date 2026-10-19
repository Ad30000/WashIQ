
namespace Smart_X_system_API.Models
{
    // Microsoft,(n.d)
    public class AutomatedInsight
    {
        public string DeviceId { get; set; } = string.Empty;

        public string Title { get; set; } = string.Empty;

        public string Message { get; set; } = string.Empty;

        public string Severity { get; set; } = "Info";

        public string RecommendedAction { get; set; } = string.Empty;

        public string Reason { get; set; } = string.Empty;
    }
}

//Title: C# classes
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/classes 