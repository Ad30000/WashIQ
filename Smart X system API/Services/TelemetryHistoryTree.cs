
using Smart_X_system_API.Models;

namespace Smart_X_system_API.Services
{
    public class TelemetryHistoryTree
    {
        private class Node
        {
            public DateTime Timestamp { get; }
            public List<Telemetry> TelemetryRecords { get; } = new();

            public Node? Left { get; set; }
            public Node? Right { get; set; }

            public Node(DateTime timestamp, Telemetry telemetry)
            {
                Timestamp = timestamp;
                TelemetryRecords.Add(telemetry);
            }
        }

        private Node? _root;
        private readonly object _sync = new();

        public void Insert(Telemetry telemetry)
        {
            ArgumentNullException.ThrowIfNull(telemetry);

            lock (_sync)
            {
                _root = InsertRecursive(_root, telemetry);
            }
        }

        private static Node InsertRecursive(
            Node? node,
            Telemetry telemetry)
        {
            if (node == null)
            {
                return new Node(telemetry.RecordedAt, telemetry);
            }

            if (telemetry.RecordedAt < node.Timestamp)
            {
                node.Left = InsertRecursive(node.Left, telemetry);
            }
            else if (telemetry.RecordedAt > node.Timestamp)
            {
                node.Right = InsertRecursive(node.Right, telemetry);
            }
            else
            {
                // Multiple records can share the same timestamp.
                node.TelemetryRecords.Add(telemetry);
            }

            return node;
        }

        public List<Telemetry> GetByDateRange(
            DateTime start,
            DateTime end)
        {
            if (start > end)
            {
                throw new ArgumentException(
                    "Start date cannot be after end date.");
            }

            lock (_sync)
            {
                var results = new List<Telemetry>();

                SearchRange(_root, start, end, results);

                return results;
            }
        }

        private static void SearchRange(
            Node? node,
            DateTime start,
            DateTime end,
            List<Telemetry> results)
        {
            if (node == null)
            {
                return;
            }

            if (node.Timestamp > start)
            {
                SearchRange(node.Left, start, end, results);
            }

            if (node.Timestamp >= start &&
                node.Timestamp <= end)
            {
                results.AddRange(node.TelemetryRecords);
            }

            if (node.Timestamp < end)
            {
                SearchRange(node.Right, start, end, results);
            }
        }
    }
}
