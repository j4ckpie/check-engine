using CheckEngine.Desktop.Views;
using Microsoft.Extensions.DependencyInjection;

namespace CheckEngine.Desktop.Services;

// Jedyna klasa, która otwiera okna. Bierze je z kontenera DI, razem z ich ViewModelem.
public class NavigationService : INavigationService
{
    private readonly IServiceProvider _serviceProvider;

    public NavigationService(IServiceProvider serviceProvider)
    {
        _serviceProvider = serviceProvider;
    }

    public void ShowCustomersWindow()
    {
        var window = _serviceProvider.GetRequiredService<CustomersWindow>();
        window.Show();
    }
}
