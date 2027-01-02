using CheckEngine.API.Data;
using CheckEngine.Shared;
using CheckEngine.Shared.Dtos;
using CheckEngine.Shared.Models;
using CheckEngine.Shared.Services;
using Microsoft.EntityFrameworkCore;

namespace CheckEngine.API.Services;

public class RepairTaskService : IRepairTaskService
{
    private readonly DataContext _context;
    private readonly ILogger<RepairTaskService> _logger;

    public RepairTaskService(DataContext context, ILogger<RepairTaskService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<ServiceResponse<List<RepairTaskDto>>> GetRepairTasksAsync(CancellationToken cancellationToken = default)
    {
        var repairTasks = await _context.RepairTasks
            .AsNoTracking()
            .OrderBy(t => t.Name)
            .ThenBy(t => t.Id)
            .ToListAsync(cancellationToken);

        var repairTaskDtos = repairTasks.Select(t => ToDto(t)).ToList();

        return ServiceResponse<List<RepairTaskDto>>.Ok(repairTaskDtos);
    }

    public async Task<ServiceResponse<RepairTaskSearchResult>> SearchRepairTasksAsync(string? text, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        // To dopiero opis zapytania. Do bazy trafi przy CountAsync i ToListAsync.
        IQueryable<RepairTask> query = _context.RepairTasks.AsNoTracking();

        if (!string.IsNullOrWhiteSpace(text))
        {
            text = text.Trim();
            query = query.Where(t => t.Name.Contains(text));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        // Skip pomija wcześniejsze strony, Take bierze jedną stronę.
        var repairTasks = await query
            .OrderBy(t => t.Name)
            .ThenBy(t => t.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var result = new RepairTaskSearchResult
        {
            RepairTasks = repairTasks.Select(t => ToDto(t)).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };

        return ServiceResponse<RepairTaskSearchResult>.Ok(result);
    }

    public async Task<ServiceResponse<RepairTaskDto>> GetRepairTaskAsync(int id, CancellationToken cancellationToken = default)
    {
        var repairTask = await _context.RepairTasks
            .AsNoTracking()
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (repairTask is null)
        {
            return ServiceResponse<RepairTaskDto>.Fail("Nie znaleziono usługi.");
        }

        return ServiceResponse<RepairTaskDto>.Ok(ToDto(repairTask));
    }

    public async Task<ServiceResponse<RepairTaskDto>> CreateRepairTaskAsync(RepairTaskDto repairTaskDto, CancellationToken cancellationToken = default)
    {
        // Przepisujemy dane z DTO do encji. Id pomijamy, bo nadaje je baza.
        var newRepairTask = new RepairTask
        {
            Name = repairTaskDto.Name,
            Price = repairTaskDto.Price
        };

        _context.RepairTasks.Add(newRepairTask);
        await _context.SaveChangesAsync(cancellationToken);

        // Czytamy usługę jeszcze raz, bo baza zapisuje cenę z dokładnością do groszy.
        return await GetRepairTaskAsync(newRepairTask.Id, cancellationToken);
    }

    public async Task<ServiceResponse<RepairTaskDto>> UpdateRepairTaskAsync(RepairTaskDto repairTaskDto, CancellationToken cancellationToken = default)
    {
        // Bez AsNoTracking: EF Core musi śledzić usługę, żeby zapisać zmiany.
        var existingRepairTask = await _context.RepairTasks
            .FirstOrDefaultAsync(t => t.Id == repairTaskDto.Id, cancellationToken);

        if (existingRepairTask is null)
        {
            return ServiceResponse<RepairTaskDto>.Fail("Nie znaleziono usługi.");
        }

        existingRepairTask.Name = repairTaskDto.Name;
        existingRepairTask.Price = repairTaskDto.Price;

        await _context.SaveChangesAsync(cancellationToken);

        // Czytamy usługę jeszcze raz, tak jak przy dodawaniu, żeby pokazać cenę z bazy.
        return await GetRepairTaskAsync(existingRepairTask.Id, cancellationToken);
    }

    public async Task<ServiceResponse<bool>> DeleteRepairTaskAsync(int id, CancellationToken cancellationToken = default)
    {
        var repairTask = await _context.RepairTasks
            .FirstOrDefaultAsync(t => t.Id == id, cancellationToken);

        if (repairTask is null)
        {
            return ServiceResponse<bool>.Fail("Nie znaleziono usługi.");
        }

        // Reguła: nie można usunąć usługi, która jest w jakimś zleceniu, także zamkniętym.
        var isUsed = await _context.RepairOrders.AnyAsync(o => o.Tasks.Any(t => t.Id == id), cancellationToken);

        if (isUsed)
        {
            _logger.LogWarning("Nie usunięto usługi {RepairTaskId}, bo jest użyta w zleceniu.", id);
            return ServiceResponse<bool>.Fail("Nie można usunąć usługi, która jest użyta w zleceniu.");
        }

        _context.RepairTasks.Remove(repairTask);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResponse<bool>.Ok(true);
    }

    // Przepisuje dane z encji (tabela w bazie) do DTO (odpowiedź API).
    private static RepairTaskDto ToDto(RepairTask repairTask)
    {
        return new RepairTaskDto
        {
            Id = repairTask.Id,
            Name = repairTask.Name,
            Price = repairTask.Price
        };
    }
}
