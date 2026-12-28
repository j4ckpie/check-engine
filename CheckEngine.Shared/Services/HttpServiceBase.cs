using System.Net.Http.Json;
using System.Text.Json;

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
    // Błędy też zwraca jako ServiceResponse, z komunikatem dla użytkownika.
    // body to dane do wysłania, np. CustomerDto. Przy odczycie i usuwaniu go nie podajemy.
    protected async Task<ServiceResponse<T>> SendAsync<T>(HttpMethod method, string url, CancellationToken cancellationToken, object? body = null)
    {
        try
        {
            // using zwalnia żądanie i odpowiedź na końcu bloku.
            using var request = new HttpRequestMessage(method, url);

            if (body is not null)
            {
                // Zamienia obiekt na JSON i wkłada go do treści żądania.
                request.Content = JsonContent.Create(body);
            }

            using var response = await _httpClient.SendAsync(request, cancellationToken);

            // Błędy walidacji i błędy serwera mają inny format niż ServiceResponse.
            if (response.Content.Headers.ContentType?.MediaType == "application/problem+json")
            {
                var message = await ReadProblemMessageAsync(response, cancellationToken);
                return ServiceResponse<T>.Fail(message);
            }

            // Komunikaty przy 400, 404 i 409 z naszych kontrolerów są już w ServiceResponse.
            // Ta metoda sama ignoruje wielkość liter: "firstName" z JSON trafia do FirstName.
            var result = await response.Content.ReadFromJsonAsync<ServiceResponse<T>>(cancellationToken);

            return result ?? ServiceResponse<T>.Fail("API zwróciło pustą odpowiedź.");
        }
        catch (HttpRequestException)
        {
            return ServiceResponse<T>.Fail("Brak połączenia z API. Sprawdź, czy API jest uruchomione.");
        }
        catch (OperationCanceledException) when (!cancellationToken.IsCancellationRequested)
        {
            // Nikt nie anulował żądania, więc minął limit czasu (HttpClient.Timeout).
            return ServiceResponse<T>.Fail("API nie odpowiedziało na czas. Spróbuj ponownie.");
        }
        catch (JsonException)
        {
            // Treść odpowiedzi jest pusta albo nie jest JSON-em.
            return ServiceResponse<T>.Fail("API zwróciło nieoczekiwaną odpowiedź.");
        }
    }

    // Wyciąga z ProblemDetails komunikaty walidacji, każdy w osobnej linii.
    private static async Task<string> ReadProblemMessageAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        var problem = await response.Content.ReadFromJsonAsync<ApiProblem>(cancellationToken);

        if (problem is null || problem.Errors.Count == 0)
        {
            return $"Błąd API (kod {(int)response.StatusCode}).";
        }

        // SelectMany łączy listy komunikatów wszystkich pól w jedną.
        var messages = problem.Errors.SelectMany(e => e.Value);
        return string.Join(Environment.NewLine, messages);
    }
}
