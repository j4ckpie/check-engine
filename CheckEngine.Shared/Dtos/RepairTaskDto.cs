using System.ComponentModel.DataAnnotations;

namespace CheckEngine.Shared.Dtos;

// Dane usługi z katalogu, które API wysyła i przyjmuje. Reguły sprawdza [ApiController].
public class RepairTaskDto
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Nazwa usługi jest wymagana.")]
    [MaxLength(100, ErrorMessage = "Nazwa usługi może mieć maksymalnie 100 znaków.")]
    public string Name { get; set; } = string.Empty;

    // Cena w złotych.
    [Range(0.01, 100000, ErrorMessage = "Cena musi być w przedziale 0,01-100000 zł.")]
    public decimal Price { get; set; }
}
