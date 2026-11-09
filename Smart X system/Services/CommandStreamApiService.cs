
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Smart_X_system.Models;
using Smart_X_system.DTOs;

namespace Smart_X_system.Services
{
    public class CommandStreamApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<CommandStreamApiService> _logger;

        public CommandStreamApiService(
            HttpClient httpClient,
            ILogger<CommandStreamApiService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        // Microsoft,(n.d)
        public async Task<List<Sensor>> GetDevicesAsync()
        {
            return await ExecuteApiRequestAsync(
                "retrieve devices",
                async () => await _httpClient.GetFromJsonAsync<List<Sensor>>(
                    "api/commandstream/devices") ?? new());
        }

        public async Task<Dictionary<string, string>> GetStatesAsync()
        {
            return await ExecuteApiRequestAsync(
                "retrieve device states",
                async () => await _httpClient.GetFromJsonAsync
                    <Dictionary<string, string>>(
                        "api/commandstream/states") ?? new());
        }

        public async Task<List<Telemetry>> GetHistoryAsync()
        {
            return await ExecuteApiRequestAsync(
                "retrieve telemetry history",
                async () => await _httpClient.GetFromJsonAsync<List<Telemetry>>(
                    "api/commandstream/history") ?? new());
        }

        public async Task<List<CommandAlertDto>> GetAlertsAsync()
        {
            return await ExecuteApiRequestAsync(
                "retrieve alerts",
                async () => await _httpClient.GetFromJsonAsync<List<CommandAlertDto>>(
                    "api/commandstream/alerts") ?? new());
        }

        public async Task<List<CommandRecordDto>> GetCommandsAsync()
        {
            return await ExecuteApiRequestAsync(
                "retrieve commands",
                async () => await _httpClient.GetFromJsonAsync<List<CommandRecordDto>>(
                    "api/commandstream/commands") ?? new());
        }

        public async Task<CommandRecordDto?> SendCommandAsync(
            CommandRequestDto request)
        {
            return await ExecuteApiRequestAsync(
                "send device command",
                async () =>
                {
                    var response = await _httpClient.PostAsJsonAsync(
                        "api/commandstream/commands", request);

                    response.EnsureSuccessStatusCode();

                    return await response.Content
                        .ReadFromJsonAsync<CommandRecordDto>();
                });
        }

        public async Task<CommandRecordDto?> UndoCommandAsync()
        {
            return await ExecuteApiRequestAsync(
                "undo device command",
                async () =>
                {
                    var response = await _httpClient.PostAsync(
                        "api/commandstream/commands/undo", null);

                    response.EnsureSuccessStatusCode();

                    return await response.Content
                        .ReadFromJsonAsync<CommandRecordDto>();
                });
        }

        public async Task<List<AutomatedInsight>> GetAutomatedInsightsAsync()
        {
            return await ExecuteApiRequestAsync(
                "retrieve automated insights",
                async () => await _httpClient.GetFromJsonAsync<List<AutomatedInsight>>(
                    "api/commandstream/insights") ?? new());
        }

        // Centralised exception handling for API requests.
        private async Task<T> ExecuteApiRequestAsync<T>(
            string operation,
            Func<Task<T>> request)
        {
            try
            {
                return await request();
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(
                    ex,
                    "HTTP error occurred while attempting to {Operation}.",
                    operation);

                throw;
            }
            catch (JsonException ex)
            {
                _logger.LogError(
                    ex,
                    "Invalid JSON response received while attempting to {Operation}.",
                    operation);

                throw;
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogError(
                    ex,
                    "API request was cancelled or timed out while attempting to {Operation}.",
                    operation);

                throw;
            }
        }
    }
}


//Title: Make HTTP requests using IHttpClientFactory in ASP.NET Core
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-requests