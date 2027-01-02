namespace CheckEngine.API.Services;

// Podaje dzisiejszą datę. Dzięki interfejsowi można podstawić zegar z inną datą, np. do testów.
public interface IClock
{
    DateTime Today { get; }
}
