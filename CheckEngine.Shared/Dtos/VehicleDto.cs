using System.ComponentModel.DataAnnotations;
using CheckEngine.Shared.Models;

namespace CheckEngine.Shared.Dtos;

// Dane pojazdu, które API wysyła i przyjmuje. Reguły sprawdza [ApiController].
public class VehicleDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Marka jest wymagana.")]
    [MaxLength(50, ErrorMessage = "Marka może mieć maksymalnie 50 znaków.")]
    public string Brand { get; set; } = string.Empty;

    [Required(ErrorMessage = "Model jest wymagany.")]
    [MaxLength(50, ErrorMessage = "Model może mieć maksymalnie 50 znaków.")]
    public string Model { get; set; } = string.Empty;

    [Required(ErrorMessage = "VIN jest wymagany.")]
    [StringLength(17, MinimumLength = 17, ErrorMessage = "VIN musi mieć dokładnie 17 znaków.")]
    public string Vin { get; set; } = string.Empty;

    [Required(ErrorMessage = "Numer rejestracyjny jest wymagany.")]
    [MaxLength(10, ErrorMessage = "Numer rejestracyjny może mieć maksymalnie 10 znaków.")]
    public string RegistrationNumber { get; set; } = string.Empty;

    // Właściciel: samo id i nazwa zamiast całego obiektu Customer.
    [Range(1, int.MaxValue, ErrorMessage = "Wybierz klienta.")]
    public int CustomerId { get; set; }

    // Tylko do odczytu: przy zapisie API pomija to pole.
    public string CustomerName { get; set; } = string.Empty;

    // Dane techniczne (relacja 1:1).
    [EnumDataType(typeof(FuelType), ErrorMessage = "Wybierz rodzaj paliwa.")]
    public FuelType FuelType { get; set; }

    // Moc w koniach mechanicznych (KM).
    [Range(1, 2000, ErrorMessage = "Moc musi być w przedziale 1-2000 KM.")]
    public int Power { get; set; }

    // Przebieg w kilometrach.
    [Range(0, 2000000, ErrorMessage = "Przebieg musi być w przedziale 0-2000000 km.")]
    public int Mileage { get; set; }

    [Range(1900, 2100, ErrorMessage = "Rok produkcji musi być w przedziale 1900-2100.")]
    public int ProductionYear { get; set; }
}
