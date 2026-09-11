using System.ComponentModel.DataAnnotations;

namespace Smart_X_system.Models
{
    public class ContextAssessmentViewModel
    {
        public string DeviceId { get; set; } = string.Empty;

        public string AlertType { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please indicate whether the washing machine is spinning.")]
        [Display(Name = "Is the washing machine currently spinning?")]
        public string IsSpinning { get; set; } = string.Empty;

        [Required(ErrorMessage = "Please indicate whether the load is unusually large or uneven.")]
        [Display(Name = "Is the current load unusually large or uneven?")]
        public string IsUnevenLoad { get; set; } = string.Empty;
    }
}
