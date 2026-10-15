using Microsoft.AspNetCore.Mvc;
using Smart_X_system.Models;
using Smart_X_system.Services;
using Smart_X_system.DTOs;

namespace Smart_X_system.Controllers
{
    public class CommandStreamController : Controller
    {
        private readonly CommandStreamApiService _api;

        public CommandStreamController(CommandStreamApiService api)
        {
            _api = api;
        }

        public async Task<IActionResult> Index()
        {
            var model = new CommandStreamViewModel();

            try
            {
                model.Devices = await _api.GetDevicesAsync();
                model.DeviceStates = await _api.GetStatesAsync();
                model.TelemetryHistory = await _api.GetHistoryAsync();
                model.Alerts = await _api.GetAlertsAsync();
                model.Commands = await _api.GetCommandsAsync();
            }
            catch (HttpRequestException)
            {
                model.Message =
                    "The API could not be reached. Check that the API is running.";
            }

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> SendCommand(
            string deviceId,
            string command)
        {
            try
            {
                await _api.SendCommandAsync(new CommandRequestDto
                {
                    DeviceId = deviceId,
                    Command = command
                });

                TempData["Message"] = "Command processed successfully.";
            }
            catch (HttpRequestException)
            {
                TempData["Message"] =
                    "The API request failed. Check the API and device ID.";
            }

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UndoCommand()
        {
            try
            {
                await _api.UndoCommandAsync();
                TempData["Message"] = "Last command undone successfully.";
            }
            catch (HttpRequestException)
            {
                TempData["Message"] =
                    "Undo failed. Check the API and command history.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}


