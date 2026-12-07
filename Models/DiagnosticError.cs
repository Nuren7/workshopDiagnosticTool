namespace WorkshopDiagnostics.Models;

public sealed class DiagnosticError
{
    public DateTime Timestamp { get; init; }

    public string DeviceId { get; init; } = string.Empty;

    public string ErrorCode { get; init; } = string.Empty;

    public string Severity { get; init; } = string.Empty;

    public string Message { get; init; } = string.Empty;

    public string TimestampDisplay => Timestamp.ToString("yyyy-MM-dd HH:mm:ss");
}
