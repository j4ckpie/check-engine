using System.Net.Http;
using System.Windows;
using CheckEngine.Desktop.Services;
using CheckEngine.Desktop.ViewModels;
using CheckEngine.Desktop.Views;
using CheckEngine.Shared;
using CheckEngine.Shared.Services;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Options;

namespace CheckEngine.Desktop;

// Punkt startowy aplikacji, odpowiednik Program.cs z API i MVC.
public partial class App : Application
{
    // Host trzyma ustawienia, logowanie i kontener DI.
    private readonly IHost _host;

    public App()
    {
        // appsettings.json leży obok pliku .exe, więc tam go szukamy.
        var builder = Host.CreateApplicationBuilder(new HostApplicationBuilderSettings
        {
            ContentRootPath = AppContext.BaseDirectory
        });

        // Wczytuje sekcję "AppSettings" z appsettings.json do klasy AppSettings.
        builder.Services.Configure<AppSettings>(builder.Configuration.GetSection(AppSettings.SectionName));

        // Te same klienty HTTP co w MVC. AddHttpClient rejestruje je jako Transient.
        builder.Services.AddHttpClient<ICustomerService, CustomerHttpService>(ConfigureApiClient);
        builder.Services.AddHttpClient<IVehicleService, VehicleHttpService>(ConfigureApiClient);
        builder.Services.AddHttpClient<IRepairTaskService, RepairTaskHttpService>(ConfigureApiClient);
        builder.Services.AddHttpClient<IRepairOrderService, RepairOrderHttpService>(ConfigureApiClient);

        // Singleton: niczego nie pamiętają, wystarczy po jednym na całą aplikację.
        builder.Services.AddSingleton<INavigationService, NavigationService>();
        builder.Services.AddSingleton<IMessageDialogService, MessageDialogService>();

        // Transient: zamkniętego okna nie da się otworzyć drugi raz, trzeba utworzyć nowe.
        // Każde okno dostaje też nowy ViewModel.
        builder.Services.AddTransient<MainWindow>();
        builder.Services.AddTransient<MainViewModel>();
        builder.Services.AddTransient<CustomersWindow>();
        builder.Services.AddTransient<CustomersViewModel>();
        builder.Services.AddTransient<CustomerFormWindow>();
        builder.Services.AddTransient<CustomerFormViewModel>();

        _host = builder.Build();
    }

    // Uruchamia się na starcie aplikacji (Startup w App.xaml).
    private void OnStartup(object sender, StartupEventArgs e)
    {
        // Prosimy kontener o okno, zamiast pisać new MainWindow().
        var mainWindow = _host.Services.GetRequiredService<MainWindow>();
        mainWindow.Show();
    }

    // Uruchamia się przy zamykaniu aplikacji (Exit w App.xaml).
    private void OnExit(object sender, ExitEventArgs e)
    {
        _host.Dispose();
    }

    // Ustawia adres API i limit czasu, wspólne dla wszystkich serwisów.
    private static void ConfigureApiClient(IServiceProvider services, HttpClient httpClient)
    {
        var settings = services.GetRequiredService<IOptions<AppSettings>>().Value;

        httpClient.BaseAddress = new Uri(settings.ApiBaseUrl);
        httpClient.Timeout = TimeSpan.FromSeconds(settings.ApiTimeoutSeconds);
    }
}
