using System.ComponentModel.DataAnnotations;

namespace CheckEngine.Shared.Models;

// Zlecenie naprawy, czyli nasza operacja biznesowa.
public class RepairOrder
{
    public int Id { get; set; }

    // Klucz obcy: Id pojazdu, którego dotyczy zlecenie.
    [Range(1, int.MaxValue, ErrorMessage = "Wybierz pojazd.")]
    public int VehicleId { get; set; }

    public Vehicle? Vehicle { get; set; }

    public DateTime ReceivedDate { get; set; } = DateTime.Today;

    // Jest null, dopóki zlecenie jest otwarte.
    public DateTime? ClosedDate { get; set; }

    [Required(ErrorMessage = "Opis jest wymagany.")]
    [MaxLength(500, ErrorMessage = "Opis może mieć maksymalnie 500 znaków.")]
    public string Description { get; set; } = string.Empty;

    public RepairOrderStatus Status { get; set; } = RepairOrderStatus.Open;

    // Relacja N:M: zlecenie ma wiele usług, a usługa może być w wielu zleceniach.
    public List<RepairTask> Tasks { get; set; } = [];
}
