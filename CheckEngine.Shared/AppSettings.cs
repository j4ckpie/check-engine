namespace CheckEngine.Shared;

// Ustawienia klienta. Wartości pochodzą z sekcji "AppSettings" w appsettings.json.
public class AppSettings
{
    // Adres API. Musi kończyć się ukośnikiem.
    public string ApiBaseUrl { get; set; } = string.Empty;

    // Ile sekund czekamy na odpowiedź API.
    public int ApiTimeoutSeconds { get; set; } = 10;
}
