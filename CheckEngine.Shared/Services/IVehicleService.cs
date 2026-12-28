using CheckEngine.Shared.Dtos;

namespace CheckEngine.Shared.Services;

public interface IVehicleService
{
    Task<ServiceResponse<List<VehicleDto>>> GetVehiclesAsync(CancellationToken cancellationToken = default);
    Task<ServiceResponse<VehicleSearchResult>> SearchVehiclesAsync(string? text, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<ServiceResponse<VehicleDto>> GetVehicleAsync(int id, CancellationToken cancellationToken = default);
    Task<ServiceResponse<VehicleDto>> CreateVehicleAsync(VehicleDto vehicleDto, CancellationToken cancellationToken = default);
    Task<ServiceResponse<VehicleDto>> UpdateVehicleAsync(VehicleDto vehicleDto, CancellationToken cancellationToken = default);
    Task<ServiceResponse<bool>> DeleteVehicleAsync(int id, CancellationToken cancellationToken = default);
}
