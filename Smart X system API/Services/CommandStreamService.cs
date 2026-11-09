
using Smart_X_system_API.Models;
using Microsoft.Extensions.Logging;

namespace Smart_X_system_API.Services
{
    public class CommandStreamService
    {
        private readonly object _sync = new();

        private readonly SensorService _sensorService;
        private readonly TelemetryService _telemetryService;

        // Microsoft,(n.d)
        // Standard FIFO processing.
        private readonly Queue<Telemetry> _telemetryQueue = new();

        // Microsoft,(n.d)
        // Smaller priority values are processed first.
        private readonly PriorityQueue<DeviceAlert, int>
            _priorityAlerts = new();

        // Microsoft,(n.d)
        // Most recent command is the first one available to undo.
        private readonly Stack<CommandRecord> _undoStack = new();

        // Microsoft,(n.d)
        // Fast device lookup.
        private readonly Dictionary<string, Sensor> _devices =
            new(StringComparer.OrdinalIgnoreCase);

        // Microsoft,(n.d)
        // Simulated operational states.
        private readonly Dictionary<string, string> _deviceStates =
            new(StringComparer.OrdinalIgnoreCase);

        // Microsoft,(n.d)
        // Timestamp-ordered telemetry history.
        private readonly SortedDictionary<DateTime, List<Telemetry>>
            _telemetryHistory = new();

        // Microsoft,(n.d)
        // Prevent duplicate active alerts.
        private readonly HashSet<string> _activeAlertKeys =
            new(StringComparer.OrdinalIgnoreCase);

        // Microsoft,(n.d)
        private readonly List<DeviceAlert> _alertHistory = new();

        // Microsoft,(n.d)
        private readonly List<CommandRecord> _commandHistory = new();


        // Microsoft,(n.d)
        private readonly List<string> _telemetryProcessingOrder = new();

        // Microsoft,(n.d)
        private readonly List<string> _alertProcessingOrder = new();

        private readonly ILogger<CommandStreamService> _logger;

        // Microsoft,(n.d)
        public CommandStreamService(
    SensorService sensorService,
    TelemetryService telemetryService,
    ILogger<CommandStreamService> logger)
        {
            _sensorService = sensorService;
            _telemetryService = telemetryService;
            _logger = logger;

            foreach (var sensor in _sensorService.GetAllSensors())
            {
                _devices[sensor.DeviceId] = sensor;
                _deviceStates[sensor.DeviceId] = "Off";
            }
        }

        public List<Sensor> GetDevices()
        {
            lock (_sync)
            {
                return _sensorService.GetAllSensors();
            }
        }

        // Microsoft,(n.d)
        public List<Telemetry> GetTelemetryHistory()
        {
            lock (_sync)
            {
                return _telemetryHistory
                    .Reverse()
                    .SelectMany(entry => entry.Value)
                    .ToList();
            }
        }

        // Microsoft,(n.d)
        public List<DeviceAlert> GetAlerts()
        {
            lock (_sync)
            {
                return _alertHistory
                    .OrderBy(alert =>
                        alert.Severity == "Critical" ? 0 : 1)
                    .ThenByDescending(alert => alert.RecordedAt)
                    .ToList();
            }
        }


