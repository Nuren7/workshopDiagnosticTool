using WorkshopDiagnostics.Models;

namespace WorkshopDiagnostics.Services;

public sealed class MockDiagnosticService : IDiagnosticService
{
    private readonly List<DiagnosticDevice> _devices =
    [
        new DiagnosticDevice
        {
            Id = "OBD-001",
            Name = "OBD-II Scanner Pro",
            Category = "Vehicle Diagnostics",
            Status = DeviceStatus.Warning,
            FirmwareVersion = "v4.2.1",
            LastSeen = DateTime.Now.AddSeconds(-12)
        },
        new DiagnosticDevice
        {
            Id = "LIFT-002",
            Name = "Hydraulic Lift #2",
            Category = "Workshop Equipment",
            Status = DeviceStatus.Online,
            FirmwareVersion = "v2.8.0",
            LastSeen = DateTime.Now.AddSeconds(-4)
        },
        new DiagnosticDevice
        {
            Id = "BAT-003",
            Name = "Battery Analyzer X",
            Category = "Electrical Testing",
            Status = DeviceStatus.Error,
            FirmwareVersion = "v1.9.4",
            LastSeen = DateTime.Now.AddMinutes(-2)
        },
        new DiagnosticDevice
        {
            Id = "WB-004",
            Name = "Wheel Balancer Pro",
            Category = "Tire Service",
            Status = DeviceStatus.Offline,
            FirmwareVersion = "v3.1.7",
            LastSeen = DateTime.Now.AddMinutes(-18)
        }
    ];

    private readonly Dictionary<string, List<DiagnosticError>> _errors = new(StringComparer.Ordinal)
    {
        ["OBD-001"] =
        [
            new DiagnosticError
            {
                Timestamp = DateTime.Now.AddMinutes(-14),
                DeviceId = "OBD-001",
                ErrorCode = "P0420",
                Severity = "Warning",
                Message = "Catalyst system efficiency is below the expected threshold."
            },
            new DiagnosticError
            {
                Timestamp = DateTime.Now.AddMinutes(-8),
                DeviceId = "OBD-001",
                ErrorCode = "U0100",
                Severity = "Warning",
                Message = "Intermittent communication loss with the engine control module."
            }
        ],
        ["BAT-003"] =
        [
            new DiagnosticError
            {
                Timestamp = DateTime.Now.AddMinutes(-6),
                DeviceId = "BAT-003",
                ErrorCode = "BAT-LOW-V",
                Severity = "Error",
                Message = "Battery voltage dropped below the analyzer's safe operating range."
            }
        ]
    };

    private readonly string[] _simulatedMessages =
    [
        "A communication timeout occurred while reading the device.",
        "A sensor reading exceeded the configured safety limit.",
        "The device reported an unexpected hardware response."
    ];

    private int _nextSimulatedError;

    public async Task<List<DiagnosticDevice>> GetDevicesAsync()
    {
        await Task.Delay(TimeSpan.FromMilliseconds(650));
        return _devices;
    }

    public List<DiagnosticError> GetErrorsForDevice(string deviceId)
    {
        return _errors.TryGetValue(deviceId, out var errors)
            ? errors.OrderByDescending(error => error.Timestamp).ToList()
            : [];
    }

    public DiagnosticError SimulateNewError(string deviceId)
    {
        var error = new DiagnosticError
        {
            Timestamp = DateTime.Now,
            DeviceId = deviceId,
            ErrorCode = $"SIM-{DateTime.Now:HHmmss}",
            Severity = "Error",
            Message = _simulatedMessages[_nextSimulatedError++ % _simulatedMessages.Length]
        };

        if (!_errors.TryGetValue(deviceId, out var errors))
        {
            errors = [];
            _errors.Add(deviceId, errors);
        }

        errors.Add(error);
        return error;
    }

    public void ClearErrorsForDevice(string deviceId)
    {
        _errors.Remove(deviceId);
    }
}
