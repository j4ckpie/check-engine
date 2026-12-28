using CheckEngine.API.Data;
using CheckEngine.Shared;
using CheckEngine.Shared.Models;
using CheckEngine.Shared.Services;
using Microsoft.EntityFrameworkCore;

namespace CheckEngine.API.Services;

public class CustomerService : ICustomerService
{
    private readonly DataContext _context;

    public CustomerService(DataContext context)
    {
        _context = context;
    }

    public async Task<ServiceResponse<List<Customer>>> GetCustomersAsync()
    {
        // AsNoTracking: tylko czytamy, więc EF Core nie musi śledzić zmian.
        var customers = await _context.Customers
            .AsNoTracking()
            .OrderBy(c => c.LastName)
            .ThenBy(c => c.FirstName)
            .ToListAsync();

        return ServiceResponse<List<Customer>>.Ok(customers);
    }

    public async Task<ServiceResponse<CustomerSearchResult>> SearchCustomersAsync(string? text, int page, int pageSize)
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

        var totalCount = await query.CountAsync();

        // Sortowanie także po Id, żeby kolejność osób o tym samym nazwisku była stała.
        // Skip pomija wcześniejsze strony, Take bierze jedną stronę.
        var customers = await query
            .OrderBy(c => c.LastName)
            .ThenBy(c => c.FirstName)
            .ThenBy(c => c.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync();

        var result = new CustomerSearchResult
        {
            Customers = customers,
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };

        return ServiceResponse<CustomerSearchResult>.Ok(result);
    }

    public async Task<ServiceResponse<Customer>> GetCustomerAsync(int id)
    {
        // FirstOrDefaultAsync zwraca null, gdy nie ma klienta o takim id.
        var customer = await _context.Customers
            .AsNoTracking()
            .FirstOrDefaultAsync(c => c.Id == id);

        if (customer is null)
        {
            return ServiceResponse<Customer>.Fail("Nie znaleziono klienta.");
        }

        return ServiceResponse<Customer>.Ok(customer);
    }

    public async Task<ServiceResponse<Customer>> CreateCustomerAsync(Customer customer)
    {
        // Przepisujemy tylko dane klienta. Id nadaje baza, a pojazdy dodaje się osobno.
        var newCustomer = new Customer
        {
            FirstName = customer.FirstName,
            LastName = customer.LastName,
            Phone = customer.Phone,
            Email = customer.Email
        };

        _context.Customers.Add(newCustomer);
        await _context.SaveChangesAsync();

        return ServiceResponse<Customer>.Ok(newCustomer);
    }

    public async Task<ServiceResponse<Customer>> UpdateCustomerAsync(Customer customer)
    {
        // Bez AsNoTracking: EF Core musi śledzić klienta, żeby zapisać zmiany.
        var existingCustomer = await _context.Customers
            .FirstOrDefaultAsync(c => c.Id == customer.Id);

        if (existingCustomer is null)
        {
            return ServiceResponse<Customer>.Fail("Nie znaleziono klienta.");
        }

        existingCustomer.FirstName = customer.FirstName;
        existingCustomer.LastName = customer.LastName;
        existingCustomer.Phone = customer.Phone;
        existingCustomer.Email = customer.Email;

        await _context.SaveChangesAsync();

        return ServiceResponse<Customer>.Ok(existingCustomer);
    }

    public async Task<ServiceResponse<bool>> DeleteCustomerAsync(int id)
    {
        var customer = await _context.Customers
            .FirstOrDefaultAsync(c => c.Id == id);

        if (customer is null)
        {
            return ServiceResponse<bool>.Fail("Nie znaleziono klienta.");
        }

        // Reguła: nie można usunąć klienta, który ma pojazdy.
        var hasVehicles = await _context.Vehicles.AnyAsync(v => v.CustomerId == id);

        if (hasVehicles)
        {
            return ServiceResponse<bool>.Fail("Nie można usunąć klienta, który ma pojazdy.");
        }

        _context.Customers.Remove(customer);
        await _context.SaveChangesAsync();

        return ServiceResponse<bool>.Ok(true);
    }
}
