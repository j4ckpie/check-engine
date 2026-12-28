using CheckEngine.Shared.Dtos;

namespace CheckEngine.Shared.Services;

public interface IVehicleService
{
    Task<ServiceResponse<List<VehicleDto>>> GetVehiclesAsync();
    Task<ServiceResponse<VehicleSearchResult>> SearchVehiclesAsync(string? text, int page, int pageSize);
    Task<ServiceResponse<VehicleDto>> GetVehicleAsync(int id);
    Task<ServiceResponse<VehicleDto>> CreateVehicleAsync(VehicleDto vehicleDto);
    Task<ServiceResponse<VehicleDto>> UpdateVehicleAsync(VehicleDto vehicleDto);
    Task<ServiceResponse<bool>> DeleteVehicleAsync(int id);
}
