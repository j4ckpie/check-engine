using CheckEngine.Shared.Dtos;

namespace CheckEngine.Shared.Services;

// Ten sam interfejs co RepairTaskService w API, ale dane idą przez HTTP, a nie z bazy.
public class RepairTaskHttpService : HttpServiceBase, IRepairTaskService
{
    public RepairTaskHttpService(HttpClient httpClient) : base(httpClient)
    {
    }

    public async Task<ServiceResponse<List<RepairTaskDto>>> GetRepairTasksAsync(CancellationToken cancellationToken = default)
    {
        return await SendAsync<List<RepairTaskDto>>(HttpMethod.Get, "api/repairtasks", cancellationToken);
    }

    public async Task<ServiceResponse<RepairTaskSearchResult>> SearchRepairTasksAsync(string? text, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        // EscapeDataString koduje znaki specjalne, np. & i spację, żeby nie zepsuły adresu.
        var escapedText = Uri.EscapeDataString(text ?? string.Empty);
        var url = $"api/repairtasks/search?text={escapedText}&page={page}&pageSize={pageSize}";

        return await SendAsync<RepairTaskSearchResult>(HttpMethod.Get, url, cancellationToken);
    }

    public async Task<ServiceResponse<RepairTaskDto>> GetRepairTaskAsync(int id, CancellationToken cancellationToken = default)
    {
        return await SendAsync<RepairTaskDto>(HttpMethod.Get, $"api/repairtasks/{id}", cancellationToken);
    }

    public async Task<ServiceResponse<RepairTaskDto>> CreateRepairTaskAsync(RepairTaskDto repairTaskDto, CancellationToken cancellationToken = default)
    {
        return await SendAsync<RepairTaskDto>(HttpMethod.Post, "api/repairtasks", cancellationToken, repairTaskDto);
    }

    public async Task<ServiceResponse<RepairTaskDto>> UpdateRepairTaskAsync(RepairTaskDto repairTaskDto, CancellationToken cancellationToken = default)
    {
        return await SendAsync<RepairTaskDto>(HttpMethod.Put, $"api/repairtasks/{repairTaskDto.Id}", cancellationToken, repairTaskDto);
    }

    public async Task<ServiceResponse<bool>> DeleteRepairTaskAsync(int id, CancellationToken cancellationToken = default)
    {
        return await SendAsync<bool>(HttpMethod.Delete, $"api/repairtasks/{id}", cancellationToken);
    }
}
