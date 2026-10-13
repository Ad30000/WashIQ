using System.ComponentModel.DataAnnotations;

namespace Smart_X_system.Models
{
    public class Sensor
    {
        [Required(ErrorMessage = "Sensor name is required.")]
        [StringLength(80, ErrorMessage = "Sensor name cannot exceed 80 characters.")]
        [Display(Name = "Sensor Name")]
        public string Name { get; set; } = string.Empty;


        [Required(ErrorMessage = "Device ID is required.")]
        [Display(Name = "Device ID")]
        public string DeviceId { get; set; } = string.Empty;

        [Required(ErrorMessage = "MAC address is required.")]
        [Display(Name = "MAC Address")]
        [RegularExpression(
            @"^([0-9A-Fa-f]{2}:){5}[0-9A-Fa-f]{2}$",
            ErrorMessage = "Enter a valid MAC address, e.g. AA:BB:CC:DD:EE:01.")]
        public string MacAddress { get; set; } = string.Empty;

        [Required(ErrorMessage = "Deployment location is required.")]
        [Display(Name = "Deployment Location")]
        public string DeploymentLocation { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sensor category is required.")]
        [Display(Name = "Sensor Category")]
        public string Category { get; set; } = string.Empty;

        [Required(ErrorMessage = "Sensor type is required.")]
        [Display(Name = "Sensor Type")]
        public string SensorType { get; set; } = string.Empty;

        public bool IsConnected { get; set; } = true;

        public DateTime LastSeen { get; set; } = DateTime.UtcNow;
    }
}