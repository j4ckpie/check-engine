namespace CheckEngine.Desktop.Services;

// ViewModel nie zna okien, więc przez ten interfejs prosi o ich otwarcie.
public interface INavigationService
{
    void ShowCustomersWindow();
}
