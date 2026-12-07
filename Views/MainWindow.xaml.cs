using Microsoft.UI.Xaml;
using WorkshopDiagnostics.ViewModels;

namespace WorkshopDiagnostics.Views;

public sealed partial class MainWindow : Window
{
    public MainWindow(MainViewModel viewModel)
    {
        ViewModel = viewModel;
        InitializeComponent();
        ViewModel.LoadDevicesCommand.Execute(null);
    }

    public MainViewModel ViewModel { get; }
}
