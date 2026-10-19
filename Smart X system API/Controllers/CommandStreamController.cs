using Microsoft.AspNetCore.Mvc;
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

        public CommandStreamController(CommandStreamService service)
        {
            _service = service;
        }

        [HttpGet("devices")]
        public IActionResult GetDevices()
        {
            return Ok(_service.GetDevices());
        }

        [HttpGet("states")]
        public IActionResult GetDeviceStates()
        {
            return Ok(_service.GetDeviceStates());
        }

        [HttpGet("history")]
        public IActionResult GetTelemetryHistory()
        {
            return Ok(_service.GetTelemetryHistory());
        }

        [HttpGet("alerts")]
        public IActionResult GetAlerts()
        {
            return Ok(_service.GetAlerts());
        }

        [HttpGet("commands")]
        public IActionResult GetCommandHistory()
        {
            return Ok(_service.GetCommandHistory());
        }


        [HttpGet("insights")]
        public IActionResult GetAutomatedInsights()
        {
            var insights = _service.GetAutomatedInsights();

            return Ok(insights);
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

