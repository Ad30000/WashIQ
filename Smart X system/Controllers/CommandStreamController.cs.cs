
using Microsoft.AspNetCore.Mvc;
using Microsoft.Extensions.Logging;
using System.Net.Http;
using System.Text.Json;
using Smart_X_system.Models;
using Smart_X_system.Services;
using Smart_X_system.DTOs;

namespace Smart_X_system.Controllers
{
    public class CommandStreamController : Controller
    {
        private readonly CommandStreamApiService _api;
        private readonly ILogger<CommandStreamController> _logger;

        public CommandStreamController(
            CommandStreamApiService api,
            ILogger<CommandStreamController> logger)
        {
            _api = api;
            _logger = logger;
        }

        public async Task<IActionResult> Index(
            string? searchTerm,
            string? selectedCategory,
            string? selectedAlertState)
        {
            var model = new CommandStreamViewModel
            {
                SearchTerm = searchTerm,
                SelectedCategory = selectedCategory,
                SelectedAlertState = selectedAlertState
            };

            try
            {
                model.Devices = await _api.GetDevicesAsync();
                model.DeviceStates = await _api.GetStatesAsync();
                model.TelemetryHistory = await _api.GetHistoryAsync();
                model.Alerts = await _api.GetAlertsAsync();
                model.Commands = await _api.GetCommandsAsync();
                model.AutomatedInsights = await _api.GetAutomatedInsightsAsync();

                // Build category options from the actual device data.
                model.Categories = model.Devices
                    .Where(device => !string.IsNullOrWhiteSpace(device.Category))
                    .Select(device => device.Category)
                    .Distinct(StringComparer.OrdinalIgnoreCase)
                    .OrderBy(category => category)
                    .ToList();

                // Microsoft,(n.d)
                // Search by device name or ID.
                if (!string.IsNullOrWhiteSpace(searchTerm))
                {
                    model.Devices = model.Devices
                        .Where(device =>
                            (device.Name?.Contains(
                                searchTerm,
                                StringComparison.OrdinalIgnoreCase) ?? false)
                            ||
                            (device.DeviceId?.Contains(
                                searchTerm,
                                StringComparison.OrdinalIgnoreCase) ?? false))
                        .ToList();
                }

                // Filter by category.
                if (!string.IsNullOrWhiteSpace(selectedCategory)
                    && !selectedCategory.Equals(
                        "All",
                        StringComparison.OrdinalIgnoreCase))
                {
                    model.Devices = model.Devices
                        .Where(device => string.Equals(
                            device.Category,
                            selectedCategory,
                            StringComparison.OrdinalIgnoreCase))
                        .ToList();
                }

                // Determine which devices have active alerts.
                var activeDeviceIds = model.Alerts
                    .Where(alert => alert.IsActive)
                    .Select(alert => alert.DeviceId)
                    .ToHashSet(StringComparer.OrdinalIgnoreCase);

                // Filter by alert state.
                if (string.Equals(
                    selectedAlertState,
                    "Active",
                    StringComparison.OrdinalIgnoreCase))
                {
                    model.Devices = model.Devices
                        .Where(device => activeDeviceIds.Contains(device.DeviceId))
                        .ToList();
                }
                else if (string.Equals(
                    selectedAlertState,
                    "NoActive",
                    StringComparison.OrdinalIgnoreCase))
                {
                    model.Devices = model.Devices
                        .Where(device => !activeDeviceIds.Contains(device.DeviceId))
                        .ToList();
                }
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Unable to retrieve Command Stream data.");

                model.Message =
                    "The API could not be reached. Check that the API is running.";
            }
            catch (JsonException ex)
            {
                _logger.LogError(ex, "Invalid API response while loading Command Stream.");

                model.Message =
                    "The API returned invalid data. Please try again.";
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogError(ex, "Command Stream data request was cancelled or timed out.");

                model.Message =
                    "The request timed out. Please try again.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while loading Command Stream.");

                model.Message =
                    "An unexpected error occurred while loading the Command Stream.";
            }

            return View(model);
        }

        // Microsoft,(n.d)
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
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to send command to device {DeviceId}.", deviceId);

                TempData["Message"] =
                    "The API request failed. Check the API and device ID.";
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogError(ex, "Sending command to device {DeviceId} timed out.", deviceId);

                TempData["Message"] =
                    "The command request timed out. Please try again.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error sending command to device {DeviceId}.", deviceId);

                TempData["Message"] =
                    "An unexpected error occurred while sending the command.";
            }

            return RedirectToAction(nameof(Index));
        }

        // Microsoft,(n.d)
        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UndoCommand()
        {
            try
            {
                await _api.UndoCommandAsync();

                TempData["Message"] = "Last command undone successfully.";
            }
            catch (HttpRequestException ex)
            {
                _logger.LogError(ex, "Failed to undo the last command.");

                TempData["Message"] =
                    "Undo failed. Check the API and command history.";
            }
            catch (OperationCanceledException ex)
            {
                _logger.LogError(ex, "Undo command request timed out.");

                TempData["Message"] =
                    "The undo request timed out. Please try again.";
            }
            catch (Exception ex)
            {
                _logger.LogError(ex, "Unexpected error while undoing the last command.");

                TempData["Message"] =
                    "An unexpected error occurred while undoing the command.";
            }

            return RedirectToAction(nameof(Index));
        }
    }
}



//Title: Overview of ASP.NET Core MVC
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/aspnet/core/mvc/overview 


//Title: Make HTTP requests using IHttpClientFactory in ASP.NET Core
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/aspnet/core/fundamentals/http-requests


//Title: Language Integrated Query (LINQ)
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/dotnet/csharp/linq/