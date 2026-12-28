namespace CheckEngine.Shared;

// Wspólne opakowanie odpowiedzi z API. T to typ danych, np. lista klientów.
public class ServiceResponse<T>
{
    public T? Data { get; set; }
    public bool Success { get; set; }
    public string Message { get; set; } = string.Empty;

    // Tworzy odpowiedź, gdy wszystko się udało.
    public static ServiceResponse<T> Ok(T data)
    {
        return new ServiceResponse<T> { Data = data, Success = true };
    }

    // Tworzy odpowiedź z komunikatem błędu, bez danych.
    public static ServiceResponse<T> Fail(string message)
    {
        return new ServiceResponse<T> { Success = false, Message = message };
    }
}
