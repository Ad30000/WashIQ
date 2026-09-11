using Microsoft.AspNetCore.Mvc;
using Smart_X_system.Models;

namespace Smart_X_system.Controllers
{
    public class ContextController : Controller
    {
        [HttpGet]
        public IActionResult Assess(string deviceId)
        {
            if (string.IsNullOrWhiteSpace(deviceId))
            {
                return RedirectToAction("Index", "Telemetry");
            }

            var model = new ContextAssessmentViewModel
            {
                DeviceId = deviceId,
                AlertType = "High Vibration"
            };

            return View(model);
        }

        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Assess(ContextAssessmentViewModel model)
        {
            if (!ModelState.IsValid)
            {
                return View(model);
            }

            string recommendation;

            if (model.IsSpinning == "Yes" &&
                model.IsUnevenLoad == "Yes")
            {
                recommendation =
                    "High vibration is likely related to an uneven load during the spin cycle. Redistribute the clothing evenly and restart the spin cycle.";
            }
            else if (model.IsSpinning == "Yes" &&
                     model.IsUnevenLoad == "No")
            {
                recommendation =
                    "The washing machine is spinning but the load does not appear to be uneven. Check that the machine is level and inspect the drum or suspension if high vibration continues.";
            }
            else if (model.IsSpinning == "No")
            {
                recommendation =
                    "The high vibration reading was detected while the machine was not spinning. Monitor the next operating cycle and investigate further if the abnormal vibration continues.";
            }
            else
            {
                recommendation =
                    "Additional information is required. Monitor the washing machine during its next cycle and check the load if high vibration continues.";
            }

            TempData["Recommendation"] = recommendation;

            return RedirectToAction(
                nameof(Result),
                new
                {
                    deviceId = model.DeviceId,
                    alertType = model.AlertType
                });
        }

        [HttpGet]
        public IActionResult Result(string deviceId, string alertType)
        {
            ViewBag.DeviceId = deviceId;
            ViewBag.AlertType = alertType;

            return View();
        }
    }
}