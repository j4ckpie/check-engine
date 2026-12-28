using CheckEngine.Shared.Dtos;

namespace CheckEngine.Shared.Services;

public interface IVehicleService
{
    Task<ServiceResponse<List<VehicleDto>>> GetVehiclesAsync();
    Task<ServiceResponse<VehicleDto>> GetVehicleAsync(int id);
}
