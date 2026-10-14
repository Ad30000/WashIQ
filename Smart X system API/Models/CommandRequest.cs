
using System.ComponentModel.DataAnnotations;

namespace Smart_X_system_API.Models
{
    public class CommandRequest
    {
        [Required]
        public string DeviceId { get; set; } = string.Empty;

        [Required]
        public string Command { get; set; } = string.Empty;
    }
}
