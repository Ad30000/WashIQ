using System.Net.Http.Json;
using Smart_X_system.Models;

namespace Smart_X_system.Services
{
    public class TelemetryApiService
    {
        private readonly HttpClient _httpClient;

        public TelemetryApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Telemetry>> GetTelemetryAsync()
        {
            var telemetry = await _httpClient
                .GetFromJsonAsync<List<Telemetry>>("api/telemetry");

            return telemetry ?? new List<Telemetry>();
        }

        public async Task<List<Telemetry>> GetTelemetryByDeviceAsync(
            string deviceId)
        {
            var response = await _httpClient.GetAsync(
                $"api/telemetry/{deviceId}");

            if (!response.IsSuccessStatusCode)
            {
                return new List<Telemetry>();
            }

            var telemetry = await response.Content
                .ReadFromJsonAsync<List<Telemetry>>();

            return telemetry ?? new List<Telemetry>();
        }
    }
}