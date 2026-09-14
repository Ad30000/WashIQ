using Smart_X_system_API.Models;

namespace Smart_X_system_API.Services
{
    public class TelemetryBatchService
    {
        private readonly TelemetryService _telemetryService;

        public TelemetryBatchService(TelemetryService telemetryService)
        {
            _telemetryService = telemetryService;
        }

        public List<Telemetry> ProcessHistoricalBatches(
            string deviceId)
        {
            var telemetry =
                _telemetryService
                    .GetTelemetryByDevice(deviceId)
                    .OrderBy(t => t.RecordedAt)
                    .ToList();

            if (!telemetry.Any())
            {
                return new List<Telemetry>();
            }

            // Each inner array represents one historical
            // telemetry batch:
            //
            // [Temperature, WaterLevel, Vibration]
            //
            var historicalBatches = new double?[telemetry.Count][];

            for (int i = 0; i < telemetry.Count; i++)
            {
                historicalBatches[i] = new double?[]
                {
                    telemetry[i].Temperature,
                    telemetry[i].WaterLevel,
                    telemetry[i].Vibration
                };
            }

            // Convert the processed jagged-array data
            // back into an optimised List<Telemetry>.
            var processedTelemetry = new List<Telemetry>();

            for (int i = 0; i < historicalBatches.Length; i++)
            {
                processedTelemetry.Add(
                    new Telemetry
                    {
                        Id = telemetry[i].Id,
                        DeviceId = telemetry[i].DeviceId,
                        Temperature = historicalBatches[i][0],
                        WaterLevel = historicalBatches[i][1],
                        Vibration = historicalBatches[i][2],
                        IsConnected = telemetry[i].IsConnected,
                        RecordedAt = telemetry[i].RecordedAt,
                        Status = telemetry[i].Status
                    });
            }

            return processedTelemetry;
        }
    }
}