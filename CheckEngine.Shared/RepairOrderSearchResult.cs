using CheckEngine.Shared.Dtos;

namespace CheckEngine.Shared;

// Jedna strona wyników wyszukiwania zleceń.
public class RepairOrderSearchResult
{
    public List<RepairOrderDto> RepairOrders { get; set; } = [];

    // Liczba wszystkich pasujących zleceń, nie tylko tych z tej strony.
    public int TotalCount { get; set; }
    public int Page { get; set; }
    public int PageSize { get; set; }
}
