using Microsoft.AspNetCore.Mvc;
using Smart_X_system.Models;
using Smart_X_system.Services;

namespace Smart_X_system.Controllers
{
    // Microsoft,(n.d)
    public class ContextController : Controller
    {
        // Microsoft,(n.d)
        private readonly ContextApiService _contextApiService;

        public ContextController(
            ContextApiService contextApiService)
        {
            _contextApiService = contextApiService;
        }

        [HttpGet]
        public async Task<IActionResult> Assess(
            string deviceId)
        {
            if (string.IsNullOrWhiteSpace(deviceId))
            {
                return RedirectToAction(
                    "Index",
                    "Telemetry");
            }

            var assessmentInfo =
                await _contextApiService
                    .GetAssessmentInfoAsync(deviceId);

            if (assessmentInfo == null)
            {
                return NotFound();
            }

            var model = new ContextAssessmentViewModel
            {
                DeviceId = assessmentInfo.DeviceId,
                AlertType = assessmentInfo.AlertType
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public async Task<IActionResult> Assess(
            ContextAssessmentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            var recommendation =
                await _contextApiService
                    .AssessContextAsync(model);

            if (recommendation == null)
            {
                ModelState.AddModelError(
                    "",
                    "The recommendation could not be generated. " +
                    "Please try again.");

                return View(model);
            }

            TempData["DeviceId"] =
                recommendation.DeviceId;

            TempData["AlertType"] =
                recommendation.AlertType;

            TempData["Recommendation"] =
                recommendation.Recommendation;

            return RedirectToAction(nameof(Result));
        }

        [HttpGet]
        public IActionResult Result()
        {
            ViewBag.DeviceId =
                TempData["DeviceId"];

            ViewBag.AlertType =
                TempData["AlertType"];

            ViewBag.Recommendation =
                TempData["Recommendation"];

            return View();
        }
    }
}


//Title: Overview of ASP.NET Core MVC
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/aspnet/core/mvc/overview?view=aspnetcore-10.0&utm_source=chatgpt.com
