using CheckEngine.Desktop.Views;
using CheckEngine.Shared.Dtos;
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

    public bool ShowCustomerForm(CustomerDto? customer)
    {
        var window = _serviceProvider.GetRequiredService<CustomerFormWindow>();

        if (customer is not null)
        {
            window.ViewModel.StartEditing(customer);
        }

        // ShowDialog czeka, aż okno się zamknie. Do tego czasu inne okna są zablokowane.
        return window.ShowDialog() == true;
    }
}
