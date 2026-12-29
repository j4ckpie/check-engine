using CheckEngine.Shared.Dtos;
using CheckEngine.Shared.Models;

namespace CheckEngine.Shared.Services;

// Ten sam interfejs co RepairOrderService w API, ale dane idą przez HTTP, a nie z bazy.
public class RepairOrderHttpService : HttpServiceBase, IRepairOrderService
{
    public RepairOrderHttpService(HttpClient httpClient) : base(httpClient)
    {
    }

    public async Task<ServiceResponse<List<RepairOrderDto>>> GetRepairOrdersAsync(CancellationToken cancellationToken = default)
    {
        return await SendAsync<List<RepairOrderDto>>(HttpMethod.Get, "api/repairorders", cancellationToken);
    }

    public async Task<ServiceResponse<RepairOrderSearchResult>> SearchRepairOrdersAsync(string? text, RepairOrderStatus? status, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        // EscapeDataString koduje znaki specjalne, np. & i spację, żeby nie zepsuły adresu.
        var escapedText = Uri.EscapeDataString(text ?? string.Empty);
        var url = $"api/repairorders/search?text={escapedText}&page={page}&pageSize={pageSize}";

        // Bez statusu API szuka we wszystkich zleceniach.
        if (status is not null)
        {
            url += $"&status={status}";
        }

        return await SendAsync<RepairOrderSearchResult>(HttpMethod.Get, url, cancellationToken);
    }

    public async Task<ServiceResponse<RepairOrderDto>> GetRepairOrderAsync(int id, CancellationToken cancellationToken = default)
    {
        return await SendAsync<RepairOrderDto>(HttpMethod.Get, $"api/repairorders/{id}", cancellationToken);
    }

    public async Task<ServiceResponse<RepairOrderDto>> CreateRepairOrderAsync(RepairOrderDto repairOrderDto, CancellationToken cancellationToken = default)
    {
        return await SendAsync<RepairOrderDto>(HttpMethod.Post, "api/repairorders", cancellationToken, repairOrderDto);
    }

    public async Task<ServiceResponse<RepairOrderDto>> UpdateRepairOrderAsync(RepairOrderDto repairOrderDto, CancellationToken cancellationToken = default)
    {
        return await SendAsync<RepairOrderDto>(HttpMethod.Put, $"api/repairorders/{repairOrderDto.Id}", cancellationToken, repairOrderDto);
    }

    // Przy usługach i zamykaniu wszystko jest w adresie, więc nie wysyłamy danych.
    public async Task<ServiceResponse<RepairOrderDto>> AddTaskAsync(int repairOrderId, int repairTaskId, CancellationToken cancellationToken = default)
    {
        return await SendAsync<RepairOrderDto>(HttpMethod.Post, $"api/repairorders/{repairOrderId}/tasks/{repairTaskId}", cancellationToken);
    }

    public async Task<ServiceResponse<RepairOrderDto>> RemoveTaskAsync(int repairOrderId, int repairTaskId, CancellationToken cancellationToken = default)
    {
        return await SendAsync<RepairOrderDto>(HttpMethod.Delete, $"api/repairorders/{repairOrderId}/tasks/{repairTaskId}", cancellationToken);
    }

    public async Task<ServiceResponse<RepairOrderDto>> CloseRepairOrderAsync(int id, CancellationToken cancellationToken = default)
    {
        return await SendAsync<RepairOrderDto>(HttpMethod.Put, $"api/repairorders/{id}/close", cancellationToken);
    }
}
