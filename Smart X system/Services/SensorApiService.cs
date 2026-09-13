using System.Net.Http.Json;
using Smart_X_system.Models;

namespace Smart_X_system.Services
{
    public class SensorApiService
    {
        private readonly HttpClient _httpClient;

        public SensorApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        public async Task<List<Sensor>> GetSensorsAsync()
        {
            var sensors = await _httpClient
                .GetFromJsonAsync<List<Sensor>>("api/sensors");

            return sensors ?? new List<Sensor>();
        }

        public async Task<Sensor?> GetSensorAsync(string deviceId)
        {
            var response = await _httpClient.GetAsync(
                $"api/sensors/{deviceId}");

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content
                .ReadFromJsonAsync<Sensor>();
        }

        public async Task<Sensor?> RegisterSensorAsync(Sensor sensor)
        {
            var response = await _httpClient.PostAsJsonAsync(
                "api/sensors",
                sensor);

            if (!response.IsSuccessStatusCode)
            {
                return null;
            }

            return await response.Content
                .ReadFromJsonAsync<Sensor>();
        }
    }
}