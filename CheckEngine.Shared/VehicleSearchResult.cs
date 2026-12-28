using CheckEngine.Shared.Dtos;

namespace CheckEngine.Shared;

// Jedna strona wyników wyszukiwania pojazdów.
public class VehicleSearchResult
{
    public List<VehicleDto> Vehicles { get; set; } = [];

    // Liczba wszystkich pasujących pojazdów, nie tylko tych z tej strony.
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
