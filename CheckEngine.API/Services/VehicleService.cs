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

    public VehicleService(DataContext context)
    {
        _context = context;
    }

    public async Task<ServiceResponse<List<VehicleDto>>> GetVehiclesAsync()
    {
        // Include dołącza powiązane dane: właściciela i dane techniczne.
        var vehicles = await _context.Vehicles
            .AsNoTracking()
            .Include(v => v.Customer)
            .Include(v => v.Details)
            .OrderBy(v => v.Brand)
            .ThenBy(v => v.Model)
            .ThenBy(v => v.Id)
            .ToListAsync();

        var vehicleDtos = vehicles.Select(v => ToDto(v)).ToList();

        return ServiceResponse<List<VehicleDto>>.Ok(vehicleDtos);
    }

    public async Task<ServiceResponse<VehicleDto>> GetVehicleAsync(int id)
    {
        var vehicle = await _context.Vehicles
            .AsNoTracking()
            .Include(v => v.Customer)
            .Include(v => v.Details)
            .FirstOrDefaultAsync(v => v.Id == id);

        if (vehicle is null)
        {
            return ServiceResponse<VehicleDto>.Fail("Nie znaleziono pojazdu.");
        }

        return ServiceResponse<VehicleDto>.Ok(ToDto(vehicle));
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
