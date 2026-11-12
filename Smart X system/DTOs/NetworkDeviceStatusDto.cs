namespace Smart_X_system.DTOs.NetworkTopology
{
    // Microsoft, (n.d)
    public class NetworkDeviceStatusDto
    {
        public string DeviceId { get; set; } = string.Empty;
        public string SensorName { get; set; } = string.Empty;
        public bool IsConnected { get; set; }
        public bool IsReachableFromGateway { get; set; }
        public string NetworkStatus { get; set; } = string.Empty;
    }
}

//Title: Create web APIs with ASP.NET Core
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/aspnet/core/web-api/?view=aspnetcore-10.0
