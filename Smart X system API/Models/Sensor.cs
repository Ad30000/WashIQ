using System.ComponentModel.DataAnnotations;

namespace Smart_X_system_API.Models
{
    public class Sensor
    {

        [Required(ErrorMessage = "Sensor name is required.")]
        [StringLength(80, ErrorMessage = "Sensor name cannot exceed 80 characters.")]
        public string Name { get; set; } = string.Empty;

        [Required]
        public string DeviceId { get; set; } = string.Empty;

        [Required]
        public string MacAddress { get; set; } = string.Empty;

        [Required]
        public string DeploymentLocation { get; set; } = string.Empty;

        [Required]
        public string Category { get; set; } = string.Empty;

        [Required]
        public string SensorType { get; set; } = string.Empty;

        public bool IsConnected { get; set; }

        public DateTime LastSeen { get; set; }
    }
}