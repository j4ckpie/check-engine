using CheckEngine.Shared.Dtos;

namespace CheckEngine.Shared.Services;

public interface IRepairTaskService
{
    Task<ServiceResponse<List<RepairTaskDto>>> GetRepairTasksAsync();
    Task<ServiceResponse<RepairTaskSearchResult>> SearchRepairTasksAsync(string? text, int page, int pageSize);
    Task<ServiceResponse<RepairTaskDto>> GetRepairTaskAsync(int id);
    Task<ServiceResponse<RepairTaskDto>> CreateRepairTaskAsync(RepairTaskDto repairTaskDto);
    Task<ServiceResponse<RepairTaskDto>> UpdateRepairTaskAsync(RepairTaskDto repairTaskDto);
    Task<ServiceResponse<bool>> DeleteRepairTaskAsync(int id);
}
