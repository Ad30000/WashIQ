
namespace Smart_X_system.DTOs.NetworkTopology
{
    public class BreadthFirstSearchResponseDto
    {
        public string StartDevice { get; set; } = string.Empty;

        public string TraversalMethod { get; set; } = string.Empty;

        public List<string> ReachableDevices { get; set; } = new();

        public int TotalReachableDevices { get; set; }
    }
}
