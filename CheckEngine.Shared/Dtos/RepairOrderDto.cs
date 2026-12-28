using System.ComponentModel.DataAnnotations;
using CheckEngine.Shared.Models;

namespace CheckEngine.Shared.Dtos;

// Dane zlecenia, które API wysyła i przyjmuje. Reguły sprawdza [ApiController].
// Przy dodawaniu i edycji API bierze tylko pojazd, datę przyjęcia i opis.
public class RepairOrderDto
{
    public int Id { get; set; }

    // Pojazd: id, nazwa i rejestracja zamiast całego obiektu Vehicle.
    [Range(1, int.MaxValue, ErrorMessage = "Wybierz pojazd.")]
    public int VehicleId { get; set; }
    public string VehicleName { get; set; } = string.Empty;
    public string RegistrationNumber { get; set; } = string.Empty;

    // Gdy klient nie poda daty, zostaje dzisiejsza.
    public DateTime ReceivedDate { get; set; } = DateTime.Today;

    // Jest null, dopóki zlecenie jest otwarte.
    public DateTime? ClosedDate { get; set; }

    [Required(ErrorMessage = "Opis jest wymagany.")]
    [MaxLength(500, ErrorMessage = "Opis może mieć maksymalnie 500 znaków.")]
    public string Description { get; set; } = string.Empty;

    public RepairOrderStatus Status { get; set; }

    // Usługi dodane do zlecenia (relacja N:M).
    public List<RepairTaskDto> Tasks { get; set; } = [];
}
