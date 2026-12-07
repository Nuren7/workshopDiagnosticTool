using CommunityToolkit.Mvvm.ComponentModel;
using Microsoft.UI.Xaml.Media;
using WorkshopDiagnostics.Converters;

namespace WorkshopDiagnostics.Models;

#pragma warning disable MVVMTK0045
public partial class DiagnosticDevice : ObservableObject
{
    [ObservableProperty]
    private string id = string.Empty;

    [ObservableProperty]
    private string name = string.Empty;

    [ObservableProperty]
    private string category = string.Empty;

    [ObservableProperty]
    private DeviceStatus status;

    [ObservableProperty]
    private string firmwareVersion = string.Empty;

    [ObservableProperty]
    private DateTime lastSeen;

    public SolidColorBrush StatusBrush => StatusToColorConverter.GetBrush(Status);

    partial void OnStatusChanged(DeviceStatus value)
    {
        OnPropertyChanged(nameof(StatusBrush));
    }

    public string LastSeenDisplay => LastSeen.ToString("yyyy-MM-dd HH:mm:ss");

    public string IdCategoryDisplay => $"{Id} · {Category}";

    public string FirmwareAndLastSeenDisplay => $"Firmware {FirmwareVersion} · Seen {LastSeenDisplay}";
}
