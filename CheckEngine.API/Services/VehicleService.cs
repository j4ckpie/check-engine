using CheckEngine.API.Data;
using CheckEngine.Shared;
using CheckEngine.Shared.Dtos;
using CheckEngine.Shared.Models;
using CheckEngine.Shared.Services;
using Microsoft.EntityFrameworkCore;

namespace CheckEngine.API.Services;

public class VehicleService : IVehicleService
{
    private readonly DataContext _context;
    private readonly ILogger<VehicleService> _logger;

    public VehicleService(DataContext context, ILogger<VehicleService> logger)
    {
        _context = context;
        _logger = logger;
    }

    public async Task<ServiceResponse<List<VehicleDto>>> GetVehiclesAsync(CancellationToken cancellationToken = default)
    {
        // Include dołącza powiązane dane: właściciela i dane techniczne.
        var vehicles = await _context.Vehicles
            .AsNoTracking()
            .Include(v => v.Customer)
            .Include(v => v.Details)
            .OrderBy(v => v.Brand)
            .ThenBy(v => v.Model)
            .ThenBy(v => v.Id)
            .ToListAsync(cancellationToken);

        var vehicleDtos = vehicles.Select(v => ToDto(v)).ToList();

        return ServiceResponse<List<VehicleDto>>.Ok(vehicleDtos);
    }

    public async Task<ServiceResponse<VehicleSearchResult>> SearchVehiclesAsync(string? text, int page, int pageSize, CancellationToken cancellationToken = default)
    {
        IQueryable<Vehicle> query = _context.Vehicles
            .AsNoTracking()
            .Include(v => v.Customer)
            .Include(v => v.Details);

        if (!string.IsNullOrWhiteSpace(text))
        {
            text = text.Trim();
            query = query.Where(v =>
                v.Brand.Contains(text) ||
                v.Model.Contains(text) ||
                v.Vin.Contains(text) ||
                v.RegistrationNumber.Contains(text));
        }

        var totalCount = await query.CountAsync(cancellationToken);

        // Skip pomija wcześniejsze strony, Take bierze jedną stronę.
        var vehicles = await query
            .OrderBy(v => v.Brand)
            .ThenBy(v => v.Model)
            .ThenBy(v => v.Id)
            .Skip((page - 1) * pageSize)
            .Take(pageSize)
            .ToListAsync(cancellationToken);

        var result = new VehicleSearchResult
        {
            Vehicles = vehicles.Select(v => ToDto(v)).ToList(),
            TotalCount = totalCount,
            Page = page,
            PageSize = pageSize
        };

        return ServiceResponse<VehicleSearchResult>.Ok(result);
    }

    public async Task<ServiceResponse<VehicleDto>> GetVehicleAsync(int id, CancellationToken cancellationToken = default)
    {
        var vehicle = await _context.Vehicles
            .AsNoTracking()
            .Include(v => v.Customer)
            .Include(v => v.Details)
            .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);

        if (vehicle is null)
        {
            return ServiceResponse<VehicleDto>.Fail("Nie znaleziono pojazdu.");
        }

