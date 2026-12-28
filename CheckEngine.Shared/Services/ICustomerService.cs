using CheckEngine.Shared.Models;

namespace CheckEngine.Shared.Services;

public interface ICustomerService
{
    Task<ServiceResponse<List<Customer>>> GetCustomersAsync();
    Task<ServiceResponse<CustomerSearchResult>> SearchCustomersAsync(string? text, int page, int pageSize);
    Task<ServiceResponse<Customer>> GetCustomerAsync(int id);
    Task<ServiceResponse<Customer>> CreateCustomerAsync(Customer customer);
    Task<ServiceResponse<Customer>> UpdateCustomerAsync(Customer customer);
    Task<ServiceResponse<bool>> DeleteCustomerAsync(int id);
}