        // Microsoft,(n.d)
        public List<AutomatedInsight> GetAutomatedInsights()
        {
            lock (_sync)
            {
                var insights = new List<AutomatedInsight>();

                // Suggest action for devices with active critical alerts.
                foreach (var alert in _alertHistory.Where(alert =>
                    alert.IsActive &&
                    alert.Severity == "Critical"))
                {
                    insights.Add(new AutomatedInsight
                    {
                        DeviceId = alert.DeviceId,
                        Title = "Device disconnected",
                        Message = alert.Message,
                        Severity = "Critical",
                        RecommendedAction =
                            "Check the device's power supply and network connection.",
                        Reason =
                            "The device currently has an active critical alert."
                    });
                }

                // Analyse recent telemetry for repeated high vibration.
                var recentTelemetry = _telemetryHistory
                    .Reverse()
                    .SelectMany(entry => entry.Value)
                    .Take(100)
                    .ToList();

                var repeatedVibrationDevices = recentTelemetry
                    .Where(telemetry =>
                        telemetry.IsConnected &&
                        telemetry.Vibration.HasValue &&
                        telemetry.Vibration.Value >= 4.0)
                    .GroupBy(telemetry => telemetry.DeviceId)
                    .Where(group => group.Count() >= 2);

                foreach (var deviceGroup in repeatedVibrationDevices)
                {
                    // Avoid duplicating an insight already generated
                    // for a device with a critical alert.
                    if (insights.Any(insight =>
                        insight.DeviceId.Equals(
                            deviceGroup.Key,
                            StringComparison.OrdinalIgnoreCase) &&
                        insight.Severity == "Critical"))
                    {
                        continue;
                    }

                    insights.Add(new AutomatedInsight
                    {
                        DeviceId = deviceGroup.Key,
                        Title = "Repeated high vibration",
                        Message =
                            $"Device {deviceGroup.Key} has reported " +
                            $"{deviceGroup.Count()} high-vibration readings " +
                            "in the recent telemetry history.",
                        Severity = "Warning",
                        RecommendedAction =
                            "Inspect the machine's balance, mounting and vibration source.",
                        Reason =
                            "At least two connected-device readings had vibration " +
                            "values of 4.0 or higher."
                    });
                }



                // Analyse command history for repeated commands.
                var repeatedCommandPatterns = _commandHistory
                    .GroupBy(command => new
                    {
                        command.DeviceId,
                        command.Command
                    })
                    .Where(group => group.Count() >= 3);

                foreach (var commandGroup in repeatedCommandPatterns)
                {
                    // Identify the specific device and command pattern.
                    bool insightAlreadyExists = insights.Any(insight =>
                        insight.DeviceId.Equals(
                            commandGroup.Key.DeviceId,
                            StringComparison.OrdinalIgnoreCase) &&
                        insight.Title == "Repeated command pattern" &&
                        insight.Message.Contains(
                            commandGroup.Key.Command,
                            StringComparison.OrdinalIgnoreCase));

                    if (insightAlreadyExists)
                    {
                        continue;
                    }

                    insights.Add(new AutomatedInsight
                    {
                        DeviceId = commandGroup.Key.DeviceId,
                        Title = "Repeated command pattern",
                        Message =
                            $"Command {commandGroup.Key.Command} has been " +
                            $"issued {commandGroup.Count()} times to this device.",
                        Severity = "Info",
                        RecommendedAction =
                            "Review the device state and command history to " +
                            "confirm that repeated commands are intentional.",
                        Reason =
                            "Historical command records contain at least three " +
                            "instances of the same command for this device."
                    });
                }


                // Detect commands repeated rapidly within 60 seconds.
                var rapidCommandPatterns = _commandHistory
                    .Where(command => !command.IsUndone)
                    .GroupBy(command => new
                    {
                        command.DeviceId,
                        command.Command
                    });

                foreach (var commandGroup in rapidCommandPatterns)
                {
                    var orderedCommands = commandGroup
                        .OrderBy(command => command.RecordedAt)
                        .ToList();

                    for (int i = 0; i <= orderedCommands.Count - 3; i++)
                    {
                        var windowStart = orderedCommands[i].RecordedAt;
                        var windowEnd = orderedCommands[i + 2].RecordedAt;

                        if ((windowEnd - windowStart).TotalSeconds > 60)
                        {
                            continue;
                        }

                        bool insightAlreadyExists = insights.Any(insight =>
                            insight.DeviceId.Equals(
                                commandGroup.Key.DeviceId,
                                StringComparison.OrdinalIgnoreCase) &&
                            insight.Title == "Rapid repeated command pattern" &&
                            insight.Message.Contains(
                                commandGroup.Key.Command,
                                StringComparison.OrdinalIgnoreCase));

                        if (!insightAlreadyExists)
                        {
                            insights.Add(new AutomatedInsight
                            {
                                DeviceId = commandGroup.Key.DeviceId,
                                Title = "Rapid repeated command pattern",
                                Message =
                                    $"Command {commandGroup.Key.Command} was issued " +
                                    "at least 3 times within 60 seconds.",
                                Severity = "Warning",
                                RecommendedAction =
                                    "Review the recent command history and device state " +
                                    "to determine whether these rapid commands were intentional.",
                                Reason =
                                    "At least three non-undone commands of the same type " +
                                    "were recorded within a 60-second window."
                            });
                        }

                        // One rapid-pattern insight per device and command type.
                        break;
                    }
                }




                return insights;
            }
        }


