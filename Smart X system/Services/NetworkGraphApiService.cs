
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

        public async Task<NetworkTopologyResponseDto> GetNetworkTopologyAsync()
        {
            return await ExecuteApiRequestAsync(
                "retrieve physical network topology",
                async () => await _httpClient.GetFromJsonAsync
                    <NetworkTopologyResponseDto>(
                        "api/NetworkGraph/topology")
                    ?? new());
        }
    }
}
