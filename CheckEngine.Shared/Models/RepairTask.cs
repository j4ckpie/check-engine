using System.ComponentModel.DataAnnotations;

namespace CheckEngine.Shared.Models;

// Usługa z katalogu warsztatu, np. wymiana oleju.
public class RepairTask
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nazwa usługi jest wymagana.")]
    [MaxLength(100, ErrorMessage = "Nazwa usługi może mieć maksymalnie 100 znaków.")]
    public string Name { get; set; } = string.Empty;

    // Cena w złotych. decimal, bo liczy kwoty dokładnie.
    [Range(0.01, 100000, ErrorMessage = "Cena musi być w przedziale 0,01-100000 zł.")]
    public decimal Price { get; set; }
}
