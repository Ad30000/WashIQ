
namespace Smart_X_system_API.Models
{

    // Microsoft,(n.d)
    public class CommandRecord
    {
        public string DeviceId { get; set; } = string.Empty;

        public string Command { get; set; } = string.Empty;

        public string PreviousState { get; set; } = string.Empty;

        public string NewState { get; set; } = string.Empty;

        public DateTime RecordedAt { get; set; }

        public bool IsUndone { get; set; }
    }
}

//Title: C# classes
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/classes 