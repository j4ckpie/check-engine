using CheckEngine.Shared.Models;

namespace CheckEngine.Shared.Dtos;

// Wzór odpowiedzi API: pojazd z właścicielem i danymi technicznymi.
public class VehicleDto
{
    public int Id { get; set; }
    public string Brand { get; set; } = string.Empty;
    public string Model { get; set; } = string.Empty;
    public string Vin { get; set; } = string.Empty;
    public string RegistrationNumber { get; set; } = string.Empty;

    // Właściciel: samo id i nazwa zamiast całego obiektu Customer.
    public int CustomerId { get; set; }
    public string CustomerName { get; set; } = string.Empty;

    // Dane techniczne (relacja 1:1).
    public FuelType FuelType { get; set; }
    public int Power { get; set; }
    public int Mileage { get; set; }
    public int ProductionYear { get; set; }
}