        return ServiceResponse<VehicleDto>.Ok(ToDto(vehicle));
    }

    public async Task<ServiceResponse<VehicleDto>> CreateVehicleAsync(VehicleDto vehicleDto, CancellationToken cancellationToken = default)
    {
        // Reguła: dwa pojazdy nie mogą mieć tego samego numeru VIN.
        var vinExists = await _context.Vehicles.AnyAsync(v => v.Vin == vehicleDto.Vin, cancellationToken);

        if (vinExists)
        {
            _logger.LogWarning("Nie dodano pojazdu klientowi {CustomerId}, bo ten VIN już istnieje.", vehicleDto.CustomerId);
            return ServiceResponse<VehicleDto>.Fail("Pojazd z tym numerem VIN już istnieje.");
        }

        // Dane techniczne są częścią pojazdu, więc EF Core zapisze oba rekordy naraz.
        var newVehicle = new Vehicle
        {
            Brand = vehicleDto.Brand,
            Model = vehicleDto.Model,
            Vin = vehicleDto.Vin,
            RegistrationNumber = vehicleDto.RegistrationNumber,
            CustomerId = vehicleDto.CustomerId,
            Details = new VehicleDetails
            {
                FuelType = vehicleDto.FuelType,
                Power = vehicleDto.Power,
                Mileage = vehicleDto.Mileage,
                ProductionYear = vehicleDto.ProductionYear
            }
        };

        _context.Vehicles.Add(newVehicle);
        await _context.SaveChangesAsync(cancellationToken);

        // Czytamy pojazd jeszcze raz, żeby odpowiedź miała też nazwę właściciela.
        return await GetVehicleAsync(newVehicle.Id, cancellationToken);
    }

    public async Task<ServiceResponse<VehicleDto>> UpdateVehicleAsync(VehicleDto vehicleDto, CancellationToken cancellationToken = default)
    {
        // Bez AsNoTracking: EF Core musi śledzić pojazd i dane techniczne, żeby zapisać zmiany.
        var existingVehicle = await _context.Vehicles
            .Include(v => v.Details)
            .FirstOrDefaultAsync(v => v.Id == vehicleDto.Id, cancellationToken);

        if (existingVehicle is null)
        {
            return ServiceResponse<VehicleDto>.Fail("Nie znaleziono pojazdu.");
        }

        // Szukamy tego VIN tylko w innych pojazdach, bo edytowany może zachować swój.
        var vinExists = await _context.Vehicles
            .AnyAsync(v => v.Vin == vehicleDto.Vin && v.Id != vehicleDto.Id, cancellationToken);

        if (vinExists)
        {
            _logger.LogWarning("Nie zmieniono pojazdu {VehicleId}, bo inny pojazd ma ten VIN.", vehicleDto.Id);
            return ServiceResponse<VehicleDto>.Fail("Pojazd z tym numerem VIN już istnieje.");
        }

        existingVehicle.Brand = vehicleDto.Brand;
        existingVehicle.Model = vehicleDto.Model;
        existingVehicle.Vin = vehicleDto.Vin;
        existingVehicle.RegistrationNumber = vehicleDto.RegistrationNumber;
        existingVehicle.CustomerId = vehicleDto.CustomerId;

        // Gdyby pojazd nie miał jeszcze danych technicznych, tworzymy je.
        existingVehicle.Details ??= new VehicleDetails();
        existingVehicle.Details.FuelType = vehicleDto.FuelType;
        existingVehicle.Details.Power = vehicleDto.Power;
        existingVehicle.Details.Mileage = vehicleDto.Mileage;
        existingVehicle.Details.ProductionYear = vehicleDto.ProductionYear;

        await _context.SaveChangesAsync(cancellationToken);

        // Czytamy pojazd jeszcze raz, żeby odpowiedź miała nazwę aktualnego właściciela.
        return await GetVehicleAsync(existingVehicle.Id, cancellationToken);
    }

    public async Task<ServiceResponse<bool>> DeleteVehicleAsync(int id, CancellationToken cancellationToken = default)
    {
        var vehicle = await _context.Vehicles
            .FirstOrDefaultAsync(v => v.Id == id, cancellationToken);

        if (vehicle is null)
        {
            return ServiceResponse<bool>.Fail("Nie znaleziono pojazdu.");
        }

        // Reguła: nie można usunąć pojazdu, który ma zlecenia, także zamknięte.
        var hasRepairOrders = await _context.RepairOrders.AnyAsync(o => o.VehicleId == id, cancellationToken);

        if (hasRepairOrders)
        {
            _logger.LogWarning("Nie usunięto pojazdu {VehicleId}, bo ma zlecenia.", id);
            return ServiceResponse<bool>.Fail("Nie można usunąć pojazdu, który ma zlecenia.");
        }

        // Dane techniczne usunie baza razem z pojazdem (Cascade w DataContext).
        _context.Vehicles.Remove(vehicle);
        await _context.SaveChangesAsync(cancellationToken);

        return ServiceResponse<bool>.Ok(true);
    }

    // Przepisuje dane z encji (tabela w bazie) do DTO (odpowiedź API).
    private static VehicleDto ToDto(Vehicle vehicle)
    {
        return new VehicleDto
        {
            Id = vehicle.Id,
            Brand = vehicle.Brand,
            Model = vehicle.Model,
            Vin = vehicle.Vin,
            RegistrationNumber = vehicle.RegistrationNumber,
            CustomerId = vehicle.CustomerId,
            CustomerName = $"{vehicle.Customer?.FirstName} {vehicle.Customer?.LastName}",

            // Gdy pojazd nie ma danych technicznych, zostają zera.
            FuelType = vehicle.Details?.FuelType ?? 0,
            Power = vehicle.Details?.Power ?? 0,
            Mileage = vehicle.Details?.Mileage ?? 0,
            ProductionYear = vehicle.Details?.ProductionYear ?? 0
        };
    }
}
