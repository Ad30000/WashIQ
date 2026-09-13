namespace Smart_X_system.Models
{
    public class SensorDetailsViewModel
    {
        public Sensor Sensor { get; set; } = new Sensor();

        public List<SensorAttachment> Attachments { get; set; } = new();
    }
}