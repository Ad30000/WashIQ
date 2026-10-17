using Microsoft.AspNetCore.Mvc;
using Smart_X_system_API.Models;
using Smart_X_system_API.Services;

namespace Smart_X_system_API.Controllers
{
    // Microsoft,(n.d)
    [ApiController]
    [Route("api/[controller]")]
    public class TelemetryController : ControllerBase
    {
        private readonly TelemetryService _telemetryService;

        private readonly TelemetryBatchService _telemetryBatchService;

        private readonly CommandStreamService _commandStreamService;

        public TelemetryController(
          TelemetryService telemetryService,
          TelemetryBatchService telemetryBatchService,
          CommandStreamService commandStreamService)

        {
            _telemetryService = telemetryService;
            _telemetryBatchService = telemetryBatchService;
            _commandStreamService = commandStreamService;
        }

        // Microsoft,(n.d)
        // GET: /api/telemetry
        [HttpGet]
        public IActionResult GetTelemetry()
        {
            var telemetry =
                _telemetryService.GetAllTelemetry();

            return Ok(telemetry);
        }

        // GET: /api/telemetry/ESP32-003
        [HttpGet("{deviceId}")]
        public IActionResult GetTelemetryByDevice(
            string deviceId)
        {
            var telemetry =
                _telemetryService.GetTelemetryByDevice(deviceId);

            if (!telemetry.Any())
            {
                return NotFound(new
                {
                    message =
                        $"No telemetry found for {deviceId}."
                });
            }

            return Ok(telemetry);
        }

        // Microsoft,(n.d)
        // POST: /api/telemetry
        [HttpPost]
        public IActionResult ReceiveTelemetry(
            Telemetry telemetry)
        {
            if (string.IsNullOrWhiteSpace(
                telemetry.DeviceId))
            {
                return BadRequest(new
                {
                    message = "Device ID is required."
                });
            }

            try
            {
                var result =
                    _commandStreamService.ProcessIncomingTelemetry(telemetry);

                return CreatedAtAction(
                    nameof(GetTelemetryByDevice),
                    new
                    {
                        deviceId = result.DeviceId
                    },
                    result);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new
                {
                    message = ex.Message
                });
            }
        }

        // Microsoft,(n.d)
        [HttpPost("packet-test")]
        public IActionResult TestTelemetryPacket()
        {
            var temperature1 =
                new TelemetryPacket<float>(
                    "ESP32-003",
                    "Temperature",
                    34.8f,
                    (a, b) => (a + b) / 2);

            var temperature2 =
                new TelemetryPacket<float>(
                    "ESP32-003",
                    "Temperature",
                    35.2f,
                    (a, b) => (a + b) / 2);

            var combinedTemperature =
                temperature1 + temperature2;

            var powerPacket =
                new TelemetryPacket<int>(
                    "ESP32-003",
                    "Power",
                    450,
                    (a, b) => a + b);

            return Ok(new
            {
                temperaturePacketType =
                    typeof(TelemetryPacket<float>).Name,

                firstTemperature =
                    temperature1.Value,

                secondTemperature =
                    temperature2.Value,

                aggregatedTemperature =
                    combinedTemperature.Value,

                powerPacketType =
                    typeof(TelemetryPacket<int>).Name,

                powerValue =
                    powerPacket.Value
            });
        }

        // Microsoft,(n.d)
        [HttpGet("batch-test/{deviceId}")]
        public IActionResult TestHistoricalBatches(string deviceId)
        {
            var processedTelemetry =
                _telemetryBatchService
                    .ProcessHistoricalBatches(deviceId);

            if (!processedTelemetry.Any())
            {
                return NotFound(new
                {
                    message =
                        $"No telemetry found for {deviceId}."
                });
            }

            return Ok(new
            {
                deviceId = deviceId,

                structure = "Jagged Array -> List<Telemetry>",

                batchCount = processedTelemetry.Count,

                processedTelemetry = processedTelemetry
            });
        }


        // POST: /api/telemetry/command-stream-batch
        [HttpPost("command-stream-batch")]
        public IActionResult ReceiveTelemetryBatch(
            [FromBody] List<Telemetry> telemetryItems)
        {
            if (telemetryItems == null || telemetryItems.Count == 0)
            {
                return BadRequest(new
                {
                    message = "At least one telemetry record is required."
                });
            }

            if (telemetryItems.Any(item =>
                string.IsNullOrWhiteSpace(item.DeviceId)))
            {
                return BadRequest(new
                {
                    message = "Every telemetry record must have a device ID."
                });
            }

            try
            {
                var processedTelemetry =
                    _commandStreamService
                        .ProcessIncomingTelemetryBatch(telemetryItems);

                return Ok(new
                {
                    message = "Telemetry batch processed successfully.",
                    processedCount = processedTelemetry.Count,
                    processedTelemetry = processedTelemetry,
                    alerts = _commandStreamService.GetAlerts(),
                    alertProcessingOrder =
                    _commandStreamService.GetAlertProcessingOrder()
                });
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new
                {
                    message = ex.Message
                });
            }
        }

    }
}

//Title: Overview of ASP.NET Core MVC
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/aspnet/core/mvc/overview?view=aspnetcore-10.0&utm_source=chatgpt.com