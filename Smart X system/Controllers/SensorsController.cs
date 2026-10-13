using Microsoft.AspNetCore.Mvc;
using Smart_X_system.Models;
using Smart_X_system.Services;

namespace Smart_X_system.Controllers
{
    // Microsoft,(n.d)
    public class SensorsController : Controller
    {
        private readonly SensorApiService _sensorApiService;
        private readonly AttachmentApiService _attachmentApiService;

        public SensorsController(
            SensorApiService sensorApiService,
            AttachmentApiService attachmentApiService)
        {
            _sensorApiService = sensorApiService;
            _attachmentApiService = attachmentApiService;
        }

        // Microsoft,(n.d)
        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var sensors = await _sensorApiService.GetSensorsAsync();

            // Microsoft,(n.d)
            return View(sensors);
        }

        [HttpGet]
        public async Task<IActionResult> Details(string deviceId)
        {
            if (string.IsNullOrWhiteSpace(deviceId))
            {
                return RedirectToAction(nameof(Index));
            }

            var sensor =
                await _sensorApiService.GetSensorAsync(deviceId);

            if (sensor == null)
            {
                return NotFound();
            }

            var attachments =
                await _attachmentApiService
                    .GetAttachmentsAsync(deviceId);

            var model = new SensorDetailsViewModel
            {
                Sensor = sensor,
                Attachments = attachments
            };

            return View(model);
        }

        [HttpGet]
        public IActionResult Register()
        {
            return View();
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Register(Sensor sensor)
        {
            if (!ModelState.IsValid)
            {
                return View(sensor);
            }

            var registeredSensor =
                await _sensorApiService
                    .RegisterSensorAsync(sensor);

            if (registeredSensor == null)
            {
                ModelState.AddModelError(
                    "",
                    "The sensor could not be registered.");

                return View(sensor);
            }

            TempData["SuccessMessage"] =
                   $"{registeredSensor.Name} ({registeredSensor.DeviceId}) was registered successfully.";

            return RedirectToAction(nameof(Index));
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> UploadAttachment(
            string deviceId,
            IFormFile file)
        {
            if (string.IsNullOrWhiteSpace(deviceId))
            {
                return RedirectToAction(nameof(Index));
            }

            if (file == null || file.Length == 0)
            {
                TempData["ErrorMessage"] =
                    "Please select a file to upload.";

                return RedirectToAction(
                    nameof(Details),
                    new { deviceId });
            }

            var attachment =
                await _attachmentApiService
                    .UploadAttachmentAsync(deviceId, file);

            if (attachment == null)
            {
                TempData["ErrorMessage"] =
                    "The attachment could not be uploaded.";

                return RedirectToAction(
                    nameof(Details),
                    new { deviceId });
            }

            TempData["SuccessMessage"] =
                $"'{attachment.FileName}' was attached successfully.";

            return RedirectToAction(
                nameof(Details),
                new { deviceId });
        }

        [HttpGet]
        public async Task<IActionResult> DownloadAttachment(
            string deviceId,
            int id)
        {
            if (string.IsNullOrWhiteSpace(deviceId))
            {
                return RedirectToAction(nameof(Index));
            }

            var response =
                await _attachmentApiService
                    .DownloadAttachmentAsync(deviceId, id);

            if (!response.IsSuccessStatusCode)
            {
                return NotFound();
            }

            var fileBytes =
                await response.Content.ReadAsByteArrayAsync();

            var contentType =
                response.Content.Headers.ContentType?.ToString()
                ?? "application/octet-stream";

            var fileName =
                response.Content.Headers.ContentDisposition?
                    .FileNameStar
                ?? response.Content.Headers.ContentDisposition?
                    .FileName
                ?? "download";

            fileName = fileName.Trim('"');

            return File(
                fileBytes,
                contentType,
                fileName);
        }
    }
}


//Title: Overview of ASP.NET Core MVC
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/aspnet/core/mvc/overview?view=aspnetcore-10.0&utm_source=chatgpt.com