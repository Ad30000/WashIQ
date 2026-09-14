using Microsoft.AspNetCore.Mvc;
using Smart_X_system_API.Models;
using Smart_X_system_API.Services;

namespace Smart_X_system_API.Controllers
{
    [ApiController]
    [Route("api/[controller]")]
    public class ContextController : ControllerBase
    {
        private readonly RecommendationService
            _recommendationService;

        public ContextController(
            RecommendationService recommendationService)
        {
            _recommendationService =
                recommendationService;
        }

        [HttpGet("{deviceId}")]
        public IActionResult GetAssessmentInfo(
            string deviceId)
        {
            if (string.IsNullOrWhiteSpace(deviceId))
            {
                return BadRequest(new
                {
                    message = "Device ID is required."
                });
            }

            var assessmentInfo =
                _recommendationService
                    .GetAssessmentInfo(deviceId);

            if (assessmentInfo == null)
            {
                return NotFound(new
                {
                    message =
                        $"No telemetry found for {deviceId}."
                });
            }

            return Ok(assessmentInfo);
        }

        [HttpPost("assess")]
        public IActionResult Assess(
            ContextAssessment assessment)
        {
            if (!ModelState.IsValid)
            {
                return BadRequest(ModelState);
            }

            var recommendation =
                _recommendationService
                    .GenerateRecommendation(assessment);

            if (recommendation == null)
            {
                return NotFound(new
                {
                    message =
                        $"No telemetry found for {assessment.DeviceId}."
                });
            }

            return Ok(recommendation);
        }
    }
}