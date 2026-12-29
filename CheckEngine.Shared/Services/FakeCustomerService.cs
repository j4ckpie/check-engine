using CheckEngine.Shared.Dtos;

namespace CheckEngine.Shared.Services;

// Udawany serwis do testów: dane są na liście w pamięci, bez API i bez bazy.
// Po ponownym uruchomieniu programu lista wraca do początku.
public class FakeCustomerService : ICustomerService
{
    private readonly List<CustomerDto> _customers =
    [
        new CustomerDto { Id = 1, FirstName = "Jan", LastName = "Testowy", Phone = "111-111-111", Email = "jan@example.com" },
        new CustomerDto { Id = 2, FirstName = "Anna", LastName = "Przykładowa", Phone = "222-222-222", Email = "anna@example.com" },
        new CustomerDto { Id = 3, FirstName = "Piotr", LastName = "Fikcyjny", Phone = "333-333-333", Email = "piotr@example.com" }
    ];

    // Interfejs wymaga Task, ale tu nie ma na co czekać. Task.FromResult zwraca gotowy wynik.
    public Task<ServiceResponse<List<CustomerDto>>> GetCustomersAsync(CancellationToken cancellationToken = default)
    {
        var customers = _customers
            .OrderBy(c => c.LastName)
            .ThenBy(c => c.FirstName)
            .Select(c => Copy(c))
            .ToList();

        return Task.FromResult(ServiceResponse<List<CustomerDto>>.Ok(customers));
    }

    public Task<ServiceResponse<CustomerSearchResult>> SearchCustomersAsync(string? text, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        text = (text ?? string.Empty).Trim();

        // Pusty tekst pasuje do każdego klienta. Wielkość liter nie ma znaczenia.
        var matching = _customers
            .Where(c =>
                c.FirstName.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                c.LastName.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                c.Phone.Contains(text, StringComparison.OrdinalIgnoreCase) ||
                c.Email.Contains(text, StringComparison.OrdinalIgnoreCase))
            .ToList();

        var result = new CustomerSearchResult
        {
            Customers = matching
                .OrderBy(c => c.LastName)
                .ThenBy(c => c.FirstName)
                .Skip((page - 1) * pageSize)
                .Take(pageSize)
                .Select(c => Copy(c))
                .ToList(),
            TotalCount = matching.Count,
            Page = page,
            PageSize = pageSize
        };

        return Task.FromResult(ServiceResponse<CustomerSearchResult>.Ok(result));
    }

    public Task<ServiceResponse<CustomerDto>> GetCustomerAsync(int id, CancellationToken cancellationToken = default)
    {
        var customer = _customers.FirstOrDefault(c => c.Id == id);

        if (customer is null)
        {
            return Task.FromResult(ServiceResponse<CustomerDto>.Fail("Nie znaleziono klienta."));
        }

        return Task.FromResult(ServiceResponse<CustomerDto>.Ok(Copy(customer)));
    }

    public Task<ServiceResponse<CustomerDto>> CreateCustomerAsync(CustomerDto customerDto, CancellationToken cancellationToken = default)
    {
        var newCustomer = Copy(customerDto);

        // W prawdziwym API id nadaje baza. Tu bierzemy największe id i dodajemy 1.
        newCustomer.Id = _customers.Count == 0 ? 1 : _customers.Max(c => c.Id) + 1;
        _customers.Add(newCustomer);

        return Task.FromResult(ServiceResponse<CustomerDto>.Ok(Copy(newCustomer)));
    }

    public Task<ServiceResponse<CustomerDto>> UpdateCustomerAsync(CustomerDto customerDto, CancellationToken cancellationToken = default)
    {
        // FindIndex zwraca -1, gdy nie ma klienta o takim id.
        var index = _customers.FindIndex(c => c.Id == customerDto.Id);

        if (index == -1)
        {
            return Task.FromResult(ServiceResponse<CustomerDto>.Fail("Nie znaleziono klienta."));
        }

        _customers[index] = Copy(customerDto);

        return Task.FromResult(ServiceResponse<CustomerDto>.Ok(Copy(customerDto)));
    }

    public Task<ServiceResponse<bool>> DeleteCustomerAsync(int id, CancellationToken cancellationToken = default)
    {
        var customer = _customers.FirstOrDefault(c => c.Id == id);

        if (customer is null)
        {
            return Task.FromResult(ServiceResponse<bool>.Fail("Nie znaleziono klienta."));
        }

        _customers.Remove(customer);

        return Task.FromResult(ServiceResponse<bool>.Ok(true));
    }

    // Oddajemy kopię, żeby zmiana w formularzu nie zmieniała listy przed zapisem.
    private static CustomerDto Copy(CustomerDto customer)
    {
        return new CustomerDto
        {
            Id = customer.Id,
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            Phone = customer.Phone,
            Email = customer.Email
        };
    }
}
