using CheckEngine.API.Data;
using CheckEngine.Shared;
using CheckEngine.Shared.Dtos;
using CheckEngine.Shared.Models;
using CheckEngine.Shared.Services;
using Microsoft.EntityFrameworkCore;

namespace CheckEngine.API.Services;

public class CustomerService : ICustomerService
{
    private readonly DataContext _context;
    private readonly ILogger<CustomerService> _logger;

    // ILogger jest wbudowany w ASP.NET, nie trzeba go rejestrować w Program.cs.
    public CustomerService(DataContext context, ILogger<CustomerService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<ServiceResponse<List<CustomerDto>>> GetCustomersAsync(CancellationToken cancellationToken = default)
    {
        // AsNoTracking: tylko czytamy, więc EF Core nie musi śledzić zmian.
        var customers = await _context.Customers
            .AsNoTracking()
            .OrderBy(c => c.LastName)
            .ThenBy(c => c.FirstName)
            .ToListAsync(cancellationToken);

        var customerDtos = customers.Select(c => ToDto(c)).ToList();

        return ServiceResponse<List<CustomerDto>>.Ok(customerDtos);
    }

    public async Task<ServiceResponse<CustomerSearchResult>> SearchCustomersAsync(string? text, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        // IQueryable to jeszcze nie dane, tylko zapytanie, które składamy po kawałku.
        IQueryable<Customer> query = _context.Customers.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(text))
        {
            text = text.Trim();
            query = query.Where(c =>
                c.FirstName.Contains(text) ||
                c.LastName.Contains(text) ||
                c.Phone.Contains(text) ||
                c.Email.Contains(text));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        // Sortowanie także po Id, żeby kolejność osób o tym samym nazwisku była stała.
        // Skip pomija wcześniejsze strony, Take bierze jedną stronę.
        var customers = await query
            .OrderBy(c => c.LastName)
            .ThenBy(c => c.FirstName)
            .ThenBy(c => c.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var result = new CustomerSearchResult
        {
            Customers = customers.Select(c => ToDto(c)).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };

        return ServiceResponse<CustomerSearchResult>.Ok(result);
    }

    public async Task<ServiceResponse<CustomerDto>> GetCustomerAsync(int id, CancellationToken cancellationToken = default)
    {
        // FirstOrDefaultAsync zwraca null, gdy nie ma klienta o takim id.
        var customer = await _context.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (customer is null)
        {
            return ServiceResponse<CustomerDto>.Fail("Nie znaleziono klienta.");
        }

        return ServiceResponse<CustomerDto>.Ok(ToDto(customer));
    }

    public async Task<ServiceResponse<CustomerDto>> CreateCustomerAsync(CustomerDto customerDto, CancellationToken cancellationToken = default)
    {
        // Przepisujemy dane z DTO do encji. Id pomijamy, bo nadaje je baza.
        var newCustomer = new Customer
        {
            FirstName = customerDto.FirstName,
            LastName = customerDto.LastName,
            Phone = customerDto.Phone,
            Email = customerDto.Email
        };

        _context.Customers.Add(newCustomer);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResponse<CustomerDto>.Ok(ToDto(newCustomer));
    }

    public async Task<ServiceResponse<CustomerDto>> UpdateCustomerAsync(CustomerDto customerDto, CancellationToken cancellationToken = default)
    {
        // Bez AsNoTracking: EF Core musi śledzić klienta, żeby zapisać zmiany.
        var existingCustomer = await _context.Customers
            .FirstOrDefaultAsync(c => c.Id == customerDto.Id, cancellationToken);

        if (existingCustomer is null)
        {
            return ServiceResponse<CustomerDto>.Fail("Nie znaleziono klienta.");
        }

        existingCustomer.FirstName = customerDto.FirstName;
        existingCustomer.LastName = customerDto.LastName;
        existingCustomer.Phone = customerDto.Phone;
        existingCustomer.Email = customerDto.Email;

        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResponse<CustomerDto>.Ok(ToDto(existingCustomer));
    }

    public async Task<ServiceResponse<bool>> DeleteCustomerAsync(int id, CancellationToken cancellationToken = default)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.Id == id, cancellationToken);

        if (customer is null)
        {
            return ServiceResponse<bool>.Fail("Nie znaleziono klienta.");
        }

        // Reguła: nie można usunąć klienta, który ma pojazdy.
        var hasVehicles = await _context.Vehicles.AnyAsync(v => v.CustomerId == id, cancellationToken);

        if (hasVehicles)
        {
            // W logu zapisujemy tylko id, bez danych osobowych klienta.
            _logger.LogWarning("Nie usunięto klienta {CustomerId}, bo ma pojazdy.", id);
            return ServiceResponse<bool>.Fail("Nie można usunąć klienta, który ma pojazdy.");
        }

        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResponse<bool>.Ok(true);
    }

    // Przepisuje dane z encji (tabela w bazie) do DTO (odpowiedź API).
    private static CustomerDto ToDto(Customer customer)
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
