namespace Smart_X_system_API.Models
{
    public class RecommendationResponse
    {
        public string DeviceId { get; set; } = string.Empty;

        public string AlertType { get; set; } = string.Empty;

        public string Recommendation { get; set; } = string.Empty;
    }
}