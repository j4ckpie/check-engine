using CheckEngine.Shared.Dtos;
using CheckEngine.Shared.Models;

namespace CheckEngine.Shared.Services;

public interface IRepairOrderService
{
    Task<ServiceResponse<List<RepairOrderDto>>> GetRepairOrdersAsync(CancellationToken cancellationToken = default);
    Task<ServiceResponse<RepairOrderSearchResult>> SearchRepairOrdersAsync(string? text, RepairOrderStatus? status, int page, int pageSize, CancellationToken cancellationToken = default);
    Task<ServiceResponse<RepairOrderDto>> GetRepairOrderAsync(int id, CancellationToken cancellationToken = default);
    Task<ServiceResponse<RepairOrderDto>> CreateRepairOrderAsync(RepairOrderDto repairOrderDto, CancellationToken cancellationToken = default);
    Task<ServiceResponse<RepairOrderDto>> UpdateRepairOrderAsync(RepairOrderDto repairOrderDto, CancellationToken cancellationToken = default);
    Task<ServiceResponse<RepairOrderDto>> AddTaskAsync(int repairOrderId, int repairTaskId, CancellationToken cancellationToken = default);
    Task<ServiceResponse<RepairOrderDto>> RemoveTaskAsync(int repairOrderId, int repairTaskId, CancellationToken cancellationToken = default);
    Task<ServiceResponse<RepairOrderDto>> CloseRepairOrderAsync(int id, CancellationToken cancellationToken = default);
}
