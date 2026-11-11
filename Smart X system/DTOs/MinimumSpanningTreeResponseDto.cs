namespace Smart_X_system.DTOs.NetworkTopology
{
    public class MinimumSpanningTreeResponseDto
    {
        public string StartDevice { get; set; } = string.Empty;
        public string Algorithm { get; set; } = string.Empty;
        public List<NetworkEdgeDto> Connections { get; set; } = new();
        public int TotalConnections { get; set; }
        public double TotalPowerCost { get; set; }
    }
}