using Microsoft.UI.Xaml;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using AzureDevOpsBoardsApp.Services;
using AzureDevOpsBoardsApp.ViewModels;

namespace AzureDevOpsBoardsApp;

/// <summary>
/// Provides application-specific behavior to supplement the default Application class.
/// </summary>
public partial class App : Application
{
    private Window? _window;
    private readonly IHost _host;

    /// <summary>
    /// Initializes the singleton application object.
    /// </summary>
    public App()
    {
        this.InitializeComponent();
        
        // Configure dependency injection
        _host = Host.CreateDefaultBuilder()
            .ConfigureServices(ConfigureServices)
            .Build();
    }

    /// <summary>
    /// Configure application services for dependency injection
    /// </summary>
    private static void ConfigureServices(IServiceCollection services)
    {
        // Register HttpClient
        services.AddHttpClient<AzureDevOpsService>();
        
        // Register services
        services.AddSingleton<AzureDevOpsService>();
        services.AddSingleton<SettingsService>();
        
        // Register ViewModels
        services.AddTransient<MainViewModel>();
        services.AddTransient<WorkItemListViewModel>();
        services.AddTransient<WorkItemDetailViewModel>();
        services.AddTransient<AuthenticationViewModel>();
    }

    /// <summary>
    /// Get a service from the dependency injection container
    /// </summary>
    public T GetService<T>() where T : class
    {
        return _host.Services.GetRequiredService<T>();
    }

    /// <summary>
    /// Invoked when the application is launched.
    /// </summary>
    /// <param name="args">Details about the launch request and process.</param>
    protected override void OnLaunched(Microsoft.UI.Xaml.LaunchActivatedEventArgs args)
    {
        _window = new MainWindow();
        _window.Activate();
    }
}
