using CheckEngine.Shared.Dtos;

namespace CheckEngine.Shared.Services;

// Pobiera klientów z API przez HTTP.
public class CustomerHttpService : HttpServiceBase
{
    public CustomerHttpService(HttpClient httpClient) : base(httpClient)
    {
    }

    public async Task<ServiceResponse<CustomerDto>> GetCustomerAsync(int id, CancellationToken cancellationToken = default)
    {
        return await SendAsync<CustomerDto>(HttpMethod.Get, $"api/customers/{id}", cancellationToken);
    }
}
