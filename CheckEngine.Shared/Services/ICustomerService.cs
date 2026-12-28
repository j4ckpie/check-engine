using CheckEngine.Shared.Dtos;

namespace CheckEngine.Shared.Services;

public interface ICustomerService
{
    Task<ServiceResponse<List<CustomerDto>>> GetCustomersAsync();
    Task<ServiceResponse<CustomerSearchResult>> SearchCustomersAsync(string? text, int page, int pageSize);
    Task<ServiceResponse<CustomerDto>> GetCustomerAsync(int id);
    Task<ServiceResponse<CustomerDto>> CreateCustomerAsync(CustomerDto customerDto);
    Task<ServiceResponse<CustomerDto>> UpdateCustomerAsync(CustomerDto customerDto);
    Task<ServiceResponse<bool>> DeleteCustomerAsync(int id);
}
