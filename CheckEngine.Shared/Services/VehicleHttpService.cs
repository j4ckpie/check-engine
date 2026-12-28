using CheckEngine.Shared.Dtos;

namespace CheckEngine.Shared.Services;

// Ten sam interfejs co VehicleService w API, ale dane idą przez HTTP, a nie z bazy.
public class VehicleHttpService : HttpServiceBase, IVehicleService
{
    public VehicleHttpService(HttpClient httpClient) : base(httpClient)
    {
    }

    public async Task<ServiceResponse<List<VehicleDto>>> GetVehiclesAsync(CancellationToken cancellationToken = default)
    {
        return await SendAsync<List<VehicleDto>>(HttpMethod.Get, "api/vehicles", cancellationToken);
    }

    public async Task<ServiceResponse<VehicleSearchResult>> SearchVehiclesAsync(string? text, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        // EscapeDataString koduje znaki specjalne, np. & i spację, żeby nie zepsuły adresu.
        var escapedText = Uri.EscapeDataString(text ?? string.Empty);
        var url = $"api/vehicles/search?text={escapedText}&page={page}&pageSize={pageSize}";

        return await SendAsync<VehicleSearchResult>(HttpMethod.Get, url, cancellationToken);
    }

    public async Task<ServiceResponse<VehicleDto>> GetVehicleAsync(int id, CancellationToken cancellationToken = default)
    {
        return await SendAsync<VehicleDto>(HttpMethod.Get, $"api/vehicles/{id}", cancellationToken);
    }

    public async Task<ServiceResponse<VehicleDto>> CreateVehicleAsync(VehicleDto vehicleDto, CancellationToken cancellationToken = default)
    {
        return await SendAsync<VehicleDto>(HttpMethod.Post, "api/vehicles", cancellationToken, vehicleDto);
    }

    public async Task<ServiceResponse<VehicleDto>> UpdateVehicleAsync(VehicleDto vehicleDto, CancellationToken cancellationToken = default)
    {
        return await SendAsync<VehicleDto>(HttpMethod.Put, $"api/vehicles/{vehicleDto.Id}", cancellationToken, vehicleDto);
    }

    public async Task<ServiceResponse<bool>> DeleteVehicleAsync(int id, CancellationToken cancellationToken = default)
    {
        return await SendAsync<bool>(HttpMethod.Delete, $"api/vehicles/{id}", cancellationToken);
    }
}
