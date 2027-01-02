using CheckEngine.API.Data;
using CheckEngine.Shared;
using CheckEngine.Shared.Dtos;
using CheckEngine.Shared.Models;
using CheckEngine.Shared.Services;
using Microsoft.EntityFrameworkCore;

namespace CheckEngine.API.Services;

public class RepairOrderService : IRepairOrderService
{
    private readonly DataContext _context;
    private readonly ILogger<RepairOrderService> _logger;
    private readonly IClock _clock;

    public RepairOrderService(DataContext context, ILogger<RepairOrderService> logger, IClock clock)
    {
        _context = context;
        _logger = logger;
        _clock = clock;
    }

    public async Task<ServiceResponse<List<RepairOrderDto>>> GetRepairOrdersAsync(CancellationToken cancellationToken = default)
    {
        // Include dołącza pojazd i usługi. Tabelę łączącą EF Core obsługuje sam.
        var repairOrders = await _context.RepairOrders
            .AsNoTracking()
            .Include(o => o.Vehicle)
            .Include(o => o.Tasks)
            .OrderByDescending(o => o.ReceivedDate)
            .ThenByDescending(o => o.Id)
            .ToListAsync(cancellationToken);

        var repairOrderDtos = repairOrders.Select(o => ToDto(o)).ToList();

        return ServiceResponse<List<RepairOrderDto>>.Ok(repairOrderDtos);
    }

