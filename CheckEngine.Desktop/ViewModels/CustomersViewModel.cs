using System.Collections.ObjectModel;
using CheckEngine.Desktop.Services;
using CheckEngine.Shared;
using CheckEngine.Shared.Dtos;
using CheckEngine.Shared.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CheckEngine.Desktop.ViewModels;

// Stan i logika okna z klientami. Nie zna okna ani HTTP, korzysta tylko z ICustomerService.
public partial class CustomersViewModel : ObservableObject
{
    // Ilu klientów pokazujemy na jednej stronie.
    private const int PageSize = 10;

    private readonly ICustomerService _customerService;
    private readonly INavigationService _navigationService;
    private readonly IMessageDialogService _messageDialogService;

    // To, co teraz widać w tabeli: dla jakiego tekstu, która strona i ile jest stron.
    private string _searchedText = string.Empty;
    private int _page = 1;
    private int _totalPages;

    public CustomersViewModel(
        ICustomerService customerService,
        INavigationService navigationService,
        IMessageDialogService messageDialogService)
    {
        _customerService = customerService;
        _navigationService = navigationService;
        _messageDialogService = messageDialogService;
    }

    // ObservableCollection sama mówi tabeli, że doszedł albo zniknął wiersz.
    public ObservableCollection<CustomerDto> Customers { get; } = [];

    // Wiersz zaznaczony w tabeli. Gdy nic nie jest zaznaczone, ma wartość null.
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(EditCustomerCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteCustomerCommand))]
    public partial CustomerDto? SelectedCustomer { get; set; }

    // Tekst wpisany w polu. Szukamy go dopiero po kliknięciu "Szukaj".
    [ObservableProperty]
    public partial string SearchText { get; set; } = string.Empty;

    // Np. "Strona 1 z 5 (wyników: 50)" albo "Brak wyników".
    [ObservableProperty]
    public partial string PageInfo { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string ErrorMessage { get; set; } = string.Empty;

    // ObservableProperty: po zmianie wartości okno samo się odświeża.
    // NotifyCanExecuteChangedFor: przyciski sprawdzają wtedy na nowo, czy mogą działać.
    [ObservableProperty]
    [NotifyCanExecuteChangedFor(nameof(SearchCommand))]
    [NotifyCanExecuteChangedFor(nameof(LoadCustomersCommand))]
    [NotifyCanExecuteChangedFor(nameof(PreviousPageCommand))]
    [NotifyCanExecuteChangedFor(nameof(NextPageCommand))]
    [NotifyCanExecuteChangedFor(nameof(AddCustomerCommand))]
    [NotifyCanExecuteChangedFor(nameof(EditCustomerCommand))]
    [NotifyCanExecuteChangedFor(nameof(DeleteCustomerCommand))]
    public partial bool IsBusy { get; set; }

    // RelayCommand tworzy z metody komendę dla przycisku, np. SearchCommand.
    // CanExecute wskazuje metodę, która mówi, czy przycisk jest włączony.

    // Nowe wyniki oglądamy od pierwszej strony.
    [RelayCommand(CanExecute = nameof(CanLoad))]
    private Task SearchAsync() => LoadPageAsync(SearchText, 1);

    // Otwarcie okna i "Odśwież": jeszcze raz ta sama strona.
    [RelayCommand(CanExecute = nameof(CanLoad))]
    private Task LoadCustomersAsync() => LoadPageAsync(_searchedText, _page);

    [RelayCommand(CanExecute = nameof(CanGoToPreviousPage))]
    private Task PreviousPageAsync() => LoadPageAsync(_searchedText, _page - 1);

    [RelayCommand(CanExecute = nameof(CanGoToNextPage))]
    private Task NextPageAsync() => LoadPageAsync(_searchedText, _page + 1);

    [RelayCommand(CanExecute = nameof(CanLoad))]
    private Task AddCustomerAsync() => ShowFormAsync(null);

    [RelayCommand(CanExecute = nameof(CanEditOrDelete))]
    private Task EditCustomerAsync() => ShowFormAsync(SelectedCustomer);

    [RelayCommand(CanExecute = nameof(CanEditOrDelete))]
    private async Task DeleteCustomerAsync()
    {
        var customer = SelectedCustomer;

        // Bez zaznaczenia przycisk jest wyłączony, ale kompilator o tym nie wie.
        if (customer is null || !_messageDialogService.Confirm($"Usunąć klienta {customer.FirstName} {customer.LastName}?"))
        {
            return;
        }

        IsBusy = true;
        ErrorMessage = string.Empty;

        var response = await _customerService.DeleteCustomerAsync(customer.Id);

        IsBusy = false;

        if (!response.Success)
        {
            // Np. "Nie można usunąć klienta, który ma pojazdy." Tę regułę sprawdza API.
            ErrorMessage = response.Message;
            return;
        }

        await LoadPageAsync(_searchedText, _page);
    }

    private async Task ShowFormAsync(CustomerDto? customer)
    {
        // Po zapisie wczytujemy stronę jeszcze raz, żeby tabela pokazała zmiany.
        if (_navigationService.ShowCustomerForm(customer))
        {
            await LoadPageAsync(_searchedText, _page);
        }
    }

    private bool CanLoad() => !IsBusy;

    private bool CanEditOrDelete() => !IsBusy && SelectedCustomer is not null;

    private bool CanGoToPreviousPage() => !IsBusy && _page > 1;

    private bool CanGoToNextPage() => !IsBusy && _page < _totalPages;

    private async Task LoadPageAsync(string text, int page)
    {
        IsBusy = true;
        ErrorMessage = string.Empty;

        var response = await _customerService.SearchCustomersAsync(text, page, PageSize);

        if (response.Success && response.Data is not null)
        {
            if (response.Data.Customers.Count == 0 && page > 1)
            {
                // Tej strony już nie ma, bo np. usunęliśmy jedynego klienta, który na niej był.
                await LoadPageAsync(text, page - 1);
                return;
            }

            // Tekst i stronę zapamiętujemy dopiero po udanej odpowiedzi,
            // żeby zawsze pasowały do tego, co widać w tabeli.
            _searchedText = text;
            ShowPage(response.Data);
        }
        else
        {
            // Np. "Brak połączenia z API...". Poprzednia strona zostaje na ekranie.
            ErrorMessage = response.Message;
        }

        // Na końcu, bo przyciski stron sprawdzają wtedy nowy numer strony.
        IsBusy = false;
    }

    private void ShowPage(CustomerSearchResult result)
    {
        Customers.Clear();

        foreach (var customer in result.Customers)
        {
            Customers.Add(customer);
        }

        _page = result.Page;

        // Zaokrąglamy w górę: 23 wyniki po 10 na stronie to 3 strony.
        _totalPages = (int)Math.Ceiling(result.TotalCount / (double)PageSize);

        PageInfo = result.TotalCount == 0
            ? "Brak wyników"
            : $"Strona {_page} z {_totalPages} (wyników: {result.TotalCount})";
    }
}
