
using System.Net.Http.Json;
using System.Text.Json;
using Microsoft.Extensions.Logging;
using Smart_X_system.DTOs.NetworkTopology;

namespace Smart_X_system.Services
{
    public class NetworkGraphApiService
    {
        private readonly HttpClient _httpClient;
        private readonly ILogger<NetworkGraphApiService> _logger;

        public NetworkGraphApiService(
            HttpClient httpClient,
            ILogger<NetworkGraphApiService> logger)
        {
            _httpClient = httpClient;
            _logger = logger;
        }

        // Microsoft, (n.d)
        public async Task<NetworkStatusResponseDto> GetNetworkStatusAsync(
            string gatewayDeviceId)
        {
            return await ExecuteApiRequestAsync(
                "retrieve network status",
                async () => await _httpClient.GetFromJsonAsync
                    <NetworkStatusResponseDto>(
                        $"api/NetworkGraph/status?gatewayDeviceId={Uri.EscapeDataString(gatewayDeviceId)}")
                    ?? new());
        }

        // Microsoft, (n.d)
        public async Task<MinimumSpanningTreeResponseDto>
            GetMinimumSpanningTreeAsync(string startDeviceId)
        {
            return await ExecuteApiRequestAsync(
                "retrieve minimum spanning tree",
                async () => await _httpClient.GetFromJsonAsync
                    <MinimumSpanningTreeResponseDto>(
                        $"api/NetworkGraph/mst?startDeviceId={Uri.EscapeDataString(startDeviceId)}")
                    ?? new());
        }

        // Microsoft, (n.d)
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

        // Microsoft, (n.d)
        public async Task<NetworkTopologyResponseDto> GetNetworkTopologyAsync()
        {
            return await ExecuteApiRequestAsync(
                "retrieve physical network topology",
                async () => await _httpClient.GetFromJsonAsync
                    <NetworkTopologyResponseDto>(
                        "api/NetworkGraph/topology")
                    ?? new());
        }

        // Microsoft, (n.d)
        public async Task<BreadthFirstSearchResponseDto> GetBreadthFirstSearchAsync(
            string startDeviceId)
        {
            var deviceId = startDeviceId?.Trim();

            if (string.IsNullOrWhiteSpace(deviceId))
            {
                throw new ArgumentException("A valid device ID is required.");
            }

            return await ExecuteApiRequestAsync(
                "perform breadth-first network traversal",
                async () =>
                {
                    var response = await _httpClient.GetAsync(
                        $"api/NetworkGraph/bfs?startDeviceId={Uri.EscapeDataString(deviceId)}");

                    if (!response.IsSuccessStatusCode)
                    {
                        var errorContent =
                            await response.Content.ReadAsStringAsync();

                        string errorMessage =
                            "Unable to retrieve routing information.";

                        try
                        {
                            using var document = JsonDocument.Parse(errorContent);

                            if (document.RootElement.TryGetProperty(
                                    "message", out var message))
                            {
                                errorMessage = message.GetString() ?? errorMessage;
                            }
                        }
                        catch (JsonException)
                        {
                            // Retain the fallback error message.
                        }

                        throw new InvalidOperationException(errorMessage);
                    }

                    return await response.Content
                        .ReadFromJsonAsync<BreadthFirstSearchResponseDto>()
                        ?? new BreadthFirstSearchResponseDto();
                });
        }

        // Microsoft, (n.d)
        public async Task<List<TelemetryHistoryDto>> GetTelemetryHistoryAsync(
            DateTime start,
            DateTime end)
        {
            if (start > end)
            {
                throw new ArgumentException(
                    "Start date cannot be after end date.");
            }

            string startDate = Uri.EscapeDataString(
                start.ToString("O"));

            string endDate = Uri.EscapeDataString(
                end.ToString("O"));

            return await ExecuteApiRequestAsync(
                "retrieve historical telemetry",
                async () => await _httpClient.GetFromJsonAsync
                    <List<TelemetryHistoryDto>>(
                        $"api/telemetry/history/range?start={startDate}&end={endDate}")
                    ?? new List<TelemetryHistoryDto>());
        }

    }
}

//Title: Make HTTP requests with IHttpClientFactory in ASP.NET Core
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-requests?view=aspnetcore-10.0  