        public List<CommandRecord> GetCommandHistory()
        {
            lock (_sync)
            {
                return _commandHistory
                    .OrderByDescending(command => command.RecordedAt)
                    .ToList();
            }
        }

        // Microsoft,(n.d)
        public Dictionary<string, string> GetDeviceStates()
        {
            lock (_sync)
            {
                return new Dictionary<string, string>(
                    _deviceStates,
                    StringComparer.OrdinalIgnoreCase);
            }
        }


        public Telemetry ProcessIncomingTelemetry(Telemetry incoming)
        {

            if (incoming == null)
            {
                throw new ArgumentNullException(nameof(incoming));
            }

            try
            {
                lock (_sync)
                {
                    _telemetryQueue.Enqueue(incoming);

                    Telemetry? processed = null;

                    while (_telemetryQueue.Count > 0)
                    {
                        var item = _telemetryQueue.Dequeue();

                        processed = _telemetryService.AddTelemetry(item);

                        _telemetryProcessingOrder.Add(
                            $"{processed.Id}: {processed.DeviceId}");

                        var timestamp = processed.RecordedAt;

                        while (_telemetryHistory.ContainsKey(timestamp))
                        {
                            timestamp = timestamp.AddTicks(1);
                        }

                        _telemetryHistory[timestamp] =
                            new List<Telemetry> { processed };

                        UpdateAlerts(processed);
                    }

                    ProcessPendingAlerts();

                    return processed!;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "An error occurred while processing incoming telemetry.");

                throw;
            }
        }




        public List<Telemetry> ProcessIncomingTelemetryBatch(
            IEnumerable<Telemetry> incomingItems)
        {
            if (incomingItems == null)
            {
                throw new ArgumentNullException(nameof(incomingItems));
            }

            try
            {
                lock (_sync)
                {
                    var items = incomingItems.ToList();

                    if (items.Count == 0)
                    {
                        return new List<Telemetry>();
                    }

                    foreach (var item in items)
                    {
                        _telemetryQueue.Enqueue(item);
                    }

                    var processedItems = new List<Telemetry>();

                    // Process all telemetry in FIFO order before processing alerts.
                    while (_telemetryQueue.Count > 0)
                    {
                        var item = _telemetryQueue.Dequeue();

                        var processed = _telemetryService.AddTelemetry(item);
                        processedItems.Add(processed);

                        _telemetryProcessingOrder.Add(
                            $"{processed.Id}: {processed.DeviceId}");

                        var timestamp = processed.RecordedAt;

                        while (_telemetryHistory.ContainsKey(timestamp))
                        {
                            timestamp = timestamp.AddTicks(1);
                        }

                        _telemetryHistory[timestamp] =
                            new List<Telemetry> { processed };

                        UpdateAlerts(processed);
                    }

                    // Multiple alerts can now compete for priority.
                    ProcessPendingAlerts();

                    return processedItems;
                }
            }
            catch (Exception ex)
            {
                _logger.LogError(
                    ex,
                    "An error occurred while processing a batch of telemetry records.");

                throw;
            }
        }


        public List<string> GetAlertProcessingOrder()
        {
            lock (_sync)
            {
                return _alertProcessingOrder.ToList();
            }
        }


        public List<string> GetTelemetryProcessingOrder()
        {
            lock (_sync)
            {
                return _telemetryProcessingOrder.ToList();
            }
        }



