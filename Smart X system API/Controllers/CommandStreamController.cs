
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using Smart_X_system_API.Models;
using Smart_X_system_API.Services;

namespace Smart_X_system_API.Controllers
{
    // Microsoft,(n.d)
    [ApiController]
    [Route("api/[controller]")]
    public class CommandStreamController : ControllerBase
    {
        private readonly CommandStreamService _service;
        private readonly ILogger<CommandStreamController> _logger;

        public CommandStreamController(
            CommandStreamService service,
            ILogger<CommandStreamController> logger)
        {
            _service = service;
            _logger = logger;
        }

        [HttpGet("devices")]
        public IActionResult GetDevices()
        {
            return ExecuteSafely(() => Ok(_service.GetDevices()));
        }

        [HttpGet("states")]
        public IActionResult GetDeviceStates()
        {
            return ExecuteSafely(() => Ok(_service.GetDeviceStates()));
        }

        [HttpGet("history")]
        public IActionResult GetTelemetryHistory()
        {
            return ExecuteSafely(() => Ok(_service.GetTelemetryHistory()));
        }

        [HttpGet("alerts")]
        public IActionResult GetAlerts()
        {
            return ExecuteSafely(() => Ok(_service.GetAlerts()));
        }

        [HttpGet("commands")]
        public IActionResult GetCommandHistory()
        {
            return ExecuteSafely(() => Ok(_service.GetCommandHistory()));
        }

        [HttpGet("insights")]
        public IActionResult GetAutomatedInsights()
        {
            return ExecuteSafely(() =>
                Ok(_service.GetAutomatedInsights()));
        }

        [HttpPost("commands")]
        public IActionResult IssueCommand(CommandRequest request)
        {
            try
            {
                return Ok(_service.IssueCommand(request));
            }
            catch (KeyNotFoundException ex)
            {
                return NotFound(new { message = ex.Message });
            }
            catch (ArgumentException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while issuing a command.");

                return StatusCode(
                    500,
                    new { message = "An unexpected error occurred while issuing the command." });
            }
        }

        [HttpPost("commands/undo")]
        public IActionResult UndoLastCommand()
        {
            try
            {
                return Ok(_service.UndoLastCommand());
            }
            catch (InvalidOperationException ex)
            {
                return BadRequest(new { message = ex.Message });
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while undoing the last command.");

                return StatusCode(
                    500,
                    new { message = "An unexpected error occurred while undoing the command." });
            }
        }

        // Centralised exception handling for GET endpoints.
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
                    "An unexpected error occurred in CommandStreamController.");

                return StatusCode(
                    500,
                    new { message = "An unexpected server error occurred." });
            }
        }
    }
}


//Title:  Create web APIs with ASP.NET Core
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/aspnet/core/web-api/

//Title:  LINQ (Language Integrated Query)
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/dotnet/csharp/linq/

