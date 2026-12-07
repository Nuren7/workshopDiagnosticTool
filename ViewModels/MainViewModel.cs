using System.Collections.ObjectModel;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using Microsoft.UI.Xaml;
using Microsoft.UI.Xaml.Media;
using WorkshopDiagnostics.Converters;
using WorkshopDiagnostics.Models;
using WorkshopDiagnostics.Services;

namespace WorkshopDiagnostics.ViewModels;

#pragma warning disable MVVMTK0045
public partial class MainViewModel : ObservableObject
{
    private readonly IDiagnosticService _diagnosticService;

    public MainViewModel(IDiagnosticService diagnosticService)
    {
        _diagnosticService = diagnosticService;
    }

    [ObservableProperty]
    private ObservableCollection<DiagnosticDevice> devices = [];

    [ObservableProperty]
    private ObservableCollection<DiagnosticError> selectedDeviceErrors = [];

    [ObservableProperty]
    private DiagnosticDevice? selectedDevice;

    [ObservableProperty]
    private bool isLoading;

    public bool HasSelectedDevice => SelectedDevice is not null;

    public bool HasNoSelectedDeviceErrors => SelectedDeviceErrors.Count == 0;

    public Visibility EmptyErrorsVisibility =>
        HasNoSelectedDeviceErrors ? Visibility.Visible : Visibility.Collapsed;

    public Visibility LoadingVisibility =>
        IsLoading ? Visibility.Visible : Visibility.Collapsed;

    public string SelectedDeviceName => SelectedDevice?.Name ?? "Select a device";

    public string SelectedDeviceId => SelectedDevice?.Id ?? "Choose a connected device to view its diagnostics.";

    public string SelectedDeviceCategory => SelectedDevice?.Category ?? "No category selected";

    public string SelectedDeviceFirmware => SelectedDevice?.FirmwareVersion ?? "—";

    public string SelectedDeviceLastSeen => SelectedDevice?.LastSeenDisplay ?? "—";

    public string SelectedDeviceStatus => SelectedDevice?.Status.ToString() ?? "No device selected";

    public SolidColorBrush SelectedDeviceStatusBrush =>
        SelectedDevice?.StatusBrush ?? StatusToColorConverter.GetBrush(DeviceStatus.Offline);

    partial void OnSelectedDeviceChanged(DiagnosticDevice? value)
    {
        SelectedDeviceErrors.Clear();
        if (value is not null)
        {
            foreach (var error in _diagnosticService.GetErrorsForDevice(value.Id))
            {
                SelectedDeviceErrors.Add(error);
            }
        }

        OnPropertyChanged(nameof(HasSelectedDevice));
        OnPropertyChanged(nameof(HasNoSelectedDeviceErrors));
        OnPropertyChanged(nameof(EmptyErrorsVisibility));
        OnPropertyChanged(nameof(SelectedDeviceName));
        OnPropertyChanged(nameof(SelectedDeviceId));
        OnPropertyChanged(nameof(SelectedDeviceCategory));
        OnPropertyChanged(nameof(SelectedDeviceFirmware));
        OnPropertyChanged(nameof(SelectedDeviceLastSeen));
        OnPropertyChanged(nameof(SelectedDeviceStatus));
        OnPropertyChanged(nameof(SelectedDeviceStatusBrush));
    }

    partial void OnIsLoadingChanged(bool value)
    {
        OnPropertyChanged(nameof(LoadingVisibility));
    }

    [RelayCommand]
    private async Task LoadDevicesAsync()
    {
        IsLoading = true;
        try
        {
            var devices = await _diagnosticService.GetDevicesAsync();
            Devices.Clear();
            foreach (var device in devices)
            {
                Devices.Add(device);
            }

            SelectedDevice = Devices.FirstOrDefault();
        }
        finally
        {
            IsLoading = false;
        }
    }

    [RelayCommand]
    private void SimulateError()
    {
        if (SelectedDevice is not { } device)
        {
            return;
        }

        _diagnosticService.SimulateNewError(device.Id);
        device.Status = DeviceStatus.Error;
        OnPropertyChanged(nameof(SelectedDeviceStatus));
        OnPropertyChanged(nameof(SelectedDeviceStatusBrush));

        SelectedDeviceErrors.Clear();
        foreach (var error in _diagnosticService.GetErrorsForDevice(device.Id))
        {
            SelectedDeviceErrors.Add(error);
        }

        OnPropertyChanged(nameof(HasNoSelectedDeviceErrors));
        OnPropertyChanged(nameof(EmptyErrorsVisibility));
    }

    [RelayCommand]
    private void ClearErrors()
    {
        if (SelectedDevice is not { } device)
        {
            return;
        }

        _diagnosticService.ClearErrorsForDevice(device.Id);
        SelectedDeviceErrors.Clear();
        device.Status = DeviceStatus.Online;
        OnPropertyChanged(nameof(HasNoSelectedDeviceErrors));
        OnPropertyChanged(nameof(EmptyErrorsVisibility));
        OnPropertyChanged(nameof(SelectedDeviceStatus));
        OnPropertyChanged(nameof(SelectedDeviceStatusBrush));
    }
}
