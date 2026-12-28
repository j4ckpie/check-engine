using CheckEngine.Shared.Dtos;
using CheckEngine.Shared.Models;

namespace CheckEngine.Shared.Services;

public interface IRepairOrderService
{
    Task<ServiceResponse<List<RepairOrderDto>>> GetRepairOrdersAsync();
    Task<ServiceResponse<RepairOrderSearchResult>> SearchRepairOrdersAsync(string? text, RepairOrderStatus? status, int page, int pageSize);
    Task<ServiceResponse<RepairOrderDto>> GetRepairOrderAsync(int id);
    Task<ServiceResponse<RepairOrderDto>> CreateRepairOrderAsync(RepairOrderDto repairOrderDto);
    Task<ServiceResponse<RepairOrderDto>> UpdateRepairOrderAsync(RepairOrderDto repairOrderDto);
    Task<ServiceResponse<RepairOrderDto>> AddTaskAsync(int repairOrderId, int repairTaskId);
    Task<ServiceResponse<RepairOrderDto>> RemoveTaskAsync(int repairOrderId, int repairTaskId);
    Task<ServiceResponse<RepairOrderDto>> CloseRepairOrderAsync(int id);
}