        private void UpdateAlerts(Telemetry telemetry)
        {
            var isDisconnected = !telemetry.IsConnected;
            var isWarning = telemetry.Status == "Warning";

            var keysToClear = new[]
            {
                $"{telemetry.DeviceId}:Critical",
                $"{telemetry.DeviceId}:Warning"
            };

            // Clear active alerts when the device recovers.
            if (!isDisconnected && !isWarning)
            {
                foreach (var alertKey in keysToClear)
                {
                    _activeAlertKeys.Remove(alertKey);
                }

                foreach (var historicalAlert in _alertHistory.Where(item =>
                    item.DeviceId.Equals(
                        telemetry.DeviceId,
                        StringComparison.OrdinalIgnoreCase)
                    && item.IsActive))
                {
                    historicalAlert.IsActive = false;
                }

                return;
            }

            var severity = isDisconnected ? "Critical" : "Warning";
            var activeAlertKey = $"{telemetry.DeviceId}:{severity}";

            // Avoid creating duplicate active alerts.
            if (!_activeAlertKeys.Add(activeAlertKey))
            {
                return;
            }

            var newAlert = new DeviceAlert
            {
                DeviceId = telemetry.DeviceId,
                Severity = severity,
                Message = isDisconnected
                    ? $"Device {telemetry.DeviceId} is disconnected."
                    : $"Device {telemetry.DeviceId} has abnormal vibration.",
                RecordedAt = DateTime.UtcNow,
                IsActive = true
            };

            // Lower numbers represent higher priority.
            _priorityAlerts.Enqueue(
                newAlert,
                severity == "Critical" ? 0 : 1);
        }

        private void ProcessPendingAlerts()
        {
            while (_priorityAlerts.Count > 0)
            {
                var processedAlert = _priorityAlerts.Dequeue();

                _alertHistory.Add(processedAlert);

                _alertProcessingOrder.Add(
                    $"{processedAlert.Severity}: {processedAlert.DeviceId}");
            }
        }

        public CommandRecord IssueCommand(CommandRequest request)
        {
            lock (_sync)
            {
                if (!_devices.ContainsKey(request.DeviceId))
                {
                    throw new KeyNotFoundException(
                        $"Device {request.DeviceId} is not registered.");
                }

                var newState = request.Command switch
                {
                    "StartPump" => "On",
                    "StopPump" => "Off",
                    "TurnRelayOn" => "On",
                    "TurnRelayOff" => "Off",
                    "OpenValve" => "Open",
                    "CloseValve" => "Closed",
                    _ => throw new ArgumentException(
                        "Unsupported command.")
                };

                var previousState =
                    _deviceStates[request.DeviceId];

                var record = new CommandRecord
                {
                    DeviceId = request.DeviceId,
                    Command = request.Command,
                    PreviousState = previousState,
                    NewState = newState,
                    RecordedAt = DateTime.UtcNow
                };

                _deviceStates[request.DeviceId] = newState;
                _undoStack.Push(record);
                _commandHistory.Add(record);

                return record;
            }
        }

        public CommandRecord UndoLastCommand()
        {
            lock (_sync)
            {
                if (_undoStack.Count == 0)
                {
                    throw new InvalidOperationException(
                        "There are no commands available to undo.");
                }

                var record = _undoStack.Pop();

                _deviceStates[record.DeviceId] =
                    record.PreviousState;

                record.IsUndone = true;

                return record;
            }
        }
    }
}

//Title: Queue<T> Class
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.queue-1


//Title: PriorityQueue<TElement,TPriority> Class
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.priorityqueue-2


//Title:  Stack<T> Class
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.stack-1 


//Title:  Dictionary<TKey,TValue> Class
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.dictionary-2


//Title:  HashSet<T> Class
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.hashset-1


//Title:  SortedDictionary<TKey,TValue> Class
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.sorteddictionary-2


//Title: Create web APIs with ASP.NET Core
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/aspnet/core/web-api/ 



//Title:  Stack<T> Class
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/dotnet/api/system.collections.generic.stack-1 



//Title:  LINQ (Language Integrated Query)
//Author: Microsoft
//Date: (n.d)
//Version: 1
//Availability: https://learn.microsoft.com/en-us/dotnet/csharp/linq/