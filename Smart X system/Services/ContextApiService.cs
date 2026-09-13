using System.Net.Http.Json;
using Smart_X_system.Models;

namespace Smart_X_system.Services
{
    public class ContextApiService
    {
        private readonly HttpClient _httpClient;

        public ContextApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<RecommendationResponse?> AssessContextAsync(
            ContextAssessmentViewModel assessment)
        {
            var response = await _httpClient.PostAsJsonAsync(
                "api/context/assess",
                assessment);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content
                .ReadFromJsonAsync<RecommendationResponse>();
        }
    }
}