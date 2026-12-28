using System.Net.Http.Json;

namespace CheckEngine.Shared.Services;

// Wspólna część wszystkich klientów HTTP. Klasa abstract służy tylko do dziedziczenia.
public abstract class HttpServiceBase
{
    private readonly HttpClient _httpClient;

    // HttpClient dostajemy z zewnątrz, razem z ustawionym adresem API (BaseAddress).
    protected HttpServiceBase(HttpClient httpClient)
    {
        _httpClient = httpClient;
    }

    // Wysyła żądanie do API i zamienia JSON z odpowiedzi na ServiceResponse<T>.
    protected async Task<ServiceResponse<T>> SendAsync<T>(HttpMethod method, string url, CancellationToken cancellationToken)
    {
        // using zwalnia żądanie i odpowiedź na końcu metody.
        using var request = new HttpRequestMessage(method, url);
        using var response = await _httpClient.SendAsync(request, cancellationToken);

        // Ta metoda sama ignoruje wielkość liter: "firstName" z JSON trafia do FirstName.
        var result = await response.Content.ReadFromJsonAsync<ServiceResponse<T>>(cancellationToken);

        return result ?? ServiceResponse<T>.Fail("API zwróciło pustą odpowiedź.");
    }
}
