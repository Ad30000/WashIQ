using System.ComponentModel.DataAnnotations;

namespace Smart_X_system_API.Models
{
    public class ContextAssessment
    {
        [Required]
        public string DeviceId { get; set; } = string.Empty;

        [Required]
        public string IsSpinning { get; set; } = string.Empty;

        [Required]
        public string IsUnevenLoad { get; set; } = string.Empty;
    }
}