using Microsoft.Extensions.DependencyInjection;
using Microsoft.UI.Xaml;
using WorkshopDiagnostics.Services;
using WorkshopDiagnostics.ViewModels;
using WorkshopDiagnostics.Views;

namespace WorkshopDiagnostics;

public partial class App : Application
{
    private Window? _window;

    public App()
    {
        InitializeComponent();

        Services = new ServiceCollection()
            .AddSingleton<IDiagnosticService, MockDiagnosticService>()
            .AddTransient<MainViewModel>()
            .AddTransient<MainWindow>()
            .BuildServiceProvider();
    }

    public static IServiceProvider Services { get; private set; } = null!;

    protected override void OnLaunched(LaunchActivatedEventArgs args)
    {
        _window = Services.GetRequiredService<MainWindow>();
        _window.Activate();
    }
}
