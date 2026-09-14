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

        public async Task<ContextAssessmentInfo?>
            GetAssessmentInfoAsync(string deviceId)
        {
            // Microsoft,(n.d)
            var response = await _httpClient.GetAsync(
                $"api/context/{deviceId}");

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content
                .ReadFromJsonAsync<ContextAssessmentInfo>();
        }

        public async Task<RecommendationResponse?>
            AssessContextAsync(
                ContextAssessmentViewModel assessment)
        {
            // Microsoft,(n.d)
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

//Title: Make HTTP requests with IHttpClientFactory in ASP.NET Core
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-requests?view=aspnetcore-10.0&utm_source=chatgpt.com