using Microsoft.AspNetCore.Mvc;
using Smart_X_system.Models;
using Smart_X_system.Services;

namespace Smart_X_system.Controllers
{
    public class SensorsController : Controller
    {
        private readonly SensorApiService _sensorApiService;

        public SensorsController(SensorApiService sensorApiService)
        {
            _sensorApiService = sensorApiService;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            var sensors = await _sensorApiService.GetSensorsAsync();

            return View(sensors);
        }

        [HttpGet]
        public async Task<IActionResult> Details(string deviceId)
        {
            if (string.IsNullOrWhiteSpace(deviceId))
            {
                return RedirectToAction(nameof(Index));
            }

            var sensor = await _sensorApiService
                .GetSensorAsync(deviceId);

            if (sensor == null)
            {
                return NotFound();
            }

            return View(sensor);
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

            var registeredSensor = await _sensorApiService
                .RegisterSensorAsync(sensor);

            if (registeredSensor == null)
            {
                ModelState.AddModelError(
                    "",
                    "The sensor could not be registered.");

                return View(sensor);
            }

            TempData["SuccessMessage"] =
                $"Sensor {sensor.DeviceId} was registered successfully.";

            return RedirectToAction(nameof(Index));
        }
    }
}