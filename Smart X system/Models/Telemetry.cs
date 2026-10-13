using System.ComponentModel.DataAnnotations;

namespace Smart_X_system.Models
{
    public class Telemetry
    {
        public int Id { get; set; }

        [Display(Name = "Sensor Name")]
        public string SensorName { get; set; } = string.Empty;

        [Required]
        [Display(Name = "Device ID")]
        public string DeviceId { get; set; } = string.Empty;

        [Display(Name = "Temperature")]
        public double? Temperature { get; set; }

        [Display(Name = "Water Level")]
        public double? WaterLevel { get; set; }

        [Display(Name = "Vibration")]
        public double? Vibration { get; set; }

        [Display(Name = "Connection Status")]
        public bool IsConnected { get; set; }

        [Display(Name = "Recorded At")]
        public DateTime RecordedAt { get; set; }

        public string Status { get; set; } = "Normal";
    }
}
