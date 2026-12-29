using CheckEngine.Shared.Dtos;

namespace CheckEngine.Shared.Services;

public interface IRepairTaskService
{
    Task<ServiceResponse<List<RepairTaskDto>>> GetRepairTasksAsync(CancellationToken cancellationToken = default);
    Task<ServiceResponse<RepairTaskSearchResult>> SearchRepairTasksAsync(string? text, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<ServiceResponse<RepairTaskDto>> GetRepairTaskAsync(int id, CancellationToken cancellationToken = default);
    Task<ServiceResponse<RepairTaskDto>> CreateRepairTaskAsync(RepairTaskDto repairTaskDto, CancellationToken cancellationToken = default);
    Task<ServiceResponse<RepairTaskDto>> UpdateRepairTaskAsync(RepairTaskDto repairTaskDto, CancellationToken cancellationToken = default);
    Task<ServiceResponse<bool>> DeleteRepairTaskAsync(int id, CancellationToken cancellationToken = default);
}
