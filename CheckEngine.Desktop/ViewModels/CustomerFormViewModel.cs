using System.ComponentModel;
using System.ComponentModel.DataAnnotations;
using CheckEngine.Shared.Dtos;
using CheckEngine.Shared.Services;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;

namespace CheckEngine.Desktop.ViewModels;

// Formularz klienta, ten sam do dodawania i edycji.
// IDataErrorInfo: okno pyta przez ten interfejs, czy dane pole ma błąd.
public partial class CustomerFormViewModel : ObservableObject, IDataErrorInfo
{
    private readonly ICustomerService _customerService;

    // Błędy pól: klucz to nazwa pola, np. "LastName", a wartość to komunikat.
    private readonly Dictionary<string, string> _errors = [];

    // 0 oznacza nowego klienta. Baza nadaje numery od 1.
    private int _customerId;

    public CustomerFormViewModel(ICustomerService customerService)
    {
        _customerService = customerService;
    }

    // Zgłaszamy je po udanym zapisie. Okno się wtedy zamyka.
    public event Action? Saved;

    [ObservableProperty]
    public partial string Title { get; set; } = "Nowy klient";

    [ObservableProperty]
    public partial string FirstName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string LastName { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Phone { get; set; } = string.Empty;

    [ObservableProperty]
    public partial string Email { get; set; } = string.Empty;

    [ObservableProperty]
    public partial bool IsBusy { get; set; }

    // Błąd z API, np. brak połączenia. Błędy pól są osobno, w _errors.
    [ObservableProperty]
    public partial string ErrorMessage { get; set; } = string.Empty;

    // Okno pyta np. o this["LastName"]. Pusty tekst znaczy, że pole nie ma błędu.
    public string this[string propertyName] => _errors.GetValueOrDefault(propertyName, string.Empty);

    // Interfejs tego wymaga, ale okno z tego nie korzysta.
    public string Error => string.Empty;

    // Przepisuje dane klienta do pól. Pracujemy na kopii, więc "Anuluj" nie zmienia tabeli.
    public void StartEditing(CustomerDto customer)
    {
        _customerId = customer.Id;
        Title = "Edycja klienta";
        FirstName = customer.FirstName;
        LastName = customer.LastName;
        Phone = customer.Phone;
        Email = customer.Email;
    }

    [RelayCommand]
    private async Task SaveAsync()
    {
        var customer = new CustomerDto
        {
            Id = _customerId,
            FirstName = FirstName,
            LastName = LastName,
            Phone = Phone,
            Email = Email
        };

        ErrorMessage = string.Empty;

        if (!Validate(customer))
        {
            return;
        }

        IsBusy = true;

        var response = _customerId == 0
            ? await _customerService.CreateCustomerAsync(customer)
            : await _customerService.UpdateCustomerAsync(customer);

        IsBusy = false;

        if (!response.Success)
        {
            // Okno zostaje otwarte, więc wpisane dane nie przepadają.
            ErrorMessage = response.Message;
            return;
        }

        Saved?.Invoke();
    }

    // Sprawdza te same reguły co API, czyli atrybuty z CustomerDto.
    private bool Validate(CustomerDto customer)
    {
        var results = new List<ValidationResult>();
        Validator.TryValidateObject(customer, new ValidationContext(customer), results, validateAllProperties: true);

        _errors.Clear();

        foreach (var result in results)
        {
            // TryAdd: gdy pole ma kilka błędów, pokazujemy pierwszy.
            _errors.TryAdd(result.MemberNames.First(), result.ErrorMessage ?? string.Empty);
        }

        // Pusta nazwa znaczy "zmieniło się wszystko", więc okno pyta na nowo o błędy każdego pola.
        OnPropertyChanged(string.Empty);

        return results.Count == 0;
    }
}
