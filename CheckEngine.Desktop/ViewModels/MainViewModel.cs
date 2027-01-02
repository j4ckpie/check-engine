using CheckEngine.Desktop.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CheckEngine.Desktop.ViewModels;

// Logika okna głównego: każdy przycisk otwiera jedno okno.
public partial class MainViewModel : ObservableObject
{
    private readonly INavigationService _navigationService;

    public MainViewModel(INavigationService navigationService)
    {
        _navigationService = navigationService;
    }

    [RelayCommand]
    private void OpenCustomers()
    {
        _navigationService.ShowCustomersWindow();
    }
}
