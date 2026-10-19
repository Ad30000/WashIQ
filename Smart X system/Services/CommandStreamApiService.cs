using System.Net.Http.Json;
using Smart_X_system.Models;
using Smart_X_system.DTOs;

namespace Smart_X_system.Services
{
    public class CommandStreamApiService
    {
        private readonly HttpClient _httpClient;

        public CommandStreamApiService(HttpClient httpClient)
        {
            _httpClient = httpClient;
        }

        // Microsoft,(n.d)
        public async Task<List<Sensor>> GetDevicesAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Sensor>>(
                "api/commandstream/devices") ?? new();
        }

        public async Task<Dictionary<string, string>> GetStatesAsync()
        {
            return await _httpClient.GetFromJsonAsync
                <Dictionary<string, string>>(
                    "api/commandstream/states") ?? new();
        }

        public async Task<List<Telemetry>> GetHistoryAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<Telemetry>>(
                "api/commandstream/history") ?? new();
        }

        public async Task<List<CommandAlertDto>> GetAlertsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<CommandAlertDto>>(
                "api/commandstream/alerts") ?? new();
        }

        public async Task<List<CommandRecordDto>> GetCommandsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<CommandRecordDto>>(
                "api/commandstream/commands") ?? new();
        }

        public async Task<CommandRecordDto?> SendCommandAsync(
            CommandRequestDto request)
        {
            var response = await _httpClient.PostAsJsonAsync(
                "api/commandstream/commands", request);

            response.EnsureSuccessStatusCode();

            return await response.Content
                .ReadFromJsonAsync<CommandRecordDto>();
        }

        public async Task<CommandRecordDto?> UndoCommandAsync()
        {
            var response = await _httpClient.PostAsync(
                "api/commandstream/commands/undo", null);

            response.EnsureSuccessStatusCode();

            return await response.Content
                .ReadFromJsonAsync<CommandRecordDto>();
        }

        public async Task<List<AutomatedInsight>> GetAutomatedInsightsAsync()
        {
            return await _httpClient.GetFromJsonAsync<List<AutomatedInsight>>(
                "api/commandstream/insights") ?? new();
        }

    }
}

//Title: Make HTTP requests using IHttpClientFactory in ASP.NET Core
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-requests