
namespace Smart_X_system.DTOs;

public class CommandAlertDto
{
    public string DeviceId { get; set; } = string.Empty;

    public string Message { get; set; } = string.Empty;

    public string Severity { get; set; } = string.Empty;

    public DateTime RecordedAt { get; set; }

    public bool IsActive { get; set; }
}