    public async Task<ServiceResponse<RepairOrderSearchResult>> SearchRepairOrdersAsync(string? text, RepairOrderStatus? status, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        // To dopiero opis zapytania. Do bazy trafi przy CountAsync i ToListAsync.
        IQueryable<RepairOrder> query = _context.RepairOrders
            .AsNoTracking()
            .Include(o => o.Vehicle)
            .Include(o => o.Tasks);

        if (!string.IsNullOrWhiteSpace(text))
        {
            text = text.Trim();

            // Vehicle! : zlecenie zawsze ma pojazd, więc wyłączamy ostrzeżenie o null.
            query = query.Where(o =>
                o.Description.Contains(text) ||
                o.Vehicle!.Brand.Contains(text) ||
                o.Vehicle!.Model.Contains(text) ||
                o.Vehicle!.RegistrationNumber.Contains(text));
        }

        // Drugi Where łączy się z pierwszym przez AND.
        if (status is not null)
        {
            query = query.Where(o => o.Status == status);
        }

        var totalCount = await query.CountAsync(cancellationToken);

        // Skip pomija wcześniejsze strony, Take bierze jedną stronę.
        var repairOrders = await query
            .OrderByDescending(o => o.ReceivedDate)
            .ThenByDescending(o => o.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var result = new RepairOrderSearchResult
        {
            RepairOrders = repairOrders.Select(o => ToDto(o)).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };

        return ServiceResponse<RepairOrderSearchResult>.Ok(result);
    }

    public async Task<ServiceResponse<RepairOrderDto>> GetRepairOrderAsync(int id, CancellationToken cancellationToken = default)
    {
        var repairOrder = await _context.RepairOrders
            .AsNoTracking()
            .Include(o => o.Vehicle)
            .Include(o => o.Tasks)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

        if (repairOrder is null)
        {
            return ServiceResponse<RepairOrderDto>.Fail("Nie znaleziono zlecenia.");
        }

        return ServiceResponse<RepairOrderDto>.Ok(ToDto(repairOrder));
    }

    public async Task<ServiceResponse<RepairOrderDto>> CreateRepairOrderAsync(RepairOrderDto repairOrderDto, CancellationToken cancellationToken = default)
    {
        var vehicleExists = await _context.Vehicles.AnyAsync(v => v.Id == repairOrderDto.VehicleId, cancellationToken);

        if (!vehicleExists)
        {
            _logger.LogWarning("Nie dodano zlecenia, bo pojazd {VehicleId} nie istnieje.", repairOrderDto.VehicleId);
            return ServiceResponse<RepairOrderDto>.Fail("Wybrany pojazd nie istnieje.");
        }

        // Reguła: data przyjęcia nie może być z przyszłości.
        if (repairOrderDto.ReceivedDate.Date > _clock.Today)
        {
            _logger.LogWarning("Nie dodano zlecenia dla pojazdu {VehicleId}, bo data przyjęcia jest z przyszłości.", repairOrderDto.VehicleId);
            return ServiceResponse<RepairOrderDto>.Fail("Data przyjęcia nie może być z przyszłości.");
        }

        // Reguła: pojazd może mieć tylko jedno otwarte zlecenie.
        var hasOpenOrder = await _context.RepairOrders
            .AnyAsync(o => o.VehicleId == repairOrderDto.VehicleId && o.Status == RepairOrderStatus.Open, cancellationToken);

        if (hasOpenOrder)
        {
            _logger.LogWarning("Nie dodano zlecenia, bo pojazd {VehicleId} ma już otwarte.", repairOrderDto.VehicleId);
            return ServiceResponse<RepairOrderDto>.Fail("Ten pojazd ma już otwarte zlecenie.");
        }

        // Nowe zlecenie jest zawsze otwarte i bez usług, nawet gdy klient przyśle coś innego.
        var newRepairOrder = new RepairOrder
        {
            VehicleId = repairOrderDto.VehicleId,
            ReceivedDate = repairOrderDto.ReceivedDate,
            Description = repairOrderDto.Description,
            Status = RepairOrderStatus.Open
        };

        _context.RepairOrders.Add(newRepairOrder);
        await _context.SaveChangesAsync(cancellationToken);

        // Czytamy zlecenie jeszcze raz, żeby odpowiedź miała też nazwę pojazdu.
        return await GetRepairOrderAsync(newRepairOrder.Id, cancellationToken);
    }

    public async Task<ServiceResponse<RepairOrderDto>> UpdateRepairOrderAsync(RepairOrderDto repairOrderDto, CancellationToken cancellationToken = default)
    {
        // Bez AsNoTracking: EF Core musi śledzić zlecenie, żeby zapisać zmiany.
        var existingRepairOrder = await _context.RepairOrders
            .FirstOrDefaultAsync(o => o.Id == repairOrderDto.Id, cancellationToken);

        if (existingRepairOrder is null)
        {
            return ServiceResponse<RepairOrderDto>.Fail("Nie znaleziono zlecenia.");
        }

        // Reguła: zamkniętego zlecenia nie można edytować. Sprawdzamy status z bazy, a nie z DTO.
        if (existingRepairOrder.Status == RepairOrderStatus.Closed)
        {
            _logger.LogWarning("Nie zmieniono zlecenia {RepairOrderId}, bo jest zamknięte.", repairOrderDto.Id);
            return ServiceResponse<RepairOrderDto>.Fail("Nie można edytować zamkniętego zlecenia.");
        }

        var vehicleExists = await _context.Vehicles.AnyAsync(v => v.Id == repairOrderDto.VehicleId, cancellationToken);

        if (!vehicleExists)
        {
            _logger.LogWarning("Nie zmieniono zlecenia {RepairOrderId}, bo pojazd {VehicleId} nie istnieje.", repairOrderDto.Id, repairOrderDto.VehicleId);
            return ServiceResponse<RepairOrderDto>.Fail("Wybrany pojazd nie istnieje.");
        }

        // Ta sama reguła co przy dodawaniu: data przyjęcia nie może być z przyszłości.
        if (repairOrderDto.ReceivedDate.Date > _clock.Today)
        {
            _logger.LogWarning("Nie zmieniono zlecenia {RepairOrderId}, bo data przyjęcia jest z przyszłości.", repairOrderDto.Id);
            return ServiceResponse<RepairOrderDto>.Fail("Data przyjęcia nie może być z przyszłości.");
        }

        // Szukamy otwartego zlecenia tylko wśród innych, bo edytowane samo jest otwarte.
        var hasOtherOpenOrder = await _context.RepairOrders
            .AnyAsync(o => o.VehicleId == repairOrderDto.VehicleId
                && o.Status == RepairOrderStatus.Open
                && o.Id != repairOrderDto.Id, cancellationToken);

        if (hasOtherOpenOrder)
        {
            _logger.LogWarning("Nie zmieniono zlecenia {RepairOrderId}, bo pojazd {VehicleId} ma już inne otwarte.", repairOrderDto.Id, repairOrderDto.VehicleId);
            return ServiceResponse<RepairOrderDto>.Fail("Ten pojazd ma już otwarte zlecenie.");
        }

        // Statusu i usług tu nie zmieniamy.
        existingRepairOrder.VehicleId = repairOrderDto.VehicleId;
        existingRepairOrder.ReceivedDate = repairOrderDto.ReceivedDate;
        existingRepairOrder.Description = repairOrderDto.Description;

        await _context.SaveChangesAsync(cancellationToken);

        // Czytamy zlecenie jeszcze raz, żeby odpowiedź miała nazwę aktualnego pojazdu i usługi.
        return await GetRepairOrderAsync(existingRepairOrder.Id, cancellationToken);
    }

    public async Task<ServiceResponse<RepairOrderDto>> AddTaskAsync(int repairOrderId, int repairTaskId, CancellationToken cancellationToken = default)
    {
        // Include wczytuje usługi zlecenia, a bez AsNoTracking EF Core zauważy zmianę listy.
        var repairOrder = await _context.RepairOrders
            .Include(o => o.Tasks)
            .FirstOrDefaultAsync(o => o.Id == repairOrderId, cancellationToken);

        if (repairOrder is null)
        {
            return ServiceResponse<RepairOrderDto>.Fail("Nie znaleziono zlecenia.");
        }

        // Reguła: zamkniętego zlecenia nie można zmieniać.
        if (repairOrder.Status == RepairOrderStatus.Closed)
        {
            _logger.LogWarning("Nie dodano usługi {RepairTaskId} do zlecenia {RepairOrderId}, bo jest zamknięte.", repairTaskId, repairOrderId);
            return ServiceResponse<RepairOrderDto>.Fail("Nie można dodać usługi do zamkniętego zlecenia.");
        }

        // Tę samą usługę można dodać do zlecenia tylko raz.
        if (repairOrder.Tasks.Any(t => t.Id == repairTaskId))
        {
            _logger.LogWarning("Nie dodano usługi {RepairTaskId} do zlecenia {RepairOrderId}, bo już w nim jest.", repairTaskId, repairOrderId);
            return ServiceResponse<RepairOrderDto>.Fail("Ta usługa jest już w zleceniu.");
        }

        var repairTask = await _context.RepairTasks
            .FirstOrDefaultAsync(t => t.Id == repairTaskId, cancellationToken);

        if (repairTask is null)
        {
            return ServiceResponse<RepairOrderDto>.Fail("Nie znaleziono usługi.");
        }

        // Dodaje wiersz w tabeli łączącej. Usługa w katalogu się nie zmienia.
        repairOrder.Tasks.Add(repairTask);
        await _context.SaveChangesAsync(cancellationToken);

        return await GetRepairOrderAsync(repairOrderId, cancellationToken);
    }

    public async Task<ServiceResponse<RepairOrderDto>> RemoveTaskAsync(int repairOrderId, int repairTaskId, CancellationToken cancellationToken = default)
    {
        var repairOrder = await _context.RepairOrders
            .Include(o => o.Tasks)
            .FirstOrDefaultAsync(o => o.Id == repairOrderId, cancellationToken);

        if (repairOrder is null)
        {
            return ServiceResponse<RepairOrderDto>.Fail("Nie znaleziono zlecenia.");
        }

        // Reguła: zamkniętego zlecenia nie można zmieniać.
        if (repairOrder.Status == RepairOrderStatus.Closed)
        {
            _logger.LogWarning("Nie usunięto usługi {RepairTaskId} ze zlecenia {RepairOrderId}, bo jest zamknięte.", repairTaskId, repairOrderId);
            return ServiceResponse<RepairOrderDto>.Fail("Nie można usunąć usługi z zamkniętego zlecenia.");
        }

        // Szukamy na wczytanej liście, a nie w całym katalogu usług.
        var repairTask = repairOrder.Tasks.FirstOrDefault(t => t.Id == repairTaskId);

        if (repairTask is null)
        {
            _logger.LogWarning("Nie usunięto usługi {RepairTaskId} ze zlecenia {RepairOrderId}, bo jej w nim nie ma.", repairTaskId, repairOrderId);
            return ServiceResponse<RepairOrderDto>.Fail("Tej usługi nie ma w zleceniu.");
        }

        // Usuwa tylko wiersz z tabeli łączącej. Usługa zostaje w katalogu.
        repairOrder.Tasks.Remove(repairTask);
        await _context.SaveChangesAsync(cancellationToken);

        return await GetRepairOrderAsync(repairOrderId, cancellationToken);
    }

    public async Task<ServiceResponse<RepairOrderDto>> CloseRepairOrderAsync(int id, CancellationToken cancellationToken = default)
    {
        // Include jest potrzebny, żeby sprawdzić, czy zlecenie ma usługi.
        var repairOrder = await _context.RepairOrders
            .Include(o => o.Tasks)
            .FirstOrDefaultAsync(o => o.Id == id, cancellationToken);

        if (repairOrder is null)
        {
            return ServiceResponse<RepairOrderDto>.Fail("Nie znaleziono zlecenia.");
        }

        if (repairOrder.Status == RepairOrderStatus.Closed)
        {
            _logger.LogWarning("Nie zamknięto zlecenia {RepairOrderId}, bo jest już zamknięte.", id);
            return ServiceResponse<RepairOrderDto>.Fail("To zlecenie jest już zamknięte.");
        }

        // Reguła: nie można zamknąć zlecenia bez usług.
        if (repairOrder.Tasks.Count == 0)
        {
            _logger.LogWarning("Nie zamknięto zlecenia {RepairOrderId}, bo nie ma usług.", id);
            return ServiceResponse<RepairOrderDto>.Fail("Nie można zamknąć zlecenia bez usług.");
        }

        repairOrder.Status = RepairOrderStatus.Closed;
        repairOrder.ClosedDate = _clock.Today;

        await _context.SaveChangesAsync(cancellationToken);

        return await GetRepairOrderAsync(id, cancellationToken);
    }

    // Przepisuje dane z encji (tabela w bazie) do DTO (odpowiedź API).
    private static RepairOrderDto ToDto(RepairOrder repairOrder)
    {
        return new RepairOrderDto
        {
            Id = repairOrder.Id,
            VehicleId = repairOrder.VehicleId,
            VehicleName = $"{repairOrder.Vehicle?.Brand} {repairOrder.Vehicle?.Model}",
            RegistrationNumber = repairOrder.Vehicle?.RegistrationNumber ?? string.Empty,
            ReceivedDate = repairOrder.ReceivedDate,
            ClosedDate = repairOrder.ClosedDate,
            Description = repairOrder.Description,
            Status = repairOrder.Status,

            // Każdą usługę też zamieniamy na DTO.
            Tasks = repairOrder.Tasks.Select(t => new RepairTaskDto
            {
                Id = t.Id,
                Name = t.Name,
                Price = t.Price
            }).ToList()
        };
    }
}
