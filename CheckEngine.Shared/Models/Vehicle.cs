using System.ComponentModel.DataAnnotations;

namespace CheckEngine.Shared.Models;

public class Vehicle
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

    // Klucz obcy: Id klienta, do którego należy pojazd.
    [Range(1, int.MaxValue, ErrorMessage = "Wybierz klienta.")]
    public int CustomerId { get; set; }

    // Cały obiekt klienta. Jest null, dopóki go nie wczytamy z bazy.
    public Customer? Customer { get; set; }

    // Relacja 1:1: jeden pojazd ma jeden zestaw danych technicznych.
    public VehicleDetails? Details { get; set; }

    // Relacja 1:N: jeden pojazd ma wiele zleceń.
    public List<RepairOrder> RepairOrders { get; set; } = [];
}
