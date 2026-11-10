
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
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
        private readonly ILogger<TelemetryController> _logger;

        public TelemetryController(
            TelemetryService telemetryService,
            TelemetryBatchService telemetryBatchService,
            CommandStreamService commandStreamService,
            ILogger<TelemetryController> logger)
        {
            _telemetryService = telemetryService;
            _telemetryBatchService = telemetryBatchService;
            _commandStreamService = commandStreamService;
            _logger = logger;
        }

        // GET: /api/telemetry
        [HttpGet]
        public IActionResult GetTelemetry()
        {
            return ExecuteSafely(() =>
                Ok(_telemetryService.GetAllTelemetry()));
        }

        // GET: /api/telemetry/{deviceId}
        [HttpGet("{deviceId}")]
        public IActionResult GetTelemetryByDevice(string deviceId)
        {
            if (string.IsNullOrWhiteSpace(deviceId))
            {
                return BadRequest(new
                {
                    message = "Device ID is required."
                });
            }

            return ExecuteSafely(() =>
            {
                var telemetry =
                    _telemetryService.GetTelemetryByDevice(deviceId);

                if (!telemetry.Any())
                {
                    return NotFound(new
                    {
                        message = $"No telemetry found for {deviceId}."
                    });
                }

                return Ok(telemetry);
            });
        }

        // POST: /api/telemetry
        [HttpPost]
        public IActionResult ReceiveTelemetry(Telemetry telemetry)
        {
            if (telemetry == null ||
                string.IsNullOrWhiteSpace(telemetry.DeviceId))
            {
                return BadRequest(new
                {
                    message = "Telemetry data and Device ID are required."
                });
            }

            try
            {
                var result =
                    _commandStreamService.ProcessIncomingTelemetry(telemetry);

                return CreatedAtAction(
                    nameof(GetTelemetryByDevice),
                    new { deviceId = result.DeviceId },
                    result);
            }
            catch (InvalidOperationException ex)
            {
                return NotFound(new
                {
                    message = ex.Message
                });
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Unexpected error while receiving telemetry for device {DeviceId}.",
                    telemetry.DeviceId);

                return StatusCode(
                    500,
                    new
                    {
                        message = "An unexpected error occurred while receiving telemetry."
                    });
            }
        }

        // POST: /api/telemetry/packet-test
        [HttpPost("packet-test")]
        public IActionResult TestTelemetryPacket()
        {
            return ExecuteSafely(() =>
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

                var combinedTemperature = temperature1 + temperature2;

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

                    firstTemperature = temperature1.Value,
                    secondTemperature = temperature2.Value,
                    aggregatedTemperature = combinedTemperature.Value,

                    powerPacketType =
                        typeof(TelemetryPacket<int>).Name,

                    powerValue = powerPacket.Value
                });
            });
        }

        // GET: /api/telemetry/batch-test/{deviceId}
        [HttpGet("batch-test/{deviceId}")]
        public IActionResult TestHistoricalBatches(string deviceId)
        {
            if (string.IsNullOrWhiteSpace(deviceId))
            {
                return BadRequest(new
                {
                    message = "Device ID is required."
                });
            }

            return ExecuteSafely(() =>
            {
                var processedTelemetry =
                    _telemetryBatchService.ProcessHistoricalBatches(deviceId);

                if (!processedTelemetry.Any())
                {
                    return NotFound(new
                    {
                        message = $"No telemetry found for {deviceId}."
                    });
                }

                return Ok(new
                {
                    deviceId,
                    structure = "Jagged Array -> List<Telemetry>",
                    batchCount = processedTelemetry.Count,
                    processedTelemetry
                });
            });
        }

        // POST: /api/telemetry/command-stream-batch
        [HttpPost("command-stream-batch")]
        public IActionResult ReceiveTelemetryBatch(
            [FromBody] List<Telemetry> telemetryItems)
        {
            if (telemetryItems == null || !telemetryItems.Any())
            {
                return BadRequest(new
                {
                    message = "At least one telemetry record is required."
                });
            }

            if (telemetryItems.Any(item =>
                item == null ||
                string.IsNullOrWhiteSpace(item.DeviceId)))
            {
                return BadRequest(new
                {
                    message = "Every telemetry record must have a valid device ID."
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
                    processedTelemetry,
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
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Unexpected error while processing a telemetry batch.");

                return StatusCode(
                    500,
                    new
                    {
                        message = "An unexpected error occurred while processing the telemetry batch."
                    });
            }
        }


        [HttpGet("history/range")]
        public IActionResult GetTelemetryByDateRange(
            [FromQuery] DateTime start,
            [FromQuery] DateTime end)
        {
            if (start > end)
            {
                return BadRequest(new
                {
                    message = "Start date cannot be after end date."
                });
            }

            var telemetry = _telemetryService
                .GetTelemetryByDateRange(start, end);

            return Ok(telemetry);
        }


        // Shared exception handling for straightforward endpoints.
        private IActionResult ExecuteSafely(Func<IActionResult> operation)
        {
            try
            {
                return operation();
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "Unexpected error occurred in TelemetryController.");

                return StatusCode(
                    500,
                    new
                    {
                        message = "An unexpected server error occurred."
                    });
            }
        }
    }
}

// Title: Overview of ASP.NET Core MVC
// Author: Microsoft
// Date: (n.d)
// Version: 1
// Availability: https://learn.microsoft.com/en-us/aspnet/core/mvc/overview?view=aspnetcore-10.0
