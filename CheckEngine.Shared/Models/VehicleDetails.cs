using System.ComponentModel.DataAnnotations;

namespace CheckEngine.Shared.Models;

// Osobna klasa, bo wymagania żądają relacji 1:1.
public class VehicleDetails
{
    // Klucz główny i jednocześnie klucz obcy do pojazdu (relacja 1:1).
    [Key]
    public int VehicleId { get; set; }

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
