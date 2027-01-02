using System.Collections.ObjectModel;
using CheckEngine.Shared.Dtos;
using CheckEngine.Shared.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CheckEngine.Desktop.ViewModels;

// Stan i logika okna z klientami. Nie zna okna ani HTTP, korzysta tylko z ICustomerService.
public partial class CustomersViewModel : ObservableObject
{
    private readonly ICustomerService _customerService;

    public CustomersViewModel(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    // ObservableCollection sama mówi tabeli, że doszedł albo zniknął wiersz.
    public ObservableCollection<CustomerDto> Customers { get; } = [];

    // ObservableProperty: po zmianie wartości okno samo się odświeża.
    [ObservableProperty]
    public partial bool IsBusy { get; set; }

    [ObservableProperty]
    public partial string ErrorMessage { get; set; } = string.Empty;

    // RelayCommand tworzy z tej metody komendę LoadCustomersCommand dla przycisku.
    // Przycisk jest wyłączony, dopóki metoda się nie skończy.
    [RelayCommand]
    private async Task LoadCustomersAsync()
    {
        IsBusy = true;
        ErrorMessage = string.Empty;

        var response = await _customerService.GetCustomersAsync();

        IsBusy = false;

        if (!response.Success || response.Data is null)
        {
            // Np. "Brak połączenia z API...". Poprzednia lista zostaje na ekranie.
            ErrorMessage = response.Message;
            return;
        }

        Customers.Clear();

        foreach (var customer in response.Data)
        {
            Customers.Add(customer);
        }
    }
}
