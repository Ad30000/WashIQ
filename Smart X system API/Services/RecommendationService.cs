using Smart_X_system_API.Models;

namespace Smart_X_system_API.Services
{
    public class RecommendationService
    {
        private readonly TelemetryService _telemetryService;

        public RecommendationService(TelemetryService telemetryService)
        {
            _telemetryService = telemetryService;
        }

        public ContextAssessmentInfo? GetAssessmentInfo(
            string deviceId)
        {
            var telemetry = _telemetryService
                .GetTelemetryByDevice(deviceId)
                .FirstOrDefault();

            if (telemetry == null)
            {
                return null;
            }

            return new ContextAssessmentInfo
            {
                DeviceId = deviceId,
                AlertType = DetermineAlertType(telemetry)
            };
        }

        public RecommendationResponse? GenerateRecommendation(
            ContextAssessment assessment)
        {
            var telemetry = _telemetryService
                .GetTelemetryByDevice(assessment.DeviceId)
                .FirstOrDefault();

            if (telemetry == null)
            {
                return null;
            }

            string alertType = DetermineAlertType(telemetry);

            string recommendation;

            if (alertType == "High Vibration")
            {
                recommendation =
                    GenerateVibrationRecommendation(assessment);
            }
            else
            {
                recommendation =
                    "No significant abnormal condition was detected. " +
                    "Continue monitoring the washing machine.";
            }

            return new RecommendationResponse
            {
                DeviceId = assessment.DeviceId,
                AlertType = alertType,
                Recommendation = recommendation
            };
        }

        private static string DetermineAlertType(
            Telemetry telemetry)
        {
            if (telemetry.Vibration.HasValue &&
                telemetry.Vibration.Value >= 4.0)
            {
                return "High Vibration";
            }

            return "Normal";
        }

        private static string GenerateVibrationRecommendation(
            ContextAssessment assessment)
        {
            if (assessment.IsSpinning == "Yes" &&
                assessment.IsUnevenLoad == "Yes")
            {
                return
                    "High vibration is likely related to an uneven load " +
                    "during the spin cycle. Redistribute the clothing " +
                    "evenly and restart the spin cycle.";
            }

            if (assessment.IsSpinning == "Yes" &&
                assessment.IsUnevenLoad == "No")
            {
                return
                    "The washing machine is spinning but the load does " +
                    "not appear to be uneven. Check that the machine is " +
                    "level and inspect the drum or suspension if high " +
                    "vibration continues.";
            }

            if (assessment.IsSpinning == "No")
            {
                return
                    "The high vibration reading was detected while the " +
                    "machine was not spinning. Monitor the next operating " +
                    "cycle and investigate further if the abnormal " +
                    "vibration continues.";
            }

            return
                "Additional information is required. Monitor the washing " +
                "machine during its next cycle and check the load if high " +
                "vibration continues.";
        }
    }
}