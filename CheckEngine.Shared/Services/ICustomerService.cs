using CheckEngine.Shared.Dtos;

namespace CheckEngine.Shared.Services;

public interface ICustomerService
{
    Task<ServiceResponse<List<CustomerDto>>> GetCustomersAsync(CancellationToken cancellationToken = default);
    Task<ServiceResponse<CustomerSearchResult>> SearchCustomersAsync(string? text, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<ServiceResponse<CustomerDto>> GetCustomerAsync(int id, CancellationToken cancellationToken = default);
    Task<ServiceResponse<CustomerDto>> CreateCustomerAsync(CustomerDto customerDto, CancellationToken cancellationToken = default);
    Task<ServiceResponse<CustomerDto>> UpdateCustomerAsync(CustomerDto customerDto, CancellationToken cancellationToken = default);
    Task<ServiceResponse<bool>> DeleteCustomerAsync(int id, CancellationToken cancellationToken = default);
}
