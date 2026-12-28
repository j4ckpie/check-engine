using System.ComponentModel.DataAnnotations;

namespace CheckEngine.Shared.Models;

public class Customer
{
    public int Id { get; set; }

    [Required(ErrorMessage = "Imię jest wymagane.")]
    [MaxLength(50, ErrorMessage = "Imię może mieć maksymalnie 50 znaków.")]
    public string FirstName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Nazwisko jest wymagane.")]
    [MaxLength(50, ErrorMessage = "Nazwisko może mieć maksymalnie 50 znaków.")]
    public string LastName { get; set; } = string.Empty;

    [Required(ErrorMessage = "Telefon jest wymagany.")]
    [MaxLength(20, ErrorMessage = "Telefon może mieć maksymalnie 20 znaków.")]
    public string Phone { get; set; } = string.Empty;

    [Required(ErrorMessage = "E-mail jest wymagany.")]
    [EmailAddress(ErrorMessage = "Podaj poprawny adres e-mail.")]
    [MaxLength(100, ErrorMessage = "E-mail może mieć maksymalnie 100 znaków.")]
    public string Email { get; set; } = string.Empty;

    // Relacja 1:N: jeden klient ma wiele pojazdów.
    public List<Vehicle> Vehicles { get; set; } = [];
}
