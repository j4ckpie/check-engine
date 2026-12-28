namespace CheckEngine.Shared.Services;

// Błąd w formacie ProblemDetails. Tak [ApiController] odsyła błędy walidacji.
public class ApiProblem
{
    // Klucz to nazwa pola, np. "Email", a wartość to lista komunikatów dla tego pola.
    public Dictionary<string, string[]> Errors { get; set; } = [];
}
