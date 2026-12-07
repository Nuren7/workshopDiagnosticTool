using WorkshopDiagnostics.Models;

namespace WorkshopDiagnostics.Services;

public interface IDiagnosticService
{
    Task<List<DiagnosticDevice>> GetDevicesAsync();

    List<DiagnosticError> GetErrorsForDevice(string deviceId);

    DiagnosticError SimulateNewError(string deviceId);

    void ClearErrorsForDevice(string deviceId);
}
