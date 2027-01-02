using CheckEngine.Shared.Dtos;

namespace CheckEngine.Desktop.Services;

// ViewModel nie zna okien, więc przez ten interfejs prosi o ich otwarcie.
public interface INavigationService
{
    void ShowCustomersWindow();

    // null oznacza nowego klienta. Zwraca true, gdy klient został zapisany.
    bool ShowCustomerForm(CustomerDto? customer);
}
