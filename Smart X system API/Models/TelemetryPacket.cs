namespace Smart_X_system_API.Models
{
    // Microsoft,(n.d)
    public class TelemetryPacket<T>
    {
        public string DeviceId { get; set; } = string.Empty;

        public string MetricType { get; set; } = string.Empty;

        public T Value { get; set; } = default!;

        public DateTime RecordedAt { get; set; }

        public Func<T, T, T> Aggregator { get; set; }

            = (first, second) => first;

        public TelemetryPacket()
        {
        }

        // Microsoft,(n.d)
        public TelemetryPacket(
            string deviceId,
            string metricType,
            T value,
            Func<T, T, T>? aggregator = null)
        {
            DeviceId = deviceId;
            MetricType = metricType;
            Value = value;
            RecordedAt = DateTime.UtcNow;

            if (aggregator != null)
            {
                Aggregator = aggregator;
            }
        }

        // Microsoft,(n.d)
        public static TelemetryPacket<T> operator +(
            TelemetryPacket<T> left,
            TelemetryPacket<T> right)
        {
            if (!left.DeviceId.Equals(
                    right.DeviceId,
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Telemetry packets must belong to the same device.");
            }

            if (!left.MetricType.Equals(
                    right.MetricType,
                    StringComparison.OrdinalIgnoreCase))
            {
                throw new InvalidOperationException(
                    "Telemetry packets must contain the same metric type.");
            }

            return new TelemetryPacket<T>
            {
                DeviceId = left.DeviceId,
                MetricType = left.MetricType,
                Value = left.Aggregator(
                    left.Value,
                    right.Value),
                RecordedAt = right.RecordedAt,
                Aggregator = left.Aggregator
            };
        }
    }
}


//Title: Generic types and methods
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/dotnet/csharp/fundamentals/types/generics?utm_source=chatgpt.com


//Title: Operator overloading - predefined unary, arithmetic, equality, and comparison operators
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://chatgpt.com/g/g-p-6a904313d0c881918eea4a1daf769efa/c/6aa26320-a85c-83ea-8b7c-9a86ed2e481d