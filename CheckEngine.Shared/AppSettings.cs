namespace CheckEngine.Shared;

// Ustawienia klienta. Wartości pochodzą z sekcji "AppSettings" w appsettings.json.
public class AppSettings
{
    // Nazwa sekcji w appsettings.json. Jest w jednym miejscu, żeby oba klienty używały tej samej.
    public const string SectionName = "AppSettings";

    // Adres API. Musi kończyć się ukośnikiem.
    public string ApiBaseUrl { get; set; } = string.Empty;

    // Ile sekund czekamy na odpowiedź API.
    public int ApiTimeoutSeconds { get; set; } = 10;
}
