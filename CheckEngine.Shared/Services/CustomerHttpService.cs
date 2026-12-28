using CheckEngine.Shared.Dtos;

namespace CheckEngine.Shared.Services;

// Ten sam interfejs co CustomerService w API, ale dane idą przez HTTP, a nie z bazy.
public class CustomerHttpService : HttpServiceBase, ICustomerService
{
    public CustomerHttpService(HttpClient httpClient) : base(httpClient)
    {
    }

    public async Task<ServiceResponse<List<CustomerDto>>> GetCustomersAsync(CancellationToken cancellationToken = default)
    {
        return await SendAsync<List<CustomerDto>>(HttpMethod.Get, "api/customers", cancellationToken);
    }

    public async Task<ServiceResponse<CustomerSearchResult>> SearchCustomersAsync(string? text, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        // EscapeDataString koduje znaki specjalne, np. & i spację, żeby nie zepsuły adresu.
        var escapedText = Uri.EscapeDataString(text ?? string.Empty);
        var url = $"api/customers/search?text={escapedText}&page={page}&pageSize={pageSize}";

        return await SendAsync<CustomerSearchResult>(HttpMethod.Get, url, cancellationToken);
    }

    public async Task<ServiceResponse<CustomerDto>> GetCustomerAsync(int id, CancellationToken cancellationToken = default)
    {
        return await SendAsync<CustomerDto>(HttpMethod.Get, $"api/customers/{id}", cancellationToken);
    }

    public async Task<ServiceResponse<CustomerDto>> CreateCustomerAsync(CustomerDto customerDto, CancellationToken cancellationToken = default)
    {
        return await SendAsync<CustomerDto>(HttpMethod.Post, "api/customers", cancellationToken, customerDto);
    }

    public async Task<ServiceResponse<CustomerDto>> UpdateCustomerAsync(CustomerDto customerDto, CancellationToken cancellationToken = default)
    {
        return await SendAsync<CustomerDto>(HttpMethod.Put, $"api/customers/{customerDto.Id}", cancellationToken, customerDto);
    }

    public async Task<ServiceResponse<bool>> DeleteCustomerAsync(int id, CancellationToken cancellationToken = default)
    {
        return await SendAsync<bool>(HttpMethod.Delete, $"api/customers/{id}", cancellationToken);
    }
}
