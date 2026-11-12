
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

        // Princeton, (n.d) 
        public void Insert(Telemetry telemetry)
        {
            ArgumentNullException.ThrowIfNull(telemetry);

            lock (_sync)
            {
                if (_root == null)
                {
                    _root = new Node(telemetry.RecordedAt, telemetry);
                    return;
                }

                Node current = _root;

                while (true)
                {
                    if (telemetry.RecordedAt < current.Timestamp)
                    {
                        if (current.Left == null)
                        {
                            current.Left = new Node(
                                telemetry.RecordedAt,
                                telemetry);

                            return;
                        }

                        current = current.Left;
                    }
                    else if (telemetry.RecordedAt > current.Timestamp)
                    {
                        if (current.Right == null)
                        {
                            current.Right = new Node(
                                telemetry.RecordedAt,
                                telemetry);

                            return;
                        }

                        current = current.Right;
                    }
                    else
                    {
                        // Store records with identical timestamps together.
                        current.TelemetryRecords.Add(telemetry);
                        return;
                    }
                }
            }
        }

        // OpenDSA, (n.d) 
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
                var stack = new Stack<Node>();
                Node? current = _root;

                while (current != null || stack.Count > 0)
                {
                    while (current != null)
                    {
                        if (current.Timestamp >= start)
                        {
                            stack.Push(current);
                            current = current.Left;
                        }
                        else
                        {
                            // Ignore this node and its left subtree.
                            current = current.Right;
                        }
                    }

                    if (stack.Count == 0)
                    {
                        break;
                    }

                    current = stack.Pop();

                    if (current.Timestamp > end)
                    {
                        break;
                    }

                    // Inclusive date-range boundaries.
                    results.AddRange(current.TelemetryRecords);

                    current = current.Right;
                }

                return results;
            }
        }
    }
}

//Title: Binary Search Trees
//Author: Princeton
//Date: (n.d)
//Version: 1
//Availability: https://algs4.cs.princeton.edu/32bst/



//Title: Binary Search Trees
//Author: OpenDSA
//Date: (n.d)
//Version: 1
//Availability: https://opendsa.cs.vt.edu/ODSA/Books/CSC3280/html/BST.html 